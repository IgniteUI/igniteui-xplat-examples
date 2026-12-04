// Reconciles one downstream repository's peer PRs with the current state of an upstream PR.
// Driven by .github/workflows/sync-downstream-prs.yml; see .github/DOWNSTREAM_SYNC_APP.md.
//
// MODE=sync    regenerate the PR's impacted samples against the staging and production bases and
//              create, refresh, or close each peer accordingly.
// MODE=merged  as sync, then set the staging peer to auto-merge and set the production peer to
//              auto-merge when PROMOTE=true (or clear a pending auto-merge when it is not).
// MODE=close   close every open peer and delete its branch.
//
// A base whose regenerated project files would downgrade a dependency version is not pushed (and
// its peer is not set to auto-merge) unless ALLOW_VERSION_DOWNGRADE=true, which the upstream PR's
// `allow-version-downgrade` label sets.
import { execFileSync } from 'node:child_process';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { findDowngrades } from './version-guard.mjs';

const HERE = path.dirname(fileURLToPath(import.meta.url));
const ROOT = path.resolve(HERE, '..', '..');
const required = name => process.env[name] || (() => { throw new Error(`${name} is required`); })();
const mode = required('MODE');
if (!['sync', 'merged', 'close'].includes(mode)) throw new Error(`MODE must be sync, merged, or close, not ${mode}`);
const repository = required('DOWNSTREAM_REPOSITORY');
const platform = required('PLATFORM');
const upstreamRepository = required('UPSTREAM_REPOSITORY');
const upstreamBranch = required('UPSTREAM_BRANCH');
const upstreamPr = required('UPSTREAM_PR');
const upstreamTitle = process.env.UPSTREAM_TITLE || upstreamBranch;
const stagingBase = required('STAGING_BASE');
const productionBase = required('PRODUCTION_BASE');
const promote = process.env.PROMOTE === 'true';
const allowDowngrade = process.env.ALLOW_VERSION_DOWNGRADE === 'true';
// `full-downstream-sync`: regenerate every emitted sample, not only the PR's impacted ones.
const fullSync = process.env.FULL_SYNC === 'true';
const statusFile = process.env.STATUS_FILE;
const bases = [stagingBase, productionBase];

const CLOSE_REASONS = {
    'opt-out': 'Closed automatically: the upstream PR has the `no-downstream-sync` label. ' +
        'Remove the label to recreate this PR.',
    closed: 'Closed automatically: the upstream PR was closed without merging.',
};

function run(command, args, cwd = ROOT, capture = false) {
    return execFileSync(command, args, { cwd, encoding: 'utf8', stdio: capture ? ['ignore', 'pipe', 'pipe'] : 'inherit' });
}

function capture(command, args, cwd = ROOT) {
    try { return run(command, args, cwd, true).trim(); } catch { return ''; }
}

function safeBranchName(value) {
    return value.replace(/[^A-Za-z0-9._/-]/g, '-').replace(/\.\./g, '-').replace(/\/$/, '');
}

const peerBranchFor = base => safeBranchName(`${upstreamBranch}--${base}`);

function openPeer(base) {
    return capture('gh', ['pr', 'list', '--repo', repository, '--state', 'open',
        '--head', peerBranchFor(base), '--base', base, '--json', 'number', '--jq', '.[0].number']);
}

// The most recent peer for a base in any state, or null when none was ever opened.
function latestPeer(base) {
    const json = run('gh', ['pr', 'list', '--repo', repository, '--state', 'all',
        '--head', peerBranchFor(base), '--base', base,
        '--json', 'number,url,state,autoMergeRequest,createdAt',
        '--jq', 'sort_by(.createdAt) | last'], ROOT, true).trim();
    return json && json !== 'null' ? JSON.parse(json) : null;
}

function closePeers() {
    const comment = CLOSE_REASONS[required('CLOSE_REASON')];
    if (!comment) throw new Error(`Unknown CLOSE_REASON ${process.env.CLOSE_REASON}`);
    for (const base of bases) {
        const existing = openPeer(base);
        if (!existing) {
            console.log(`${repository}: no open peer ${peerBranchFor(base)} -> ${base}`);
            continue;
        }
        run('gh', ['pr', 'close', existing, '--repo', repository, '--comment', comment, '--delete-branch']);
    }
}

function syncPeers() {
    const baseSha = required('UPSTREAM_BASE_SHA');
    const workspace = fs.mkdtempSync(path.join(os.tmpdir(), 'xplat-downstream-'));
    const clone = path.join(workspace, repository.split('/').pop());
    const impact = path.join(workspace, `output-impact-${platform}.json`);
    try {
        // Only samples whose emitted output differs between the upstream base and head are
        // exported (the impact manifest), so a sample-only PR touches just those samples.
        run('node', [path.join(ROOT, 'tooling/src/cli.mjs'), 'impact', `--platform=${platform}`,
            `--changed-since=${baseSha}`, `--output=${impact}`], ROOT);
        // Let git push with the App installation token in GH_TOKEN.
        run('gh', ['auth', 'setup-git']);
        run('gh', ['repo', 'clone', repository, clone, '--', '--filter=blob:none']);
        for (const base of bases) {
            const peerBranch = peerBranchFor(base);
            run('git', ['fetch', 'origin', base], clone);
            run('git', ['checkout', '-B', peerBranch, `origin/${base}`], clone);

            // Each base receives its channel's product versions (editor-templates/versions.json) and
            // only the samples whose output changes as that channel receives it.
            const channel = base === stagingBase ? 'staging' : 'production';
            const exportArgs = [path.join(ROOT, 'tooling/src/cli.mjs'), 'export', `--platform=${platform}`,
                `--impact-manifest=${impact}`, `--channel=${channel}`,
                `--output=${path.join(clone, 'samples')}`, '--clean'];
            if (fullSync) exportArgs.push('--full');
            if (platform === 'Uno') {
                // Uno and WinUI share generated XAML/C#, but Uno's independently buildable project
                // shell is materially different. Seed that shell from the downstream repository and
                // overlay only the product-emitted sample sources.
                const bootstrap = path.join(workspace, `uno-bootstrap-${base}`);
                fs.cpSync(path.join(clone, 'samples/gauges/linear-gauge/needle'), bootstrap,
                    { recursive: true });
                exportArgs.push('--source-overlay', `--bootstrap-from=${bootstrap}`);
            }
            run('node', exportArgs, ROOT);

            run('git', ['add', '-A', 'samples'], clone);
            const changed = capture('git', ['status', '--porcelain'], clone) !== '';
            if (changed) {
                const downgrades = stagedDowngrades(clone);
                if (downgrades.size) {
                    for (const [change, files] of downgrades) {
                        console.error(`${repository} ${base}: would downgrade ${change} in ${files.length} file(s), e.g. ${files[0]}`);
                    }
                    if (!allowDowngrade) {
                        const list = [...downgrades.keys()];
                        baseErrors[base] = `would downgrade ${list.slice(0, 4).join(', ')}` +
                            `${list.length > 4 ? ` and ${list.length - 4} more` : ''}; update ` +
                            'editor-templates/versions.json or the template, or add `allow-version-downgrade`';
                        // Leave the base untouched (and any existing peer as it was).
                        run('git', ['reset', '--hard', '-q'], clone);
                        run('git', ['clean', '-fdq'], clone);
                        continue;
                    }
                    console.log(`${repository} ${base}: downgrades allowed by allow-version-downgrade`);
                }
            }
            const existing = openPeer(base);
            const remotePeer = capture('git', ['rev-parse', '--verify', '--quiet', `refs/remotes/origin/${peerBranch}`], clone);

            if (!changed) {
                // This target is unaffected (or already contains the change). Remove any earlier
                // peer so stale generated content cannot wait to merge, and never create a branch.
                if (existing) {
                    run('gh', ['pr', 'close', existing, '--repo', repository, '--delete-branch',
                        '--comment', 'Closed automatically: the upstream PR no longer changes this target.']);
                } else if (remotePeer) {
                    run('git', ['push', 'origin', '--delete', peerBranch], clone);
                }
                continue;
            }

            run('git', ['-c', 'user.name=igniteui-xplat-bot', '-c', 'user.email=igniteui-xplat-bot@users.noreply.github.com',
                'commit', '-m', `Sync ${platform} samples from ${upstreamRepository}#${upstreamPr}`], clone);
            // A refresh that regenerates identical content on the same base must not push: a new
            // head commit re-runs downstream checks and can dismiss approvals already given.
            const unchangedPeer = remotePeer &&
                capture('git', ['rev-parse', 'HEAD^{tree}'], clone) === capture('git', ['rev-parse', `${remotePeer}^{tree}`], clone) &&
                capture('git', ['rev-parse', 'HEAD~1'], clone) === capture('git', ['rev-parse', `${remotePeer}~1`], clone);
            if (unchangedPeer) {
                console.log(`${repository}: ${peerBranch} already matches the regenerated output`);
            } else {
                run('git', ['push', '--force-with-lease', 'origin', `HEAD:refs/heads/${peerBranch}`], clone);
            }

            const title = `[xplat] ${upstreamTitle} (${base})`;
            const role = base === stagingBase ? 'staging' : 'production';
            const body = `Generated from ${upstreamRepository}#${upstreamPr}.\n\n` +
                `This is the **${role}** peer of that PR. It is refreshed whenever the upstream PR changes, ` +
                'so edits made here are overwritten. ' +
                (role === 'staging'
                    ? 'It is set to auto-merge when the upstream PR merges.'
                    : 'It is set to auto-merge once the upstream PR is merged and labeled `promote-to-production`.');
            if (existing) run('gh', ['pr', 'edit', existing, '--repo', repository, '--title', title, '--body', body]);
            else run('gh', ['pr', 'create', '--repo', repository, '--head', peerBranch, '--base', base,
                '--title', title, '--body', body]);
        }
    } finally {
        fs.rmSync(workspace, { recursive: true, force: true });
    }
}

// Per-base problems: a blocked version downgrade, or a failure to set auto-merge.
const baseErrors = {};

/**
 * Dependency downgrades the staged regeneration would make to the base's project files, as
 * `name from → to` with the files that carry each. Uncomparable specs are logged, not blocked.
 */
function stagedDowngrades(clone) {
    const changed = capture('git', ['diff', '--cached', '--name-only', '--diff-filter=M'], clone)
        .split('\n').filter(name => name.endsWith('package.json') || name.endsWith('.csproj'));
    const found = new Map();
    for (const file of changed) {
        const before = run('git', ['show', `HEAD:${file}`], clone, true);
        const after = fs.readFileSync(path.join(clone, file), 'utf8');
        const { downgrades, uncomparable } = findDowngrades(file, before, after);
        for (const one of uncomparable) console.log(`${repository}: cannot compare ${one.name} ${one.from} -> ${one.to} in ${file}`);
        for (const one of downgrades) {
            const key = `${one.name} ${one.from} → ${one.to}`;
            if (!found.has(key)) found.set(key, []);
            found.get(key).push(file);
        }
    }
    return found;
}

// Enables auto-merge (squash) on the base's open peer, or clears a pending auto-merge. When nothing
// blocks the PR, `gh pr merge --auto` merges it immediately. Failures are recorded per base so the
// other base is still handled and the status report can show them.
function setAutoMerge(base, enable) {
    // A base the sync could not bring up to date must not merge its previous content.
    if (enable && baseErrors[base]) return;
    const number = openPeer(base);
    if (!number) return;
    try {
        if (enable) {
            run('gh', ['pr', 'merge', number, '--repo', repository, '--auto', '--squash']);
        } else if (latestPeer(base)?.autoMergeRequest) {
            run('gh', ['pr', 'merge', number, '--repo', repository, '--disable-auto']);
        }
    } catch (error) {
        baseErrors[base] = `${enable ? 'enabling' : 'disabling'} auto-merge failed`;
        console.error(`${repository}#${number}: ${error.message}`);
    }
}

function writeStatus(failure) {
    if (!statusFile) return;
    const peers = bases.map(base => {
        let peer = null;
        let error = baseErrors[base] || null;
        try { peer = latestPeer(base); } catch (lookupError) { error = error || `status lookup failed: ${lookupError.message}`; }
        return {
            base,
            role: base === stagingBase ? 'staging' : 'production',
            peer: peer && { number: peer.number, url: peer.url, state: peer.state, autoMerge: !!peer.autoMergeRequest },
            error,
        };
    });
    fs.writeFileSync(statusFile, JSON.stringify({
        platform, repository, mode, failed: failure ? String(failure.message || failure) : null, peers,
    }, null, 2) + '\n');
}

let failure = null;
try {
    if (mode === 'close') {
        closePeers();
    } else {
        syncPeers();
        if (mode === 'merged') {
            setAutoMerge(stagingBase, true);
            setAutoMerge(productionBase, promote);
        }
    }
} catch (error) {
    failure = error;
}
writeStatus(failure);
if (failure) throw failure;
if (Object.keys(baseErrors).length) {
    for (const [base, error] of Object.entries(baseErrors)) console.error(`${repository} ${base}: ${error}`);
    process.exitCode = 1;
}

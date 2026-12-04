// Upserts one status comment on the upstream PR listing every downstream peer PR. Reads the
// per-repository status files written by sync-downstream.mjs. Driven by
// .github/workflows/sync-downstream-prs.yml.
import { execFileSync } from 'node:child_process';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const HERE = path.dirname(fileURLToPath(import.meta.url));
const ROOT = path.resolve(HERE, '..', '..');
const required = name => process.env[name] || (() => { throw new Error(`${name} is required`); })();
const upstreamRepository = required('UPSTREAM_REPOSITORY');
const upstreamPr = required('UPSTREAM_PR');
const statusDir = required('STATUS_DIR');
const runUrl = required('RUN_URL');
const mode = required('MODE');
const promote = process.env.PROMOTE === 'true';
const fullSync = process.env.FULL_SYNC === 'true';
const MARKER = '<!-- downstream-sync-status -->';

const targets = JSON.parse(fs.readFileSync(path.join(ROOT, '.github/downstream-targets.json'), 'utf8'));
const statuses = new Map();
if (fs.existsSync(statusDir)) {
    for (const file of fs.readdirSync(statusDir).filter(name => name.endsWith('.json'))) {
        const status = JSON.parse(fs.readFileSync(path.join(statusDir, file), 'utf8'));
        statuses.set(status.platform, status);
    }
}

function cell(status, role) {
    if (!status) return '⚠️ sync job did not report; see the run';
    const entry = status.peers.find(one => one.role === role);
    const parts = [];
    const peer = entry?.peer;
    if (!peer) parts.push('no changes');
    else {
        const state = { OPEN: 'open', MERGED: 'merged', CLOSED: 'closed' }[peer.state] ?? peer.state.toLowerCase();
        parts.push(`[#${peer.number}](${peer.url}) ${state}${peer.state === 'OPEN' && peer.autoMerge ? ', auto-merge on' : ''}`);
    }
    if (entry?.error) parts.push(`⚠️ ${entry.error}`);
    if (status.failed) parts.push('⚠️ sync failed; see the run');
    return parts.join(' · ');
}

const rows = targets.map(target => {
    const status = statuses.get(target.platform);
    return `| ${target.repository_name} | ${cell(status, 'staging')} | ${cell(status, 'production')} |`;
});
const anyPeer = [...statuses.values()].some(status => status.peers.some(entry => entry.peer));
const anyProblem = targets.some(target => {
    const status = statuses.get(target.platform);
    return !status || status.failed || status.peers.some(entry => entry.error);
});

const stage = {
    sync: 'Staging peers will be set to auto-merge when this PR merges.',
    merged: 'Staging peers are set to auto-merge.',
    close: 'Downstream peers are closed.',
}[mode];
const production = mode === 'close' ? ''
    : promote
        ? (mode === 'merged' ? ' Production peers are set to auto-merge (`promote-to-production`).'
            : ' Production peers will be set to auto-merge when this PR merges (`promote-to-production`).')
        : ' Add `promote-to-production` to set production peers to auto-merge after this PR merges.';

const body = [
    MARKER,
    '### Downstream sample PRs',
    '',
    `${stage}${production} Downstream checks and reviews still gate every merge. ` +
        'Add `no-downstream-sync` to close all peers.',
    ...(fullSync && mode !== 'close'
        ? ['', '**Full sync** (`full-downstream-sync`): every emitted sample is regenerated, not only the samples this PR changes.']
        : []),
    '',
    '| Repository | Staging | Production |',
    '| --- | --- | --- |',
    ...rows,
    '',
    `<sub>Updated by [this run](${runUrl}).</sub>`,
].join('\n');

function gh(args) {
    return execFileSync('gh', args, { cwd: ROOT, encoding: 'utf8', stdio: ['ignore', 'pipe', 'inherit'] }).trim();
}

const existing = gh(['api', '--paginate', `repos/${upstreamRepository}/issues/${upstreamPr}/comments`,
    '--jq', `.[] | select(.body | startswith("${MARKER}")) | .id`]).split('\n').filter(Boolean)[0];

if (existing) {
    gh(['api', '-X', 'PATCH', `repos/${upstreamRepository}/issues/comments/${existing}`, '-f', `body=${body}`]);
    console.log(`Updated status comment ${existing}`);
} else if (anyPeer || anyProblem) {
    gh(['api', `repos/${upstreamRepository}/issues/${upstreamPr}/comments`, '-f', `body=${body}`]);
    console.log('Created status comment');
} else {
    // A PR with no downstream impact and no problems gets no comment.
    console.log('No downstream peers and no problems; no comment needed');
}
console.log(body);

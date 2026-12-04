import crypto from 'node:crypto';
import fs from 'node:fs';
import path from 'node:path';

function walkFiles(root, dir = root, found = []) {
    if (!fs.existsSync(dir)) return found;
    for (const entry of fs.readdirSync(dir, { withFileTypes: true })) {
        const full = path.join(dir, entry.name);
        if (entry.isDirectory()) walkFiles(root, full, found);
        else if (entry.isFile()) found.push(path.relative(root, full).split(path.sep).join('/'));
    }
    return found;
}

export function sampleNames(samplesRoot) {
    return walkFiles(samplesRoot).filter(name => name.endsWith('.json')).sort();
}

export function outputFolderForSample(sample) {
    if (!sample.endsWith('.json')) throw new Error(`sample path must end in .json: ${sample}`);
    return sample.slice(0, -'.json'.length);
}

/**
 * Digest of a sample's emitted folder. `transform(relative, content)` rewrites a file's content
 * before hashing (used to compare output as a downstream channel would receive it).
 */
export function outputDigest(outputRoot, sample, transform = null) {
    const folder = path.join(outputRoot, outputFolderForSample(sample));
    if (!fs.existsSync(folder)) return null;
    const hash = crypto.createHash('sha256');
    for (const relative of walkFiles(folder).sort()) {
        const content = fs.readFileSync(path.join(folder, relative));
        hash.update(relative);
        hash.update('\0');
        hash.update(transform ? transform(relative, content) : content);
        hash.update('\0');
    }
    return hash.digest('hex');
}

function platformSections(examplesRoot, platform) {
    const configured = platform.toLowerCase() === 'uno' ? 'winui' : platform.toLowerCase();
    return JSON.parse(fs.readFileSync(path.join(examplesRoot, 'config.json'), 'utf8')).platforms
        .filter(one => one.name === 'All' || one.name.toLowerCase() === configured);
}

export function emittableSampleNames(examplesRoot, platform, { testing = false } = {}) {
    const samplesRoot = path.join(examplesRoot, 'samples');
    const sections = platformSections(examplesRoot, platform);
    return sampleNames(samplesRoot).filter(sample => {
        const parsed = JSON.parse(fs.readFileSync(path.join(samplesRoot, sample), 'utf8'));
        if (parsed.export === false) return false;
        if (Array.isArray(parsed.export) &&
            !parsed.export.some(one => String(one).toLowerCase() === platform.toLowerCase())) return false;
        const relative = sample.toLowerCase();
        return !sections.some(section => (section.exclusions ?? []).some(rule => {
            const candidate = String(rule.path).replace(/\\/g, '/').replace(/^samples\//, '').toLowerCase();
            const matches = candidate.endsWith('/') ? relative.startsWith(candidate) : relative === candidate;
            return matches && !(testing && rule.test === true);
        }));
    });
}

/**
 * Compares the emitted folder belonging to every source sample in either revision.
 * Output folders deliberately preserve the source path without `.json`, so the result is directly
 * consumable by build selection and downstream synchronization.
 *
 * A sample that stops being emitted is `removed` only when its source JSON was deleted. When the
 * source still exists but the platform now excludes it, it is `excluded`: generation hands that
 * sample over (for example to a downstream repository that maintains it by hand), so consumers
 * must neither build it nor delete its downstream folder.
 */
export function compareOutputTrees({
    baseOutput, headOutput, baseSamples, headSamples, baseIncluded = null, headIncluded = null,
    baseTransform = null, headTransform = null,
}) {
    const baseNames = new Set(baseIncluded ?? sampleNames(baseSamples));
    const headSources = new Set(sampleNames(headSamples));
    const headNames = new Set(headIncluded ?? headSources);
    const names = [...new Set([...baseNames, ...headNames])].sort();
    const changes = [];
    for (const sample of names) {
        const before = baseNames.has(sample) ? outputDigest(baseOutput, sample, baseTransform) : null;
        const after = headNames.has(sample) ? outputDigest(headOutput, sample, headTransform) : null;
        if (before === after) continue;
        const kind = before === null ? 'added'
            : after !== null ? 'modified'
            : headSources.has(sample) ? 'excluded' : 'removed';
        changes.push({ sample, folder: outputFolderForSample(sample), kind });
    }
    return changes;
}

/** Changes whose sample is emitted at head, so it is built and exported (`added`, `modified`). */
export function isEmittedChange(change) {
    return change.kind === 'added' || change.kind === 'modified';
}

/**
 * The changes a manifest records for a platform. `scope` is 'testing' or 'emission'; an emission
 * read for a downstream `channel` returns the changes as that channel receives them.
 */
export function readImpactManifest(file, platform, scope = 'testing', channel = null) {
    const manifest = JSON.parse(fs.readFileSync(file, 'utf8'));
    const entry = manifest.platforms?.[platform];
    const changes = channel ? entry?.channelEmissionChanges?.[channel] : entry?.[`${scope}Changes`];
    if (manifest.version !== 1 || !Array.isArray(changes)) {
        throw new Error(`impact manifest has no version 1 ${channel ? `${channel} ` : ''}` +
            `${scope} entry for ${platform}: ${file}`);
    }
    return changes;
}

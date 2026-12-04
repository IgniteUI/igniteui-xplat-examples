// Per-channel product package versions for downstream sample repositories.
//
// Each downstream repository has a staging base (vnext) and a production base (master/main), and
// the two can ship different product package versions. editor-templates/versions.json declares,
// per platform and channel, the version of every product package a generated project may name.
// Exports for a channel rewrite those versions in package.json and .csproj files.
//
// Coverage is strict: a written project file that names a product package the channel does not
// declare is an error, so a template can never leak an undeclared (for example pre-release)
// version into a channel unnoticed.
import fs from 'node:fs';
import path from 'node:path';

export const CHANNELS = ['staging', 'production'];

const PRODUCT_PACKAGE = /^(igniteui-|IgniteUI\.|Infragistics\.)/;

export function loadChannelVersions(examplesRoot) {
    const file = path.join(examplesRoot, 'editor-templates', 'versions.json');
    if (!fs.existsSync(file)) return null;
    return JSON.parse(fs.readFileSync(file, 'utf8'));
}

/** The platforms the map declares versions for. */
export function channelPlatforms(map) {
    return map ? Object.keys(map) : [];
}

/**
 * The { package: version } table for a platform and channel. A platform the map does not declare
 * gets an empty table: exporting it succeeds only while its written project files name no product
 * package (Uno's source overlay writes none), and fails as soon as one does.
 */
export function channelVersionsFor(map, platform, channel) {
    if (!CHANNELS.includes(channel)) {
        throw new Error(`unknown channel '${channel}'; expected ${CHANNELS.join(' or ')}`);
    }
    if (!map) throw new Error('editor-templates/versions.json is required to export for a channel');
    return map[platform]?.[channel] ?? {};
}

/**
 * Rewrites product package versions in a project file for a channel. Files other than package.json
 * and .csproj are returned unchanged. `versions` comes from channelVersionsFor.
 */
export function applyChannelVersions(relative, content, versions, label) {
    const name = relative.replace(/\\/g, '/').split('/').pop();
    const isPackageJson = name === 'package.json';
    if (!isPackageJson && !name.endsWith('.csproj')) return content;
    const missing = new Set();
    const replace = (all, prefix, pkg, _old, suffix) => {
        if (!PRODUCT_PACKAGE.test(pkg)) return all;
        const version = versions[pkg];
        if (version === undefined) {
            missing.add(pkg);
            return all;
        }
        return `${prefix}${version}${suffix}`;
    };
    const text = Buffer.isBuffer(content) ? content.toString('utf8') : String(content);
    const result = isPackageJson
        ? text.replace(/("([^"]+)"\s*:\s*")([^"]*)(")/g, replace)
        : text.replace(/(<PackageReference\s+Include="([^"]+)"\s+Version=")([^"]*)(")/g, replace);
    if (missing.size) {
        throw new Error(`${label}: editor-templates/versions.json has no version for ` +
            `${[...missing].sort().join(', ')} (named by ${relative})`);
    }
    return result;
}

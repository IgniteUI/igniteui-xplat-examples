// Detects dependency version downgrades between a downstream project file and the one the sync is
// about to write. Upstream (editor-templates/versions.json and the templates) is the source of
// versions, so a downgrade usually means a downstream bump that upstream has not caught up with;
// the sync refuses it unless the upstream PR carries the `allow-version-downgrade` label.

const VERSION = /^\s*(?:\^|~|>=|=|v)?\s*(\d+(?:\.\d+)*)(?:-([0-9A-Za-z.-]+))?(?:\+[0-9A-Za-z.-]+)?\s*$/;

/** The lowest version a spec allows (`^1.2.0` → 1.2.0), or null when it is not a single version. */
export function parseVersion(spec) {
    const match = VERSION.exec(String(spec));
    if (!match) return null;
    return { numbers: match[1].split('.').map(Number), prerelease: match[2] ? match[2].split('.') : [] };
}

function compareIdentifiers(a, b) {
    const numericA = /^\d+$/.test(a), numericB = /^\d+$/.test(b);
    if (numericA && numericB) return Number(a) - Number(b);
    if (numericA !== numericB) return numericA ? -1 : 1;
    return a < b ? -1 : a > b ? 1 : 0;
}

/** Semver-style ordering; also handles NuGet's four-part versions. */
export function compareVersions(a, b) {
    const length = Math.max(a.numbers.length, b.numbers.length);
    for (let i = 0; i < length; i++) {
        const difference = (a.numbers[i] ?? 0) - (b.numbers[i] ?? 0);
        if (difference !== 0) return difference;
    }
    if (!a.prerelease.length || !b.prerelease.length) return b.prerelease.length - a.prerelease.length;
    for (let i = 0; i < Math.min(a.prerelease.length, b.prerelease.length); i++) {
        const difference = compareIdentifiers(a.prerelease[i], b.prerelease[i]);
        if (difference !== 0) return difference;
    }
    return a.prerelease.length - b.prerelease.length;
}

/** { name: spec } for the dependencies a package.json or .csproj declares. */
export function projectDependencies(relative, text) {
    if (relative.endsWith('package.json')) {
        const parsed = JSON.parse(text);
        return Object.assign({}, parsed.dependencies, parsed.devDependencies, parsed.peerDependencies);
    }
    if (relative.endsWith('.csproj')) {
        const found = {};
        for (const match of text.matchAll(/<PackageReference\s+Include="([^"]+)"\s+Version="([^"]+)"/g)) {
            found[match[1]] = match[2];
        }
        return found;
    }
    return {};
}

/**
 * A project file with every dependency version replaced by `*`, for comparing output while
 * ignoring version-only changes. A version bump is its own downstream PR, never a reason to
 * regenerate samples. Files other than package.json and .csproj are returned unchanged.
 */
export function withoutDependencyVersions(relative, content) {
    const name = relative.replace(/\\/g, '/').split('/').pop();
    const text = Buffer.isBuffer(content) ? content.toString('utf8') : String(content);
    if (name === 'package.json') {
        const parsed = JSON.parse(text);
        for (const section of ['dependencies', 'devDependencies', 'peerDependencies']) {
            for (const dependency of Object.keys(parsed[section] ?? {})) parsed[section][dependency] = '*';
        }
        return JSON.stringify(parsed, null, 2);
    }
    if (name.endsWith('.csproj')) {
        return text.replace(/(<PackageReference\s+Include="[^"]+"\s+Version=")[^"]*(")/g, '$1*$2');
    }
    return content;
}

/**
 * A Blazor script moving from the module API the newer packages provide (`registerScript` imported
 * from `_content/IgniteUI.Blazor/api.js`) back to the global API (`igRegisterScript`). That reverts
 * a downstream migration just as a lower package version does, so it is treated as a downgrade.
 */
export function findScriptApiDowngrade(before, after) {
    const usedModuleApi = before.includes('_content/IgniteUI.Blazor/api.js');
    const usesGlobalApi = /\bigRegisterScript\(/.test(after);
    return usedModuleApi && usesGlobalApi
        ? [{ name: 'Blazor script API', from: 'module (api.js registerScript)', to: 'global (igRegisterScript)' }]
        : [];
}

/**
 * Dependencies whose version would go down, and those that cannot be compared (a spec that is not
 * a single version, such as `*` or a git URL). Added and removed dependencies are neither. For a
 * Blazor events.js, a script API downgrade (findScriptApiDowngrade).
 */
export function findDowngrades(relative, before, after) {
    if (relative.replace(/\\/g, '/').endsWith('wwwroot/events.js')) {
        return { downgrades: findScriptApiDowngrade(before, after), uncomparable: [] };
    }
    const old = projectDependencies(relative, before);
    const next = projectDependencies(relative, after);
    const downgrades = [], uncomparable = [];
    for (const [name, to] of Object.entries(next)) {
        const from = old[name];
        if (from === undefined || from === to) continue;
        const a = parseVersion(from), b = parseVersion(to);
        if (!a || !b) uncomparable.push({ name, from, to });
        else if (compareVersions(b, a) < 0) downgrades.push({ name, from, to });
    }
    return { downgrades, uncomparable };
}

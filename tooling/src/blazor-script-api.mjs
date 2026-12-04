// Blazor event and template scripts per downstream channel.
//
// The published product generator emits scripts against the global API (`igRegisterScript(...)`,
// `window.igTemplating.html`), which production (master) uses. Staging (vnext) has moved its
// scripts to the module API (`import { registerScript, html } from
// './_content/IgniteUI.Blazor/api.js'`), loaded as an ES module. For the channels listed here, an
// export rewrites a script that uses the global API into the module API and loads it as a module,
// exactly as vnext writes its scripts (checked against every vnext script that has a master
// counterpart). Scripts that do not use the global API are left as they are.
//
// Staging follows vnext even though the public staging package (26.2.16-beta.0) does not ship
// api.js: a staging sample with scripts then fails to load them until a package that ships api.js
// is published, which is preferred to reverting vnext's migration.

const API_IMPORT = "./_content/IgniteUI.Blazor/api.js";
const GLOBAL_REGISTRATION = /\bigRegisterScript\(/;
const MODULE_API_CHANNELS = new Set(['staging']);

/** Whether a Blazor export for this channel writes its scripts against the module API. */
export function usesModuleScriptApi(platform, channel) {
    return platform === 'Blazor' && MODULE_API_CHANNELS.has(channel);
}

/**
 * The project's files with its event scripts on the module API: events.js rewritten and loaded as
 * a module by index.html. A project whose events.js does not use the global API is returned as is.
 */
export function withModuleScriptApi(files) {
    const script = files['wwwroot/events.js'];
    if (script === undefined || !GLOBAL_REGISTRATION.test(String(script))) return files;
    const html = files['wwwroot/index.html'];
    if (html === undefined || !String(html).includes('<script src="events.js"></script>')) {
        throw new Error('a Blazor project with event scripts must load events.js from wwwroot/index.html');
    }
    return {
        ...files,
        'wwwroot/events.js': toModuleScriptApi(String(script)),
        'wwwroot/index.html': loadScriptsAsModule(String(html)),
    };
}

/** Rewrites one events.js from the global script API to the module API. */
export function toModuleScriptApi(source) {
    if (!GLOBAL_REGISTRATION.test(source)) return source;
    const newline = source.includes('\r\n') ? '\r\n' : '\n';
    let text = source
        // `html` becomes an import instead of a lookup inside each registration.
        .replace(/^[ \t]*(?:var|let|const) html = window\.igTemplating\.html;[ \t]*\r?\n/gm, '')
        .replace(/\bigRegisterScript\(/g, 'registerScript(')
        // Registrations are top-level statements; `false` is the module API's default for the
        // third argument, so a registration closing with it closes without it.
        .replace(/^\}, false\);/gm, '});');
    const names = /\bhtml`/.test(text) || /\bhtml\s*\(/.test(text) ? 'registerScript, html' : 'registerScript';
    const body = text.replace(/^﻿/, '').replace(/^(?:[ \t]*\r?\n)+/, '');
    return `import { ${names} } from '${API_IMPORT}';${newline}${newline}${body}`;
}

/** Loads events.js as a module in a Blazor index.html. */
export function loadScriptsAsModule(indexHtml) {
    return indexHtml.replace(/<script src="events\.js"><\/script>/g, '<script type="module" src="events.js"></script>');
}

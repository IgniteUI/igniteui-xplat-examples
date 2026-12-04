import assert from 'node:assert/strict';
import { execFileSync } from 'node:child_process';
import { createRequire } from 'node:module';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import test from 'node:test';
import { fileURLToPath } from 'node:url';
import {
    compareOutputTrees, emittableSampleNames, outputFolderForSample,
} from '../src/output-impact.mjs';

const ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const CLI = path.join(ROOT, 'src', 'cli.mjs');
const require = createRequire(import.meta.url);
require('../src/dom-shim.cjs');
const { emitLibrary, emitProject } = require('../dist/codegen-api.cjs');

test('maps emitted folder diffs back to added, modified, and removed samples', () => {
    const workspace = fs.mkdtempSync(path.join(os.tmpdir(), 'xplat-impact-test-'));
    const write = (relative, content) => {
        const file = path.join(workspace, relative);
        fs.mkdirSync(path.dirname(file), { recursive: true });
        fs.writeFileSync(file, content);
    };
    try {
        for (const sample of ['same.json', 'changed.json', 'removed.json']) {
            write(`base-samples/group/${sample}`, '{}');
        }
        for (const sample of ['same.json', 'changed.json', 'added.json']) {
            write(`head-samples/group/${sample}`, '{}');
        }
        write('base-output/group/same/file.ts', 'same');
        write('head-output/group/same/file.ts', 'same');
        write('base-output/group/changed/file.ts', 'before');
        write('head-output/group/changed/file.ts', 'after');
        write('base-output/group/removed/file.ts', 'removed');
        write('head-output/group/added/file.ts', 'added');

        const changes = compareOutputTrees({
            baseOutput: path.join(workspace, 'base-output'),
            headOutput: path.join(workspace, 'head-output'),
            baseSamples: path.join(workspace, 'base-samples'),
            headSamples: path.join(workspace, 'head-samples'),
        });
        assert.deepEqual(changes, [
            { sample: 'group/added.json', folder: 'group/added', kind: 'added' },
            { sample: 'group/changed.json', folder: 'group/changed', kind: 'modified' },
            { sample: 'group/removed.json', folder: 'group/removed', kind: 'removed' },
        ]);
        assert.equal(outputFolderForSample('grids/data-grid/performance.json'),
            'grids/data-grid/performance');
    } finally {
        fs.rmSync(workspace, { recursive: true, force: true });
    }
});

test('a sample that stops being emitted is excluded, not removed, while its source exists', () => {
    const workspace = fs.mkdtempSync(path.join(os.tmpdir(), 'xplat-impact-excluded-test-'));
    const write = (relative, content) => {
        const file = path.join(workspace, relative);
        fs.mkdirSync(path.dirname(file), { recursive: true });
        fs.writeFileSync(file, content);
    };
    try {
        for (const sample of ['handed-over.json', 'deleted.json']) write(`base-samples/group/${sample}`, '{}');
        write('head-samples/group/handed-over.json', '{}');
        write('base-output/group/handed-over/file.ts', 'generated');
        write('base-output/group/deleted/file.ts', 'generated');

        const changes = compareOutputTrees({
            baseOutput: path.join(workspace, 'base-output'),
            headOutput: path.join(workspace, 'head-output'),
            baseSamples: path.join(workspace, 'base-samples'),
            headSamples: path.join(workspace, 'head-samples'),
            baseIncluded: ['group/handed-over.json', 'group/deleted.json'],
            headIncluded: [],
        });
        assert.deepEqual(changes, [
            { sample: 'group/deleted.json', folder: 'group/deleted', kind: 'removed' },
            { sample: 'group/handed-over.json', folder: 'group/handed-over', kind: 'excluded' },
        ]);
    } finally {
        fs.rmSync(workspace, { recursive: true, force: true });
    }
});

test('a shared template output change selects every sample folder it changes', () => {
    const workspace = fs.mkdtempSync(path.join(os.tmpdir(), 'xplat-template-impact-test-'));
    try {
        for (const sample of ['one', 'two', 'three']) {
            const source = path.join(workspace, 'samples', `${sample}.json`);
            const before = path.join(workspace, 'before', sample, 'template.txt');
            const after = path.join(workspace, 'after', sample, 'template.txt');
            for (const file of [source, before, after]) fs.mkdirSync(path.dirname(file), { recursive: true });
            fs.writeFileSync(source, '{}');
            fs.writeFileSync(before, 'old shared template');
            fs.writeFileSync(after, 'new shared template');
        }
        const changes = compareOutputTrees({
            baseOutput: path.join(workspace, 'before'),
            headOutput: path.join(workspace, 'after'),
            baseSamples: path.join(workspace, 'samples'),
            headSamples: path.join(workspace, 'samples'),
        });
        assert.deepEqual(changes.map(change => change.sample), ['one.json', 'three.json', 'two.json']);
    } finally {
        fs.rmSync(workspace, { recursive: true, force: true });
    }
});

test('keeps test-opted exclusions out of the downstream emission impact set', () => {
    const workspace = fs.mkdtempSync(path.join(os.tmpdir(), 'xplat-impact-config-test-'));
    const samples = path.join(workspace, 'samples');
    fs.mkdirSync(path.join(samples, 'group'), { recursive: true });
    fs.writeFileSync(path.join(samples, 'group/normal.json'), '{}');
    fs.writeFileSync(path.join(samples, 'group/test-only.json'), '{}');
    fs.writeFileSync(path.join(workspace, 'config.json'), JSON.stringify({
        platforms: [{ name: 'WebComponents', exclusions: [
            { path: 'group/test-only.json', test: true },
        ] }],
    }));
    try {
        assert.deepEqual(emittableSampleNames(workspace, 'WebComponents'), ['group/normal.json']);
        assert.deepEqual(emittableSampleNames(workspace, 'WebComponents', { testing: true }),
            ['group/normal.json', 'group/test-only.json']);
    } finally {
        fs.rmSync(workspace, { recursive: true, force: true });
    }
});

test('includes published Sankey descriptions in the required runtime sample set', () => {
    const examplesRoot = path.resolve(ROOT, '..');
    const knownIssues = JSON.parse(fs.readFileSync(
        path.join(ROOT, 'runtime/known-issues.json'), 'utf8'));
    const quarantined = new Set(knownIssues.map(issue => issue.sample));
    const samples = emittableSampleNames(examplesRoot, 'WebComponents', { testing: true });
    const required = new Set(samples.filter(name => !quarantined.has(name)));
    const sankeySamples = samples.filter(name => /sankey/i.test(name));

    assert.ok(sankeySamples.length > 0);
    for (const name of sankeySamples) {
        assert.ok(required.has(name), `${name} must remain in the required runtime sample set`);
        JSON.parse(fs.readFileSync(path.join(examplesRoot, 'samples', name), 'utf8'));
    }
});

test('applies an emission impact manifest without touching unrelated downstream folders', () => {
    const workspace = fs.mkdtempSync(path.join(os.tmpdir(), 'xplat-impact-export-test-'));
    const output = path.join(workspace, 'samples');
    const manifest = path.join(workspace, 'impact.json');
    const stale = path.join(output, 'gauges/linear-gauge/needle/stale.txt');
    const removed = path.join(output, 'gauges/linear-gauge/removed/stale.txt');
    const excluded = path.join(output, 'gauges/linear-gauge/handed-over/keep.txt');
    const unrelated = path.join(output, 'manually-maintained/keep.txt');
    for (const file of [stale, removed, excluded, unrelated]) {
        fs.mkdirSync(path.dirname(file), { recursive: true });
        fs.writeFileSync(file, 'old');
    }
    fs.writeFileSync(manifest, JSON.stringify({
        version: 1,
        platforms: {
            WebComponents: {
                emissionChanges: [
                    { sample: 'gauges/linear-gauge/needle.json', folder: 'gauges/linear-gauge/needle', kind: 'modified' },
                    { sample: 'gauges/linear-gauge/removed.json', folder: 'gauges/linear-gauge/removed', kind: 'removed' },
                    { sample: 'gauges/linear-gauge/handed-over.json', folder: 'gauges/linear-gauge/handed-over', kind: 'excluded' },
                ],
                testingChanges: [],
            },
        },
    }));
    try {
        execFileSync(process.execPath, [CLI, 'export', '--platform=WebComponents',
            `--impact-manifest=${manifest}`, `--output=${output}`, '--clean'],
        { cwd: ROOT, stdio: 'pipe' });
        assert.equal(fs.existsSync(stale), false);
        assert.equal(fs.existsSync(path.join(output,
            'gauges/linear-gauge/needle/src/index.ts')), true);
        assert.equal(fs.existsSync(path.dirname(removed)), false);
        assert.equal(fs.readFileSync(excluded, 'utf8'), 'old');
        assert.equal(fs.readFileSync(unrelated, 'utf8'), 'old');
    } finally {
        fs.rmSync(workspace, { recursive: true, force: true });
    }
});

test('emits a complete sample project through the product renderer', () => {
    const output = fs.mkdtempSync(path.join(os.tmpdir(), 'xplat-project-test-'));
    try {
        execFileSync(process.execPath, [
            CLI, 'export', '--platform=WebComponents',
            '--source=../samples/gauges/linear-gauge/needle.json',
            `--output=${output}`, '--clean',
        ], { cwd: ROOT, stdio: 'pipe' });
        const generated = path.join(output, 'gauges/linear-gauge/needle/src/index.ts');
        assert.equal(fs.existsSync(generated), true);
        assert.match(fs.readFileSync(generated, 'utf8'), /IgcLinearGaugeComponent/);
    } finally {
        fs.rmSync(output, { recursive: true, force: true });
    }
});

test('emits Angular map imagery as a background model instead of an element', () => {
    const output = fs.mkdtempSync(path.join(os.tmpdir(), 'xplat-angular-map-test-'));
    try {
        execFileSync(process.execPath, [
            CLI, 'export', '--platform=Angular',
            '--source=../samples/maps/geo-map/display-all-imagery.json',
            `--output=${output}`, '--clean',
        ], { cwd: ROOT, stdio: 'pipe' });
        const root = path.join(output, 'maps/geo-map/display-all-imagery/src');
        const html = fs.readFileSync(path.join(root, 'app.component.html'), 'utf8');
        const source = fs.readFileSync(path.join(root, 'app.component.ts'), 'utf8');
        assert.doesNotMatch(html, /igx-open-street-map-imagery/);
        assert.match(source, /new IgxOpenStreetMapImagery\(\)/);
        assert.match(source, /this\.map\.backgroundContent = this\.osmImagery/);
    } finally {
        fs.rmSync(output, { recursive: true, force: true });
    }
});

test('adapts current Angular ZoomSlider and DataGrid template-column APIs', () => {
    const output = fs.mkdtempSync(path.join(os.tmpdir(), 'xplat-angular-current-api-test-'));
    try {
        for (const sample of ['charts/zoomslider/overview.json', 'charts/sparkline/grid.json']) {
            execFileSync(process.execPath, [
                CLI, 'export', '--platform=Angular', `--source=../samples/${sample}`,
                `--output=${output}`, '--clean',
            ], { cwd: ROOT, stdio: 'pipe' });
        }
        const zoom = fs.readFileSync(path.join(output,
            'charts/zoomslider/overview/src/app.component.ts'), 'utf8');
        assert.match(zoom, /IgxZoomSliderComponent[^;]+igniteui-angular-charts/s);
        assert.doesNotMatch(zoom, /igniteui-angular-navigation/);

        const sparkRoot = path.join(output, 'charts/sparkline/grid/src');
        const html = fs.readFileSync(path.join(sparkRoot, 'app.component.html'), 'utf8');
        const source = fs.readFileSync(path.join(sparkRoot, 'app.component.ts'), 'utf8');
        assert.doesNotMatch(html, /\[template\]=/);
        assert.match(html, /\(cellUpdating\)="this\.dataGridSparklineTemplateCellUpdating/);
        assert.match(source, /createEmbeddedView\(\{ \$implicit: args\.cellInfo \}\)/);
    } finally {
        fs.rmSync(output, { recursive: true, force: true });
    }
});

test('adapts current Angular DataGrid auxiliary modules and shared holder state', () => {
    const examplesRoot = path.resolve(ROOT, '..');
    const emit = relative => emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples', relative), 'utf8'),
        'Angular', { examplesRoot });

    const chooser = emit('grids/data-grid/column-chooser-picker.json');
    assert.match(chooser.files['src/app.module.ts'],
        /IgxColumnChooserModule[^;]+igniteui-angular-data-grids/s);
    assert.doesNotMatch(chooser.files['src/app.module.ts'], /igniteui-angular-grids/);

    const layout = emit('grids/data-grid/load-save-layout.json');
    const declarations = layout.files['src/app.component.ts'].match(/public savedLayout:/g) ?? [];
    assert.equal(declarations.length, 1);
});

test('emits Angular shape sources as models and keeps map readers explicitly scoped', () => {
    const examplesRoot = path.resolve(ROOT, '..');
    const emit = relative => emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples', relative), 'utf8'),
        'Angular', { examplesRoot });

    const direct = emit('maps/geo-map/binding-shp-polylines.json');
    assert.doesNotMatch(direct.files['src/app.component.html'], /igx-shape-data-source/);
    assert.match(direct.files['src/app.component.ts'], /new IgxShapeDataSource\(\)/);
    assert.match(direct.files['src/app.component.ts'],
        /this\.geographicPolylineSeries1\.shapefileDataSource = this\.codegenShapeData0/);

    const loaded = emit('maps/geo-map/binding-shp-file.json');
    assert.match(loaded.files['src/app.component.ts'],
        /readRoutes\([^)]*map: IgxGeographicMapComponent\)/);
    const readerType = loaded.files['src/app.component.ts'].split('@Component')[0];
    assert.doesNotMatch(readerType, /var map = this\.map/);

    const styling = emit('maps/geo-map/shape-styling-random.json').files['src/app.component.ts'];
    assert.match(styling, /import \{ Style \} from 'igniteui-angular-core'/);
});

test('emits React map imagery as a model and empty gauge ranges without children', () => {
    const examplesRoot = path.resolve(ROOT, '..');
    const emit = relative => emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples', relative), 'utf8'),
        'React', { examplesRoot });

    const map = emit('maps/geo-map/display-osm-imagery.json').files['src/index.tsx'];
    assert.doesNotMatch(map, /<IgrOpenStreetMapImagery/);
    assert.match(map, /new IgrOpenStreetMapImagery\(\)/);
    assert.match(map, /r\.backgroundContent = this\.osmImagery/);

    const gauge = emit('gauges/radial-gauge/type-half.json').files['src/index.tsx'];
    assert.doesNotMatch(gauge, /<\/IgrRadialGaugeRange>/);
    assert.match(gauge, /<IgrRadialGaugeRange[\s\S]*?\/>/);

    const zoom = emit('charts/zoomslider/overview.json').files['src/index.tsx'];
    assert.match(zoom, /IgrZoomSlider[^;]+igniteui-react-charts/s);
    assert.doesNotMatch(zoom, /igniteui-react-navigation/);

    const shape = emit('maps/geo-map/binding-shp-polylines.json').files['src/index.tsx'];
    assert.doesNotMatch(shape, /<IgrShapeDataSource/);
    assert.match(shape, /IgrShapeDataSource[^;]+igniteui-react-core/s);
    assert.match(shape, /ref=\{this\.geographicPolylineSeries1Ref\}/);
    assert.match(shape, /r\.shapefileDataSource = this\.codegenShapeData0/);

    const chooser = emit('grids/data-grid/column-chooser-picker.json').files['src/index.tsx'];
    assert.match(chooser, /IgrColumnChooser[^;]+igniteui-react-data-grids/s);

    const bubble = emit('maps/geo-map/type-scatter-bubble-series.json').files['src/index.tsx'];
    assert.match(bubble, /IgrSizeScale[^;]+igniteui-react-charts/s);
    assert.doesNotMatch(bubble, /IgrSizeScale[^;]+igniteui-react-maps/s);

    const area = emit('maps/geo-map/type-scatter-area-series.json').files['src/index.tsx'];
    assert.match(area, /IgrCustomPaletteColorScale[^;]+igniteui-react-charts/s);
    assert.doesNotMatch(area, /IgrCustomPaletteColorScale[^;]+igniteui-react-maps/s);
    assert.doesNotMatch(area, /<IgrCustomPaletteColorScale[^>]+\bpalette=/s);
    assert.match(area, /r\.palette = \["rgba\(32, 146, 252, 0\.5\)"/);

    const styling = emit('maps/geo-map/shape-styling-random.json').files['src/index.tsx'];
    assert.match(styling, /Style[^;]+igniteui-react-core/s);
    assert.match(styling, /IgrGeographicShapeSeriesBase/);
    assert.doesNotMatch(chooser, /igniteui-react-grids/);

    const layout = emit('grids/data-grid/load-save-layout.json').files['src/index.tsx'];
    assert.equal((layout.match(/\bsavedLayout:/g) ?? []).length, 1);
});

test('finds and expands json-snippet fences without an Astro pipeline', () => {
    const workspace = fs.mkdtempSync(path.join(os.tmpdir(), 'xplat-markdown-test-'));
    const input = path.join(workspace, 'topic.mdx');
    const output = path.join(workspace, 'out');
    fs.writeFileSync(input, [
        '# Gauge',
        '',
        '```json-snippet',
        '{ "type": "LinearGauge", "height": "80px", "value": 50 }',
        '```',
        '',
    ].join('\n'));
    try {
        execFileSync(process.execPath, [
            CLI, 'snippets', `--source=${input}`, `--output=${output}`,
            '--platform=WebComponents',
        ], { cwd: ROOT, stdio: 'pipe' });
        const generated = fs.readFileSync(path.join(output, 'WebComponents/topic.mdx'), 'utf8');
        assert.doesNotMatch(generated, /json-snippet/);
        assert.match(generated, /igc-linear-gauge/);
    } finally {
        fs.rmSync(workspace, { recursive: true, force: true });
    }
});

test('uses the current Web Components package for ZoomSlider', () => {
    const examplesRoot = path.resolve(ROOT, '..');
    const project = emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples/charts/zoomslider/overview.json'), 'utf8'),
        'WebComponents', { examplesRoot });
    assert.match(project.files['src/index.ts'], /IgcZoomSliderComponent[^;]+igniteui-webcomponents-charts/s);
    assert.doesNotMatch(project.files['src/index.ts'], /igniteui-webcomponents-navigation/);

    const map = emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples/maps/geo-map/display-osm-imagery.json'), 'utf8'),
        'WebComponents', { examplesRoot });
    assert.doesNotMatch(map.files['index.html'], /igc-open-street-map-imagery/);
    assert.match(map.files['src/index.ts'], /new IgcOpenStreetMapImagery\(\)/);
    assert.match(map.files['src/index.ts'], /this\.map\.backgroundContent = this\.osmImagery/);

    const bing = emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples/maps/geo-map/display-bing-imagery.json'), 'utf8'),
        'WebComponents', { examplesRoot });
    assert.doesNotMatch(bing.files['src/index.ts'], /getElementById\([^\n]+Imagery/);
    assert.match(bing.files['src/index.ts'], /new IgcBingMapsMapImagery\(\)/);

    const chooser = emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples/grids/data-grid/column-chooser-picker.json'), 'utf8'),
        'WebComponents', { examplesRoot });
    assert.match(chooser.files['src/index.ts'], /IgcColumnChooserModule[^;]+igniteui-webcomponents-data-grids/s);

    const layout = emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples/grids/data-grid/load-save-layout.json'), 'utf8'),
        'WebComponents', { examplesRoot });
    assert.equal((layout.files['src/index.ts'].match(/\bsavedLayout:/g) ?? []).length, 1);

    const styling = emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples/maps/geo-map/shape-styling-random.json'), 'utf8'),
        'WebComponents', { examplesRoot }).files['src/index.ts'];
    assert.match(styling, /Style[^;]+igniteui-webcomponents-core/s);
    assert.match(styling, /IgcGeographicShapeSeriesBaseComponent/);
});

test('adapts current Blazor collection and tooltip context APIs', () => {
    const examplesRoot = path.resolve(ROOT, '..');
    const selection = emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples/charts/category-chart/custom-selection.json'), 'utf8'),
        'Blazor', { examplesRoot });
    assert.match(selection.files['SelectableData.cs'], /using System\.Collections\.ObjectModel;/);

    const tooltip = emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples/charts/data-chart/tooltip-template.json'), 'utf8'),
        'Blazor', { examplesRoot });
    assert.match(tooltip.files['App.razor'], /RenderFragment<IgbDataContext>/);
    assert.doesNotMatch(tooltip.files['App.razor'], /IgbChartTooltipContext/);

    const cellEditing = emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples/grids/data-grid/cell-editing.json'), 'utf8'),
        'Blazor', { examplesRoot });
    assert.match(cellEditing.files['App.razor'], /Width="@\(new IgbColumnWidth\(1, 150, true\)\)"/);
    assert.doesNotMatch(cellEditing.files['App.razor'], /Width="\*>/);

    const annotations = emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples/charts/category-chart/line-chart-with-annotations.json'), 'utf8'),
        'Blazor', { examplesRoot });
    assert.match(annotations.files['App.razor'], /PropertyEditorValueType\.Boolean1/);
    assert.doesNotMatch(annotations.files['App.razor'], /PropertyEditorValueType\.Boolean\b/);

    const highFrequency = emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples/charts/category-chart/high-frequency.json'), 'utf8'),
        'Blazor', { examplesRoot });
    assert.match(highFrequency.files['App.razor'], /chart\.DataSource = data/);
    assert.doesNotMatch(highFrequency.files['App.razor'], /chart\.ItemsSource/);

    const highVolume = emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples/charts/category-chart/high-volume.json'), 'utf8'),
        'Blazor', { examplesRoot });
    assert.doesNotMatch(highVolume.files['App.razor'], /chart\.ItemsSource/);

    const performance = emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples/grids/data-grid/performance.json'), 'utf8'),
        'Blazor', { examplesRoot });
    assert.match(performance.files['SalesPersonsData.cs'], /static Task<SalesPersonsData> Fetch\(\)/);

    const live = emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples/grids/data-grid/binding-live-data.json'), 'utf8'),
        'Blazor', { examplesRoot });
    assert.match(live.files['App.razor'], /IgniteUI\.Blazor\.Controls\.ListSortDirection\.Descending/);
    assert.match(live.files['App.razor'], /DataGridApplyLiveDataGrouping\(IgbPropertyEditorPropertyDescriptionChangedEventArgs args\)/);

    const layout = emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples/grids/data-grid/load-save-layout.json'), 'utf8'),
        'Blazor', { examplesRoot });
    assert.equal((layout.files['App.razor'].match(/public string SavedLayout/g) ?? []).length, 1);

    const dataModel = emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples/maps/geo-map/binding-data-model.json'), 'utf8'),
        'Blazor', { examplesRoot });
    assert.match(dataModel.files['App.razor'], /class FlightInfo/);

    const sparkline = emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples/charts/sparkline/display-types.json'), 'utf8'),
        'Blazor', { examplesRoot });
    assert.match(sparkline.files['SparklineWaveData.cs'], /class SparklineWaveData/);

    const airplane = emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples/charts/data-chart/type-scatter-polygon-series.json'), 'utf8'),
        'Blazor', { examplesRoot });
    assert.match(airplane.files['App.razor'], /AirplaneSeatFillStyling/);

    const airplaneOutline = emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples/charts/data-chart/type-scatter-polyline-series.json'), 'utf8'),
        'Blazor', { examplesRoot });
    assert.match(airplaneOutline.files['App.razor'], /AirplaneSeatStrokeStyling/);

    const filter = emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples/grids/data-grid/column-filter-expressions.json'), 'utf8'),
        'Blazor', { examplesRoot });
    assert.match(filter.files['App.razor'], /this\.filterColumnEditor/);
    assert.doesNotMatch(filter.files['App.razor'], /this\.FilterColumnEditor/);

    const magnetic = emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples/charts/data-chart/type-scatter-area-series.json'), 'utf8'),
        'Blazor', { examplesRoot });
    assert.match(magnetic.files['ScatterMagneticFieldData.cs'], /class ScatterMagneticFieldData/);

    const dense = emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples/charts/data-chart/type-scatter-hd-series.json'), 'utf8'),
        'Blazor', { examplesRoot });
    assert.match(dense.files['ScatterHighDensityData.cs'], /class ScatterHighDensityData/);

    const userAnnotation = emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples/charts/data-chart/user-annotation-layer.json'), 'utf8'),
        'Blazor', { examplesRoot });
    assert.match(userAnnotation.files['App.razor'], /UserAnnotationInformationRequestedScript="DataChartUserAnnotationRequested"/);
    assert.match(userAnnotation.files['wwwroot/events.js'], /igRegisterScript\("DataChartUserAnnotationRequested"/);
    assert.match(userAnnotation.files['wwwroot/events.js'], /info\.label = labelInput\.value/);
    assert.match(userAnnotation.files['wwwroot/events.js'], /chart\.finishAnnotationFlow\(info\)/);

    const doughnut = emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples/charts/doughnut-chart/selection.json'), 'utf8'),
        'Blazor', { examplesRoot });
    assert.match(doughnut.files['App.razor'], /this\.selectedSlice/);
    assert.doesNotMatch(doughnut.files['App.razor'], /this\.SelectedSlice/);

    const map = emitProject(
        fs.readFileSync(path.join(examplesRoot, 'samples/maps/geo-map/binding-multiple-shapes.json'), 'utf8'),
        'Blazor', { examplesRoot });
    assert.match(map.files['App.razor'], /sdsPolygons\.ImportCompleted \+= readers\.ReadPolygons/);
    assert.match(map.files['App.razor'], /sdsLocations\.ImportCompleted \+= readers\.ReadPoints/);
    assert.match(map.files['App.razor'], /record\.FieldValues\["POPULATION"\]/);
    assert.match(map.files['App.razor'], /record\.Points\[0\]\[0\]\.Y/);
    assert.match(map.files['App.razor'], /symbolSeries\.DataSource = geoLocations/);
    assert.match(map.files['WorldCities.cs'], /class WorldCities/);
    assert.match(map.files['App.razor'], /GetPointData|DataBind/);
});

test('emits and type-compiles a library item on every hosted web platform', () => {
    for (const platform of ['Angular', 'React', 'WebComponents']) {
        execFileSync(process.execPath, [
            CLI, 'library-check', `--platform=${platform}`, '--only=SalesData',
        ], { cwd: ROOT, stdio: 'pipe' });
    }
});

test('type-compiles React JSX handlers and Angular JSON format handlers', () => {
    execFileSync(process.execPath, [
        CLI, 'library-check', '--platform=React',
        '--only=TestsAddNameTooltip,TestsAddStaticTextTooltip',
    ], { cwd: ROOT, stdio: 'pipe' });
    execFileSync(process.execPath, [
        CLI, 'library-check', '--platform=Angular',
        '--only=TestsAddBulletGraphLabelFormatSpecifier,TestsAddDataLegendValueFormatSpecifier,TestsAddGaugeLabelFormatSpecifier',
    ], { cwd: ROOT, stdio: 'pipe' });
});

test('emits Blazor CSS when a style-only handler intentionally omits its script', () => {
    const emitted = emitLibrary('Blazor', {
        examplesRoot: path.resolve(ROOT, '..'),
        templatesRoot: path.join(ROOT, 'library-templates'),
        only: ['ChartStyleTest'],
    });

    assert.deepEqual(emitted.problems, []);
    assert.match(emitted.files['ChartStyleTest.css'], /--title-text-color:\s*red/);
    assert.equal(emitted.files['ChartStyleTest.js'], undefined);
    assert.doesNotMatch(emitted.manager, /ChartStyleTest/);
});

test('emits Blazor data types required by changed handlers and shape data items', () => {
    const emitted = emitLibrary('Blazor', {
        examplesRoot: path.resolve(ROOT, '..'),
        templatesRoot: path.join(ROOT, 'library-templates'),
        only: [
            'CategoryChartCustomSelectionPointerDown',
            'TestScatterShapeData1',
            'TestScatterShapeData8',
        ],
    });

    assert.deepEqual(emitted.problems, []);
    assert.match(emitted.files['SelectableData.cs'], /class SelectableData\b/);
    assert.match(emitted.files['TestScatterShapeData1.cs'], /class TestScatterShapeData1\b/);
    assert.match(emitted.files['TestScatterShapeData8.cs'], /class TestScatterShapeData8\b/);
});

test('temporarily skips accessibility items during library emission', () => {
    for (const platform of ['Angular', 'React', 'WebComponents', 'Blazor', 'WinUI', 'Uno']) {
        const emitted = emitLibrary(platform, {
            examplesRoot: path.resolve(ROOT, '..'),
            templatesRoot: path.join(ROOT, 'library-templates'),
            only: ['SalesData', 'AccessibilityFutureItem', 'TestsAccessibilityNodeAddAction'],
        });

        assert.deepEqual(emitted.problems, []);
        assert.equal(Object.keys(emitted.files)
            .some(name => name.startsWith('TestsAccessibilityNodeAddAction')), false);
        assert.doesNotMatch(emitted.manager, /TestsAccessibilityNodeAddAction/);
        assert.ok(emitted.files[`SalesData.${['Angular', 'React', 'WebComponents'].includes(platform) ? 'ts' : 'cs'}`]);
    }
});

test('emits JSX tooltip handlers as TSX and type-compiles their library', () => {
    const emitted = emitLibrary('React', {
        examplesRoot: path.resolve(ROOT, '..'),
        templatesRoot: path.join(ROOT, 'library-templates'),
        only: ['TestsAddNameTooltip', 'TestsAddStaticTextTooltip'],
    });
    assert.deepEqual(emitted.problems, []);
    for (const item of ['TestsAddNameTooltip', 'TestsAddStaticTextTooltip']) {
        assert.ok(emitted.files[`${item}.tsx`], item);
        assert.equal(emitted.files[`${item}.ts`], undefined);
    }
    execFileSync(process.execPath, [
        CLI, 'library-check', '--platform=React',
        '--only=TestsAddNameTooltip,TestsAddStaticTextTooltip',
    ], { cwd: ROOT, stdio: 'pipe' });
});

test('emits a Blazor Razor library with data, handlers, manager, and project', () => {
    const output = fs.mkdtempSync(path.join(os.tmpdir(), 'xplat-blazor-library-test-'));
    try {
        execFileSync(process.execPath, [
            CLI, 'library', '--platform=Blazor',
            '--only=SalesData,PropertyEditorInitAggregationsOnViewInit',
            `--output=${output}`, '--clean',
        ], { cwd: ROOT, stdio: 'pipe' });
        for (const file of ['SalesData.cs', 'PropertyEditorInitAggregationsOnViewInitHolder.razor',
            'LibraryManager.cs', 'BlazorLibrary.csproj']) {
            assert.equal(fs.existsSync(path.join(output, file)), true, file);
        }
        assert.match(fs.readFileSync(path.join(output, 'LibraryManager.cs'), 'utf8'), /SalesData/);
        assert.match(fs.readFileSync(path.join(output, 'LibraryManager.cs'), 'utf8'),
            /PropertyEditorInitAggregationsOnViewInit/);
    } finally {
        fs.rmSync(output, { recursive: true, force: true });
    }
});

test('emits WinUI and Uno libraries through the native product renderers', () => {
    for (const platform of ['WinUI', 'Uno']) {
        const output = fs.mkdtempSync(path.join(os.tmpdir(), `xplat-${platform.toLowerCase()}-library-test-`));
        try {
            execFileSync(process.execPath, [
                CLI, 'library', `--platform=${platform}`,
                '--only=SalesData,PropertyEditorInitAggregationsOnViewInit',
                `--output=${output}`, '--clean',
            ], { cwd: ROOT, stdio: 'pipe' });
            const project = platform === 'Uno' ? 'UnoLibrary.csproj' : 'WinUILibrary.csproj';
            for (const file of ['SalesData.cs', 'PropertyEditorInitAggregationsOnViewInit.cs',
                'LibraryManager.cs', project]) {
                assert.equal(fs.existsSync(path.join(output, file)), true, `${platform}: ${file}`);
            }
            assert.match(fs.readFileSync(path.join(output, 'PropertyEditorInitAggregationsOnViewInit.cs'), 'utf8'),
                /Microsoft\.UI\.Xaml/);
        } finally {
            fs.rmSync(output, { recursive: true, force: true });
        }
    }
});

test('retains declared data types and dependencies of selected Blazor library items', () => {
    const emitted = emitLibrary('Blazor', {
        examplesRoot: path.resolve(ROOT, '..'),
        templatesRoot: path.join(ROOT, 'library-templates'),
        only: ['RetailSalesPerformanceLocalDataSource', 'DataGridLiveDataTickerOnViewInit'],
    });
    assert.deepEqual(emitted.problems, []);
    assert.match(emitted.files['RetailSalesPerformanceLocalDataSource.cs'], /class RetailSalesPerformanceDataLDSItem/);
    assert.match(emitted.files['RetailSalesPerformanceLocalDataSource.cs'], /List<RetailSalesPerformanceDataLDSItem>/);
    assert.match(emitted.files['PortfolioData.cs'], /class PortfolioDataItem/);
});

test('excludes holders whose required item was excluded by the caller', () => {
    const opts = {
        examplesRoot: path.resolve(ROOT, '..'),
        templatesRoot: path.join(ROOT, 'library-templates'),
        only: ['MapBindingShpPointsLoad', 'SalesData'],
        exclude: ['MapMultipleShapesReaders'],
    };
    const emitted = emitLibrary('Blazor', opts);
    assert.deepEqual(emitted.problems, []);
    assert.ok(emitted.files['SalesData.cs']);
    assert.doesNotMatch(emitted.manager, /MapBindingShpPointsLoad|MapMultipleShapesReaders/);
    assert.equal(Object.keys(emitted.files).some(file => /MapBindingShpPointsLoad/.test(file)), false);
    assert.deepEqual(opts.only, ['MapBindingShpPointsLoad', 'SalesData']);
    assert.deepEqual(opts.exclude, ['MapMultipleShapesReaders']);
});

test('includes referenced data classes in a standalone Blazor dashboard sample', () => {
    const examplesRoot = path.resolve(ROOT, '..');
    const emitted = emitProject(fs.readFileSync(path.join(examplesRoot,
        'samples/charts/dashboard-tile/local-data-source-dashboard.json'), 'utf8'),
    'Blazor', { examplesRoot });
    assert.match(emitted.files['RetailSalesPerformanceLocalDataSource.cs'], /List<RetailSalesPerformanceDataLDSItem>/);
    assert.match(emitted.files['RetailSalesPerformanceLocalDataSource.cs'], /class RetailSalesPerformanceDataLDSItem/);
    assert.equal(emitted.files['LibraryManager.cs'], undefined);
});

test('rewrites product package versions for a channel and rejects undeclared product packages', async () => {
    const { applyChannelVersions, channelVersionsFor } = await import('../src/channel-versions.mjs');
    const versions = { 'igniteui-react-core': '19.6.0', 'IgniteUI.Blazor.Trial': '26.1.98' };
    const packageJson = '{\n  "name": "igniteui-sample",\n  "dependencies": {\n' +
        '    "igniteui-react-core": "19.6.0-beta.2",\n    "react": "^19.3.0"\n  }\n}\n';
    assert.equal(applyChannelVersions('package.json', packageJson, versions, 'React production'),
        packageJson.replace('19.6.0-beta.2', '19.6.0'));
    const csproj = '<PackageReference Include="IgniteUI.Blazor.Trial" Version="26.2.16-beta.0" />\n' +
        '<PackageReference Include="Microsoft.AspNetCore.Components.WebAssembly" Version="10.0.1" />';
    assert.equal(applyChannelVersions('BlazorClientApp.csproj', csproj, versions, 'Blazor production'),
        csproj.replace('26.2.16-beta.0', '26.1.98'));
    assert.equal(applyChannelVersions('src/index.tsx', '"igniteui-react-core": "x"', versions, 'React'),
        '"igniteui-react-core": "x"');
    assert.throws(() => applyChannelVersions('package.json', '{ "igniteui-react-maps": "1.0.0" }', versions,
        'React production'), /no version for igniteui-react-maps/);

    // An undeclared platform gets an empty table: fine for files without product packages only.
    const map = { React: { staging: versions, production: versions } };
    assert.deepEqual(channelVersionsFor(map, 'Uno', 'production'), {});
    assert.equal(applyChannelVersions('Sample.xaml', '<Grid />', channelVersionsFor(map, 'Uno', 'staging'), 'Uno'),
        '<Grid />');
    assert.throws(() => applyChannelVersions('Sample.csproj',
        '<PackageReference Include="Infragistics.Uno.Core.Trial" Version="1.0.0" />', {}, 'Uno staging'),
    /no version for Infragistics.Uno.Core.Trial/);
    assert.throws(() => channelVersionsFor(map, 'React', 'beta'), /unknown channel 'beta'/);
    assert.throws(() => channelVersionsFor(null, 'React', 'staging'), /versions.json is required/);
});

test('version-only differences do not impact downstream emission', async () => {
    const { withoutDependencyVersions } = await import('../src/version-guard.mjs');
    const workspace = fs.mkdtempSync(path.join(os.tmpdir(), 'xplat-version-only-impact-test-'));
    const write = (relative, content) => {
        const file = path.join(workspace, relative);
        fs.mkdirSync(path.dirname(file), { recursive: true });
        fs.writeFileSync(file, content);
    };
    try {
        for (const sample of ['bumped', 'scripted', 'csproj']) {
            write(`base-samples/group/${sample}.json`, '{}');
            write(`head-samples/group/${sample}.json`, '{}');
        }
        write('base-output/group/bumped/package.json', '{ "dependencies": { "igniteui-react-core": "19.6.0-beta.2", "vite": "^7.1.9" } }');
        write('head-output/group/bumped/package.json', '{ "dependencies": { "igniteui-react-core": "19.6.0", "vite": "^8.3.1" } }');
        write('base-output/group/scripted/package.json', '{ "scripts": { "start": "vite" }, "dependencies": { "a": "1.0.0" } }');
        write('head-output/group/scripted/package.json', '{ "scripts": { "start": "vite --open" }, "dependencies": { "a": "2.0.0" } }');
        write('base-output/group/csproj/App.csproj', '<PackageReference Include="IgniteUI.Blazor.Trial" Version="26.1.98" />');
        write('head-output/group/csproj/App.csproj', '<PackageReference Include="IgniteUI.Blazor.Trial" Version="26.2.16-beta.0" />');
        const changes = transform => compareOutputTrees({
            baseOutput: path.join(workspace, 'base-output'),
            headOutput: path.join(workspace, 'head-output'),
            baseSamples: path.join(workspace, 'base-samples'),
            headSamples: path.join(workspace, 'head-samples'),
            baseTransform: transform,
            headTransform: transform,
        }).map(change => change.sample);
        assert.deepEqual(changes(withoutDependencyVersions), ['group/scripted.json']);
        assert.deepEqual(changes(null), ['group/bumped.json', 'group/csproj.json', 'group/scripted.json']);
    } finally {
        fs.rmSync(workspace, { recursive: true, force: true });
    }
});

test('detects dependency downgrades, including pre-release and range specs', async () => {
    const { compareVersions, findDowngrades, parseVersion } = await import('../src/version-guard.mjs');
    const lower = (a, b) => compareVersions(parseVersion(a), parseVersion(b)) < 0;
    assert.equal(lower('19.6.0-beta.2', '19.6.0'), true);
    assert.equal(lower('26.2.14-rc.0', '26.2.16-beta.0'), true);
    assert.equal(lower('7.1.1-beta.19', '7.1.0'), false);
    assert.equal(lower('^18.0.24', '^19.3.0'), true);
    assert.equal(lower('~7.5.0', '7.5.0'), false);
    assert.equal(lower('10.0.26100.7705', '10.0.26100.7706'), true);
    assert.equal(lower('1.0.0-alpha.10', '1.0.0-alpha.9'), false);

    const before = JSON.stringify({ dependencies: { 'igniteui-react-core': '19.6.0', react: '^19.3.0', gone: '1.0.0', odd: 'latest' },
        devDependencies: { '@types/react': '^19.3.0' } });
    const after = JSON.stringify({ dependencies: { 'igniteui-react-core': '19.6.0-beta.2', react: '^19.3.0', added: '1.0.0', odd: '2.0.0' },
        devDependencies: { '@types/react': '^18.0.24' } });
    assert.deepEqual(findDowngrades('sample/package.json', before, after), {
        downgrades: [
            { name: 'igniteui-react-core', from: '19.6.0', to: '19.6.0-beta.2' },
            { name: '@types/react', from: '^19.3.0', to: '^18.0.24' },
        ],
        uncomparable: [{ name: 'odd', from: 'latest', to: '2.0.0' }],
    });
    assert.deepEqual(findDowngrades('a/BlazorClientApp.csproj',
        '<PackageReference Include="IgniteUI.Blazor.Trial" Version="26.2.14-rc.0" />',
        '<PackageReference Include="IgniteUI.Blazor.Trial" Version="26.1.98" />').downgrades,
    [{ name: 'IgniteUI.Blazor.Trial', from: '26.2.14-rc.0', to: '26.1.98' }]);
});

test('treats moving a Blazor script from the module API back to the global API as a downgrade', async () => {
    const { findDowngrades } = await import('../src/version-guard.mjs');
    const moduleScript = [
        "import { registerScript } from './_content/IgniteUI.Blazor/api.js';",
        '',
        'registerScript("A", (ctx) => {',
        '});',
    ].join('\n');
    const globalScript = ['', 'igRegisterScript("A", (ctx) => {', '}, false);'].join('\n');
    assert.deepEqual(findDowngrades('a/wwwroot/events.js', moduleScript, globalScript).downgrades,
        [{ name: 'Blazor script API', from: 'module (api.js registerScript)', to: 'global (igRegisterScript)' }]);
    assert.deepEqual(findDowngrades('a/wwwroot/events.js', globalScript, moduleScript).downgrades, []);
    assert.deepEqual(findDowngrades('a/wwwroot/events.js', globalScript, globalScript.replace('A', 'B')).downgrades, []);
});

test('a full export regenerates every emitted sample despite an empty impact manifest', () => {
    const workspace = fs.mkdtempSync(path.join(os.tmpdir(), 'xplat-full-export-test-'));
    const manifest = path.join(workspace, 'impact.json');
    fs.writeFileSync(manifest, JSON.stringify({
        version: 1, platforms: { WebComponents: { emissionChanges: [], testingChanges: [] } },
    }));
    try {
        execFileSync(process.execPath, [CLI, 'export', '--platform=WebComponents',
            `--impact-manifest=${manifest}`, `--output=${workspace}/impact`, '--clean'], { cwd: ROOT, stdio: 'pipe' });
        assert.equal(fs.existsSync(path.join(workspace, 'impact')), false);
        execFileSync(process.execPath, [CLI, 'export', '--platform=WebComponents', '--full',
            `--impact-manifest=${manifest}`, `--output=${workspace}/full`, '--clean', '--quiet'], { cwd: ROOT, stdio: 'pipe' });
        assert.equal(fs.existsSync(path.join(workspace, 'full/gauges/linear-gauge/needle/src/index.ts')), true);
        assert.equal(fs.existsSync(path.join(workspace, 'full/charts/category-chart/overview/src/index.ts')), true);
    } finally {
        fs.rmSync(workspace, { recursive: true, force: true });
    }
});

test('exports a sample with the product versions of the requested channel', () => {
    const output = fs.mkdtempSync(path.join(os.tmpdir(), 'xplat-channel-export-test-'));
    const map = JSON.parse(fs.readFileSync(path.join(ROOT, '..', 'editor-templates', 'versions.json'), 'utf8'));
    try {
        for (const channel of ['staging', 'production']) {
            execFileSync(process.execPath, [CLI, 'export', '--platform=Blazor',
                '--source=../samples/gauges/linear-gauge/needle.json', `--output=${output}/${channel}`,
                '--clean', `--channel=${channel}`], { cwd: ROOT, stdio: 'pipe' });
            const csproj = fs.readFileSync(
                path.join(output, channel, 'gauges/linear-gauge/needle/BlazorClientApp.csproj'), 'utf8');
            assert.match(csproj, new RegExp(`Include="IgniteUI.Blazor.Trial" Version="${
                map.Blazor[channel]['IgniteUI.Blazor.Trial'].replace(/\./g, '\.')}"`));
            // An emission-empty template file (no event scripts) is not written.
            assert.equal(fs.existsSync(path.join(output, channel, 'gauges/linear-gauge/needle/wwwroot/events.js')), false);
        }
    } finally {
        fs.rmSync(output, { recursive: true, force: true });
    }
});

test('rewrites Blazor scripts from the global API to the module API', async () => {
    const { toModuleScriptApi, withModuleScriptApi } = await import('../src/blazor-script-api.mjs');
    const global = [
        '',
        'igRegisterScript("Cell", (ctx) => {',
        '    var html = window.igTemplating.html;',
        '    return html`<b>${ctx.cell.value}</b>`;',
        '}, false);',
        'igRegisterScript("Shown", (e) => {',
        '    el.addEventListener("x", () => {',
        '    }, false);',
        '}, true);',
        '',
    ].join('\n');
    assert.equal(toModuleScriptApi(global), [
        "import { registerScript, html } from './_content/IgniteUI.Blazor/api.js';",
        '',
        'registerScript("Cell", (ctx) => {',
        '    return html`<b>${ctx.cell.value}</b>`;',
        '});',
        'registerScript("Shown", (e) => {',
        '    el.addEventListener("x", () => {',
        '    }, false);',
        '}, true);',
        '',
    ].join('\n'));
    const plain = 'igRegisterScript("A", (s, e) => {\n}, false);\n';
    assert.match(toModuleScriptApi(plain), /^import \{ registerScript \} from/);

    const files = {
        'wwwroot/events.js': plain,
        'wwwroot/index.html': '<body>\n    <script src="events.js"></script>\n</body>',
        'App.razor': '<p />',
    };
    const adapted = withModuleScriptApi(files);
    assert.match(adapted['wwwroot/index.html'], /<script type="module" src="events\.js"><\/script>/);
    assert.equal(adapted['App.razor'], '<p />');
    assert.equal(withModuleScriptApi({ 'App.razor': '<p />' })['App.razor'], '<p />');
    assert.throws(() => withModuleScriptApi({ 'wwwroot/events.js': plain, 'wwwroot/index.html': '<body />' }),
        /must load events\.js/);
});

test('Blazor staging exports scripts on the module API; production keeps the global API', () => {
    const output = fs.mkdtempSync(path.join(os.tmpdir(), 'xplat-blazor-scripts-test-'));
    try {
        for (const channel of ['staging', 'production']) {
            execFileSync(process.execPath, [CLI, 'export', '--platform=Blazor',
                '--source=../samples/maps/geo-map/shape-styling.json', `--output=${output}/${channel}`,
                '--clean', `--channel=${channel}`], { cwd: ROOT, stdio: 'pipe' });
        }
        const read = (channel, file) => fs.readFileSync(
            path.join(output, channel, 'maps/geo-map/shape-styling/wwwroot', file), 'utf8');
        assert.match(read('staging', 'events.js'), /^import \{ registerScript \} from '\.\/_content\/IgniteUI\.Blazor\/api\.js';/);
        assert.doesNotMatch(read('staging', 'events.js'), /igRegisterScript/);
        assert.match(read('staging', 'index.html'), /<script type="module" src="events\.js">/);
        assert.match(read('production', 'events.js'), /igRegisterScript\(/);
        assert.match(read('production', 'index.html'), /<script src="events\.js">/);
    } finally {
        fs.rmSync(output, { recursive: true, force: true });
    }
});

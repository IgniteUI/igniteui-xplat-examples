# Generator workarounds to undo

Each entry stands in for a fix in the product's code generator. Remove the workaround once the product
fix ships in the generator package the tooling pins (`igniteui-webcomponents-core`).

| Workaround | Where | Product fix it waits for | How to undo |
|---|---|---|---|
| React nested-element `findByName` goes through its root component | `withReactNamedChildLookups` in `tooling/src/codegen-api.ts` (#1095) | The TypeScript handler emitter (`TSCodeGeneratingComponentRendererHandlerEmitter`) resolves `CodeGenHelper.findByName("x")` for an element nested under a root as `this.<root>.findByName("x")` on React; React's data chart, doughnut chart and property editor panel each have a working `findByName` | Pass `reactNamedChildLookups: false`, then delete `withReactNamedChildLookups` and `nestedElementRoots` |

//begin eventHandler
igRegisterScript("DataGridTemplateGridLayout", (s, args) => {
    // Each template cell shows a grid layout, the app's own content.
    const content = args.content;
    if (content.childElementCount !== 1 || content.children[0].tagName.toLowerCase() !== "igc-grid-layout") {
        content.replaceChildren(document.createElement("igc-grid-layout"));
    }
}, false);
//end eventHandler

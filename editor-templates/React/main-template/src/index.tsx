import React from 'react';
import ReactDOM from 'react-dom/client';
import './index.css';

//insert vmImports
//end vmImports
//insert modulesImports
//end modulesImports
//insert bindingImports
//end bindingImports
//insert descriptionImports
//end descriptionImports
//insert vmLibraryImports
//end vmLibraryImports
//insert handlersImports
//end handlersImports
//insert templateImports
//end templateImports

//ifdef webgrids
import 'igniteui-react-grids/grids/themes/light/bootstrap.css';
//endifdef webgrids
//ifdef editor
import 'igniteui-webcomponents/themes/light/bootstrap.css';
//endifdef editor

//ifdef modulesRegister
const mods: any[] = [
    //insert modulesRegister
    //end modulesRegister
];
mods.forEach((m) => m.register());
//endifdef modulesRegister

//insert supportingTypes
//end supportingTypes

export default class Sample extends React.Component<any, any> {
    //insert bindingFields
    //end bindingFields

    constructor(props: any) {
        super(props);
        
        //insert onInit
        //end onInit
        //insert bindingInit
        //end bindingInit
//ifdef contentCode
        //insert contentCode
        //end contentCode
//endifdef contentCode
        //insert bindingCode
        //end bindingCode
    }
//ifdef onViewInit
    public componentDidMount() {
        //insert onViewInit
        //end onViewInit
    }
//endifdef onViewInit
//ifdef onViewDestroy
    // What onViewInit started stops on unmount. React can mount the same component again (StrictMode
    // does in development), and componentDidMount then starts it again.
    public componentWillUnmount() {
        //insert onViewDestroy
        //end onViewDestroy
    }
//endifdef onViewDestroy

    public render(): JSX.Element {
        return (
//ifdef webgrids
        <div className="container sample ig-typography">
//endifdef webgrids
//ifdef not webgrids
        <div className="container sample">
//endifdef not webgrids
//ifdef editor
            <div className="options vertical">
                //insert editor
                //end editor
            </div>
//endifdef editor

//ifdef legendTitle
            <div className="legend-title">
                $$legendTitle
            </div>
//endifdef legendTitle

//ifdef legend
            <div className="legend">
                //insert legend
                //end legend
            </div>
//endifdef legend
//ifdef aboveContent
            <div className="aboveContent">
                //insert aboveContent
                //end aboveContent
            </div>
//endifdef aboveContent
//ifdef aboveContentLeft, aboveContentRight
            <div className="aboveContentSplit">
//endifdef aboveContentLeft, aboveContentRight
//ifdef aboveContentLeft
                <div className="aboveContentLeftContainer">
                    <div>
                        //insert aboveContentLeft
                        //end aboveContentLeft
                    </div>
                </div>
//endifdef aboveContentLeft
//ifdef aboveContentRight
                <div className="aboveContentRightContainer">
                    <div>
                        //insert aboveContentRight
                        //end aboveContentRight
                    </div>
                </div>
//endifdef aboveContentRight
//ifdef aboveContentLeft, aboveContentRight
            </div>
//endifdef aboveContentLeft, aboveContentRight

//ifdef leftContent, rightContent
            <div className="contentSplit">
//endifdef leftContent, rightContent
//ifdef leftContent
                <div className="leftContentContainer">
                    //insert leftContent
                    //end leftContent
                </div>
//endifdef leftContent
            <div className="container fill">
                //insert content
                //end content
            </div>
//ifdef contentBottom
            <div className="container fill">
                //insert contentBottom
                //end contentBottom
            </div>
//endifdef contentBottom
//ifdef rightContent
                <div className="rightContentContainer">
                    //insert rightContent
                    //end rightContent
                </div>
//endifdef rightContent
//ifdef leftContent, rightContent
            </div>
//endifdef leftContent, rightContent
//ifdef belowContent
//ifdef not belowContentOverlay
            <div className="belowContent">
//endifdef not belowContentOverlay
//ifdef belowContentOverlay
            <div className="belowContent" style={{ position: "relative" }}>
//endifdef belowContentOverlay
                //insert belowContent
                //end belowContent
//ifdef belowContentOverlay
                <div style={{ position: "absolute", top: "0px", left: "0px", width: "100%", height: "100%" }}>
                    //insert belowContentOverlay
                    //end belowContentOverlay
                </div>
//endifdef belowContentOverlay
            </div>
//endifdef belowContent
        </div>
        );
    }

    //insert vmProperties
    //end vmProperties

    //insert descriptionRegister
    //end descriptionRegister

    //insert eventHandlers
    //end eventHandlers
    //insert templateContents
    //end templateContents
    //insert templateSupportingMethods
    //end templateSupportingMethods
}


// rendering above component in the React DOM
const root = ReactDOM.createRoot(document.getElementById('root'));
root.render(<Sample/>);
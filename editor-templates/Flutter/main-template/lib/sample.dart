import 'package:flutter/material.dart';
//insert handlersImports
//end handlersImports
//insert bindingImports
//end bindingImports
//insert templateImports
//end templateImports
//insert supportingImports
//end supportingImports
//insert vmImports
//end vmImports
//insert vmLibraryImports
//end vmLibraryImports
//insert modulesImports
//end modulesImports

// The sample: what it shows, built in build(), and what it does, in its State.
class Sample extends StatefulWidget {
  const Sample({super.key});

  @override
  State<Sample> createState() => SampleState();
}

class SampleState extends State<Sample> {
  //insert bindingFields
  //end bindingFields
  //insert vmProperties
  //end vmProperties
  //insert descriptionRegister
  //end descriptionRegister

  @override
  void initState() {
    super.initState();
//ifdef modulesRegister
    // The modules the sample uses, registered before anything of theirs is made.
    //insert modulesRegister
    //end modulesRegister
//endifdef modulesRegister
//ifdef bindingInit
    //insert bindingInit
    //end bindingInit
//endifdef bindingInit
//ifdef onInit
    //insert onInit
    //end onInit
//endifdef onInit
    // What needs the widgets built and their States mounted runs after the first frame.
    WidgetsBinding.instance.addPostFrameCallback((_) {
//ifdef bindingCode
      //insert bindingCode
      //end bindingCode
//endifdef bindingCode
//ifdef onViewInit
      //insert onViewInit
      //end onViewInit
//endifdef onViewInit
    });
  }
//ifdef onViewDestroy

  @override
  void dispose() {
    //insert onViewDestroy
    //end onViewDestroy
    super.dispose();
  }
//endifdef onViewDestroy

  @override
  Widget build(BuildContext context) {
    // Where each part of the sample goes, as the other platforms' templates place them: the
    // editor, legend and anything above the content across the top, the content filling what is
    // left, with what sits beside it or under it.
    return Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      children: [
//ifdef editor
        //insert editor
        //end editor
//endifdef editor
//ifdef legend
        //insert legend
        //end legend
//endifdef legend
//ifdef aboveContent
        //insert aboveContent
        //end aboveContent
//endifdef aboveContent
//ifdef aboveContentLeft, aboveContentRight
        Row(
          children: [
//ifdef aboveContentLeft
            Expanded(
              child: Align(
                alignment: Alignment.centerLeft,
                child:
                  //insert aboveContentLeft
                  //end aboveContentLeft
              ),
            ),
//endifdef aboveContentLeft
//ifdef aboveContentRight
            Expanded(
              child: Align(
                alignment: Alignment.centerRight,
                child:
                  //insert aboveContentRight
                  //end aboveContentRight
              ),
            ),
//endifdef aboveContentRight
          ],
        ),
//endifdef aboveContentLeft, aboveContentRight
        Expanded(
          child: Row(
            crossAxisAlignment: CrossAxisAlignment.stretch,
            children: [
//ifdef leftContent
              //insert leftContent
              //end leftContent
//endifdef leftContent
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.stretch,
                  children: [
                    Expanded(
                      child:
                        //insert content
                        //end content
                    ),
//ifdef contentBottom
                    Expanded(
                      child:
                        //insert contentBottom
                        //end contentBottom
                    ),
//endifdef contentBottom
                  ],
                ),
              ),
//ifdef rightContent
              //insert rightContent
              //end rightContent
//endifdef rightContent
            ],
          ),
        ),
//ifdef belowContent
        //insert belowContent
        //end belowContent
//endifdef belowContent
      ],
    );
  }
//ifdef eventHandlers

  //insert eventHandlers
  //end eventHandlers
//endifdef eventHandlers
//ifdef templateContents

  //insert templateContents
  //end templateContents
//endifdef templateContents
//ifdef templateSupportingMethods

  //insert templateSupportingMethods
  //end templateSupportingMethods
//endifdef templateSupportingMethods
}

//insert supportingTypes
//end supportingTypes
//insert vmData
//end vmData

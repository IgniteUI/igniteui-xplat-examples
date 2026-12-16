import 'package:flutter/material.dart';

import 'sample.dart';

// Runs the sample on its own. A samples browser shows the same Sample widget among the others.
void main() {
  runApp(const SampleApp());
}

class SampleApp extends StatelessWidget {
  const SampleApp({super.key});

  @override
  Widget build(BuildContext context) {
    return const MaterialApp(
      title: 'Sample',
      home: Scaffold(
        body: SafeArea(
          child: Sample(),
        ),
      ),
    );
  }
}

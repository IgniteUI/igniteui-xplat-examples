//begin imports
import 'dart:convert' show base64Encode;
import 'dart:typed_data' show Uint8List, ByteData, Endian;
import 'package:igniteui_flutter_grid/src/igf-data-binding-event-args.dart';
//end imports

class DataGridOfflineImages {
  //begin eventHandler
  void dataGridOfflineImages(Object? sender, IgfDataBindingEventArgsState args) {
    final url = args.resolvedValue;
    if (url is! String || !(url.startsWith('http://') || url.startsWith('https://'))) {
      return;
    }
    args.resolvedValue = _offlineImages.putIfAbsent(url, () => _createOfflineImage(url));
  }

  static final Map<String, String> _offlineImages = <String, String>{};

  String _createOfflineImage(String url) {
    // Each address gets its own tint and number, so the picture still tells the rows apart.
    // An uncompressed 24-bit BMP uses the same bytes on every platform.
    var hash = 0;
    for (var i = 0; i < url.length; i++) {
      hash = (hash * 31 + url.codeUnitAt(i)) % 1000003;
    }
    const size = 48;
    final image = Uint8List(54 + size * size * 3);
    final header = ByteData.sublistView(image);
    image[0] = 66; image[1] = 77;
    header.setUint32(2, image.length, Endian.little);
    header.setUint32(10, 54, Endian.little); header.setUint32(14, 40, Endian.little);
    header.setInt32(18, size, Endian.little); header.setInt32(22, size, Endian.little);
    image[26] = 1; image[28] = 24;
    header.setUint32(34, image.length - 54, Endian.little);
    for (var row = 0; row < size; row++) {
      for (var col = 0; col < size; col++) {
        final offset = 54 + (row * size + col) * 3;
        final border = row < 2 || col < 2 || row >= size - 2 || col >= size - 2;
        image[offset] = border ? 48 : 96 + ((hash >> 6) & 7) * 16;
        image[offset + 1] = border ? 48 : 96 + ((hash >> 3) & 7) * 16;
        image[offset + 2] = border ? 48 : 96 + (hash & 7) * 16;
      }
    }
    final label = (hash % 1000).toString().padLeft(3, '0');
    const font = '111101101101111010110010010111111001111100111111001111001111101101111001001111100111001111111100111101111111001001001001111101111101111111101111001111';
    for (var index = 0; index < label.length; index++) {
      final glyph = label.codeUnitAt(index) - 48;
      for (var row = 0; row < 5; row++) {
        for (var col = 0; col < 3; col++) {
          if (font[glyph * 15 + row * 3 + col] != '1') continue;
          for (var dy = 0; dy < 3; dy++) {
            for (var dx = 0; dx < 3; dx++) {
              final px = 7 + index * 12 + col * 3 + dx, py = 16 + row * 3 + dy;
              final offset = 54 + ((size - 1 - py) * size + px) * 3;
              image[offset] = 32; image[offset + 1] = 32; image[offset + 2] = 32;
            }
          }
        }
      }
    }
    return 'data:image/bmp;base64,${base64Encode(image)}';
  }
  //end eventHandler
}

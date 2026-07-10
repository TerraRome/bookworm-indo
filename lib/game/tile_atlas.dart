import 'dart:async';
import 'dart:math' as math;
import 'dart:ui' as ui;

import 'package:flutter/foundation.dart';
import 'package:flutter/widgets.dart';

import 'package:wordbound/features/word_engine/domain/models/letter_rarity.dart';

class TileAtlas {
  static ui.Image? _image;

  static bool get isLoaded => _image != null;

  static Future<void> load() async {
    try {
      final completer = Completer<ui.Image>();
      final stream = AssetImage(
        'assets/tiles/stone_tiles_1.png',
      ).resolve(ImageConfiguration.empty);
      stream.addListener(
        ImageStreamListener(
          (info, _) {
            if (!completer.isCompleted) completer.complete(info.image);
          },
          onError: (obj, _) {
            if (!completer.isCompleted) completer.completeError(obj);
          },
        ),
      );
      _image = await completer.future;
      debugPrint('TileAtlas: loaded ${_image!.width}x${_image!.height}');
    } catch (e) {
      debugPrint('TileAtlas: load failed - $e');
      _image = null;
    }
  }

  static void drawTile(
    ui.Canvas canvas,
    double x,
    double y,
    double size,
    LetterRarity rarity,
  ) {
    final img = _image;
    if (img == null) return;

    final iw = img.width.toDouble();
    final ih = img.height.toDouble();
    final crop = math.min(iw, ih);
    final src = ui.Rect.fromLTWH((iw - crop) / 2, (ih - crop) / 2, crop, crop);
    final dst = ui.Rect.fromLTWH(x, y, size, size);
    canvas.drawImageRect(img, src, dst, ui.Paint());
  }
}

import 'dart:ui' as ui;

import 'package:flame/collisions.dart';
import 'package:flame/components.dart';
import 'package:flame/events.dart';
import 'package:flutter/material.dart';

import 'package:wordbound/core/constants/game_constants.dart';
import 'package:wordbound/features/word_engine/domain/models/letter.dart';
import 'package:wordbound/game/tile_atlas.dart';

class TileComponent extends PositionComponent with TapCallbacks {
  final int gridIndex;
  final Letter letter;
  final VoidCallback? onTap;

  bool isHidden = false;

  TileComponent({
    required this.gridIndex,
    required this.letter,
    this.onTap,
  }) : super(size: Vector2(GridConfig.tileSize, GridConfig.tileSize));

  @override
  Future<void> onLoad() async {
    add(RectangleHitbox(size: size));
  }

  @override
  void onTapUp(TapUpEvent event) {
    if (!isHidden) {
      onTap?.call();
    }
  }

  @override
  void render(Canvas canvas) {
    final size_ = size.toSize();
    final rect = Offset.zero & size_;
    final rrect = RRect.fromRectAndRadius(
      rect,
      Radius.circular(GridConfig.cornerRadius),
    );

    canvas.save();
    canvas.clipRRect(rrect);

    if (TileAtlas.isLoaded) {
      TileAtlas.drawTile(canvas, 0, 0, size.x, letter.rarity);
    } else {
      canvas.drawRRect(
        rrect,
        Paint()..color = RarityColors.fromName(letter.rarity.name),
      );
    }

    canvas.restore();

    if (isHidden) {
      canvas.drawRRect(
        rrect,
        Paint()
          ..color = const Color(0x88000000)
          ..style = PaintingStyle.fill,
      );
    }

    final painter = TextPainter(textDirection: ui.TextDirection.ltr);
    painter.text = TextSpan(
      text: letter.character,
      style: TextStyle(
        fontSize: GridConfig.letterFontSize(GridConfig.tileSize),
        fontWeight: FontWeight.bold,
        color: isHidden ? Colors.white38 : Colors.white,
      ),
    );
    painter.layout();
    painter.paint(
      canvas,
      Offset(
        (size.x - painter.width) / 2,
        (size.y - painter.height) / 2,
      ),
    );
  }
}

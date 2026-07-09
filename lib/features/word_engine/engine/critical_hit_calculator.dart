import 'dart:math';

import 'package:wordbound/features/word_engine/domain/models/formed_word.dart';

class CriticalHitCalculator {
  final Random _random;

  CriticalHitCalculator({Random? random}) : _random = random ?? Random();

  bool calculate({required FormedWord word}) {
    var chance = 5.0;

    for (final tile in word.tiles) {
      chance += tile.letter.rarity.critModifier;
    }

    final length = word.word.length;
    if (length > 4) chance += (length - 4) * 1.0;

    return _random.nextDouble() * 100 < chance;
  }
}

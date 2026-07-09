import 'package:wordbound/features/word_engine/domain/models/damage_breakdown.dart';
import 'package:wordbound/features/word_engine/domain/models/formed_word.dart';

class DamageCalculator {
  const DamageCalculator();

  DamageBreakdown calculate({
    required FormedWord word,
    required double comboMultiplier,
    required bool isCrit,
  }) {
    final base = word.tiles.fold<int>(
      0,
      (sum, tile) => sum + tile.letter.rarity.damage,
    );

    final length = word.word.length;
    final lengthBonus =
        length > 3 ? (base * 0.20 * (length - 3)).round() : 0;

    var tileMultiplier = 1.0;
    for (final tile in word.tiles) {
      if (tile.bonus != null) {
        tileMultiplier *= tile.bonus!.multiplier;
      }
    }

    final tileApplied = ((base + lengthBonus) * tileMultiplier).round();
    final comboApplied = (tileApplied * comboMultiplier).round();
    final total = isCrit ? comboApplied * 2 : comboApplied;

    return DamageBreakdown(
      base: base,
      lengthBonus: lengthBonus,
      tileApplied: tileApplied,
      comboApplied: comboApplied,
      isCrit: isCrit,
      total: total,
    );
  }
}

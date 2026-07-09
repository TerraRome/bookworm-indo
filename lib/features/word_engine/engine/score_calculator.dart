import 'package:wordbound/features/word_engine/domain/models/damage_breakdown.dart';

class ScoreCalculator {
  const ScoreCalculator();

  int calculate(DamageBreakdown damage) {
    return damage.total;
  }
}

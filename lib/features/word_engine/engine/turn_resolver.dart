import 'package:wordbound/features/word_engine/domain/models/formed_word.dart';
import 'package:wordbound/features/word_engine/domain/models/word_result.dart';
import 'package:wordbound/features/word_engine/domain/models/word_validation_result.dart';
import 'package:wordbound/features/word_engine/engine/combo_tracker.dart';
import 'package:wordbound/features/word_engine/engine/critical_hit_calculator.dart';
import 'package:wordbound/features/word_engine/engine/damage_calculator.dart';
import 'package:wordbound/features/word_engine/engine/score_calculator.dart';
import 'package:wordbound/features/word_engine/engine/word_history.dart';
import 'package:wordbound/features/word_engine/engine/word_validator.dart';

class TurnResolver {
  final WordValidator _validator;
  final DamageCalculator _damageCalculator;
  final CriticalHitCalculator _critCalculator;
  final ScoreCalculator _scoreCalculator;
  final ComboTracker _comboTracker;
  final WordHistory _history;

  TurnResolver({
    required WordValidator validator,
    required DamageCalculator damageCalculator,
    required CriticalHitCalculator critCalculator,
    required ScoreCalculator scoreCalculator,
    required ComboTracker comboTracker,
    required WordHistory history,
  })  : _validator = validator,
        _damageCalculator = damageCalculator,
        _critCalculator = critCalculator,
        _scoreCalculator = scoreCalculator,
        _comboTracker = comboTracker,
        _history = history;

  WordResult resolve(FormedWord word) {
    final validation = _validator.validate(word);

    if (validation is! Valid) {
      _comboTracker.reset();
      return WordResult(
        validation: validation,
        newCombo: _comboTracker.streak,
      );
    }

    _history.add(word.word);
    _comboTracker.addStreak();
    final isCrit = _critCalculator.calculate(word: word);
    final damage = _damageCalculator.calculate(
      word: word,
      comboMultiplier: _comboTracker.multiplier,
      isCrit: isCrit,
    );
    final score = _scoreCalculator.calculate(damage);

    return WordResult(
      validation: validation,
      damage: damage,
      score: score,
      newCombo: _comboTracker.streak,
    );
  }

  void reset() {
    _comboTracker.reset();
    _history.reset();
  }
}

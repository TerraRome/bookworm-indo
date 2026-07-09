import 'package:freezed_annotation/freezed_annotation.dart';
import 'damage_breakdown.dart';
import 'word_validation_result.dart';

part 'word_result.freezed.dart';

@freezed
class WordResult with _$WordResult {
  const factory WordResult({
    required WordValidationResult validation,
    @Default(null) DamageBreakdown? damage,
    @Default(0) int score,
    @Default(0) int newCombo,
  }) = _WordResult;
}

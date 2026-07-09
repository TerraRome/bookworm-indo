import 'package:freezed_annotation/freezed_annotation.dart';

part 'damage_breakdown.freezed.dart';

@freezed
class DamageBreakdown with _$DamageBreakdown {
  const factory DamageBreakdown({
    required int base,
    required int lengthBonus,
    required int tileApplied,
    required int comboApplied,
    required bool isCrit,
    required int total,
  }) = _DamageBreakdown;
}

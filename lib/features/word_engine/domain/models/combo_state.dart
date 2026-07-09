import 'package:freezed_annotation/freezed_annotation.dart';

part 'combo_state.freezed.dart';

@freezed
class ComboState with _$ComboState {
  const factory ComboState({
    @Default(0) int streak,
    @Default(0) int maxStreak,
  }) = _ComboState;

  const ComboState._();

  double get multiplier => (1.0 + streak * 0.15).clamp(1.0, 3.0);
}

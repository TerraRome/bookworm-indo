import 'package:wordbound/features/word_engine/domain/models/combo_state.dart';

class ComboTracker {
  int _streak = 0;
  int _maxStreak = 0;

  int get streak => _streak;
  int get maxStreak => _maxStreak;

  double get multiplier => (1.0 + _streak * 0.15).clamp(1.0, 3.0);

  void addStreak() {
    _streak++;
    if (_streak > _maxStreak) _maxStreak = _streak;
  }

  void reset() {
    _streak = 0;
  }

  ComboState toState() => ComboState(streak: _streak, maxStreak: _maxStreak);
}

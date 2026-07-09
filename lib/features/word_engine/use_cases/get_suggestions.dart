import 'package:wordbound/features/word_engine/domain/interfaces/word_engine.dart';

class GetSuggestions {
  final WordEngine _engine;

  GetSuggestions(this._engine);

  List<String> call(String prefix, {int limit = 5}) =>
      _engine.getSuggestions(prefix, limit: limit);
}

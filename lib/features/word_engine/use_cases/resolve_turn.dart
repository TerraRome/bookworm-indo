import 'package:wordbound/features/word_engine/domain/interfaces/word_engine.dart';
import 'package:wordbound/features/word_engine/domain/models/formed_word.dart';
import 'package:wordbound/features/word_engine/domain/models/word_result.dart';

class ResolveTurn {
  final WordEngine _engine;

  ResolveTurn(this._engine);

  WordResult call(FormedWord word) => _engine.resolveTurn(word);
}

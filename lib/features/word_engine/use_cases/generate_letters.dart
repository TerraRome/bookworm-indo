import 'package:wordbound/features/word_engine/domain/interfaces/word_engine.dart';
import 'package:wordbound/features/word_engine/domain/models/letter.dart';

class GenerateLetters {
  final WordEngine _engine;

  GenerateLetters(this._engine);

  List<Letter> call(int count) => _engine.generateLetters(count);
}

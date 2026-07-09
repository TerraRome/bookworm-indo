import 'package:wordbound/features/word_engine/domain/interfaces/word_engine.dart';
import 'package:wordbound/features/word_engine/domain/models/formed_word.dart';
import 'package:wordbound/features/word_engine/domain/models/word_validation_result.dart';

class ValidateWord {
  final WordEngine _engine;

  ValidateWord(this._engine);

  WordValidationResult call(FormedWord word) => _engine.validateWord(word);
}

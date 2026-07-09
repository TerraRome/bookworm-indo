import 'package:wordbound/features/word_engine/domain/models/formed_word.dart';
import 'package:wordbound/features/word_engine/domain/models/letter.dart';
import 'package:wordbound/features/word_engine/domain/models/word_result.dart';
import 'package:wordbound/features/word_engine/domain/models/word_validation_result.dart';

abstract class WordEngine {
  Future<void> initialize();

  bool isWord(String word);

  bool isPrefix(String prefix);

  WordValidationResult validateWord(FormedWord word);

  WordResult resolveTurn(FormedWord word);

  List<Letter> generateLetters(int count);

  List<String> getSuggestions(String prefix, {int limit = 5});

  void resetBattle();
}

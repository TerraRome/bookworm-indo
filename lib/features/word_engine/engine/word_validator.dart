import 'package:wordbound/features/word_engine/domain/models/formed_word.dart';
import 'package:wordbound/features/word_engine/domain/models/word_validation_result.dart';
import 'package:wordbound/features/word_engine/engine/trie.dart';
import 'package:wordbound/features/word_engine/engine/word_history.dart';

class WordValidator {
  final Trie _trie;
  final WordHistory _history;
  final int _minLength;

  WordValidator({
    required Trie trie,
    required WordHistory history,
    int minLength = 2,
  })  : _trie = trie,
        _history = history,
        _minLength = minLength;

  WordValidationResult validate(FormedWord word) {
    final text = word.word;

    if (text.length < _minLength) {
      return const WordValidationResult.tooShort();
    }

    if (!_trie.search(text)) {
      return const WordValidationResult.notInDictionary();
    }

    if (_history.contains(text)) {
      return const WordValidationResult.duplicate();
    }

    return const WordValidationResult.valid();
  }
}

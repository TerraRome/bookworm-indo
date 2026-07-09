import 'package:wordbound/features/word_engine/domain/interfaces/dictionary_repository.dart';
import 'package:wordbound/features/word_engine/domain/interfaces/word_engine.dart';
import 'package:wordbound/features/word_engine/domain/models/formed_word.dart';
import 'package:wordbound/features/word_engine/domain/models/letter.dart';
import 'package:wordbound/features/word_engine/domain/models/word_result.dart';
import 'package:wordbound/features/word_engine/domain/models/word_validation_result.dart';
import 'package:wordbound/features/word_engine/engine/combo_tracker.dart';
import 'package:wordbound/features/word_engine/engine/critical_hit_calculator.dart';
import 'package:wordbound/features/word_engine/engine/damage_calculator.dart';
import 'package:wordbound/features/word_engine/engine/letter_generator.dart';
import 'package:wordbound/features/word_engine/engine/score_calculator.dart';
import 'package:wordbound/features/word_engine/engine/trie.dart';
import 'package:wordbound/features/word_engine/engine/turn_resolver.dart';
import 'package:wordbound/features/word_engine/engine/word_history.dart';
import 'package:wordbound/features/word_engine/engine/word_validator.dart';

class WordEngineImpl implements WordEngine {
  final Trie _trie;
  final DictionaryRepository _dictionaryRepository;
  final LetterGenerator _letterGenerator;
  late final TurnResolver _turnResolver;
  late final WordHistory _history;
  late final ComboTracker _comboTracker;
  bool _initialized = false;

  WordEngineImpl({
    required Trie trie,
    required DictionaryRepository dictionaryRepository,
    required LetterGenerator letterGenerator,
  })  : _trie = trie,
        _dictionaryRepository = dictionaryRepository,
        _letterGenerator = letterGenerator {
    _history = WordHistory();
    _comboTracker = ComboTracker();
    _turnResolver = TurnResolver(
      validator: WordValidator(trie: trie, history: _history),
      damageCalculator: const DamageCalculator(),
      critCalculator: CriticalHitCalculator(),
      scoreCalculator: const ScoreCalculator(),
      comboTracker: _comboTracker,
      history: _history,
    );
  }
  @override
  Future<void> initialize() async {
    if (_initialized) return;
    await _dictionaryRepository.initialize();
    _initialized = true;
  }

  @override
  bool isWord(String word) => _dictionaryRepository.isWord(word);

  @override
  bool isPrefix(String prefix) => _dictionaryRepository.isPrefix(prefix);

  @override
  WordValidationResult validateWord(FormedWord word) {
    return _turnResolver.resolve(word).validation;
  }

  @override
  WordResult resolveTurn(FormedWord word) => _turnResolver.resolve(word);

  @override
  List<Letter> generateLetters(int count) => _letterGenerator.generate(count);

  @override
  List<String> getSuggestions(String prefix, {int limit = 5}) =>
      _trie.getSuggestions(prefix, limit: limit);

  @override
  void resetBattle() {
    _turnResolver.reset();
  }
}

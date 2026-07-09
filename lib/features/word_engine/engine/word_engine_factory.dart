import 'package:wordbound/features/word_engine/data/datasources/local_dictionary_source.dart';
import 'package:wordbound/features/word_engine/data/repositories/dictionary_repository_impl.dart';
import 'package:wordbound/features/word_engine/domain/interfaces/word_engine.dart';
import 'package:wordbound/features/word_engine/engine/letter_generator.dart';
import 'package:wordbound/features/word_engine/engine/trie.dart';
import 'package:wordbound/features/word_engine/engine/word_engine_impl.dart';

class WordEngineFactory {
  static WordEngine createIndonesian() {
    final trie = Trie();
    final repository = DictionaryRepositoryImpl(
      source: LocalDictionarySource(),
      trie: trie,
    );
    final generator = LetterGenerator(
      letterRarities: LetterGenerator.indonesianLetterRarities(),
    );

    return WordEngineImpl(
      trie: trie,
      dictionaryRepository: repository,
      letterGenerator: generator,
    );
  }
}

import 'package:wordbound/features/word_engine/data/datasources/local_dictionary_source.dart';
import 'package:wordbound/features/word_engine/domain/interfaces/dictionary_repository.dart';
import 'package:wordbound/features/word_engine/engine/trie.dart';

class DictionaryRepositoryImpl implements DictionaryRepository {
  final LocalDictionarySource _source;
  final Trie _trie;
  final String _assetPath;

  DictionaryRepositoryImpl({
    required LocalDictionarySource source,
    required Trie trie,
    String assetPath = 'assets/dictionaries/id_ID.json',
  })  : _source = source,
        _trie = trie,
        _assetPath = assetPath;

  @override
  Future<void> initialize() async {
    final words = await _source.loadWords(_assetPath);
    for (final word in words) {
      _trie.insert(word.toLowerCase());
    }
  }

  @override
  bool isWord(String word) => _trie.search(word.toLowerCase());

  @override
  bool isPrefix(String prefix) => _trie.isPrefix(prefix.toLowerCase());
}

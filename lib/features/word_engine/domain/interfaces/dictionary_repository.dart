abstract class DictionaryRepository {
  Future<void> initialize();

  bool isWord(String word);

  bool isPrefix(String prefix);
}

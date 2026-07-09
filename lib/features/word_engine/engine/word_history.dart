class WordHistory {
  final Set<String> _words = {};

  bool add(String word) => _words.add(word);

  bool contains(String word) => _words.contains(word);

  void reset() => _words.clear();

  int get count => _words.length;
}

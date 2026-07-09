import 'trie_node.dart';

class Trie {
  final TrieNode _root = TrieNode();

  void insert(String word) {
    var node = _root;
    for (final code in word.codeUnits) {
      node = node.children.putIfAbsent(code, () => TrieNode());
    }
    node.isTerminal = true;
  }

  bool search(String word) {
    final node = _findNode(word);
    return node != null && node.isTerminal;
  }

  bool isPrefix(String prefix) {
    return _findNode(prefix) != null;
  }

  List<String> getSuggestions(String prefix, {int limit = 5}) {
    final results = <String>[];
    final node = _findNode(prefix);
    if (node == null) return results;

    final buffer = prefix.codeUnits.toList();
    _collectWords(node, buffer, results, limit);
    return results;
  }

  TrieNode? _findNode(String s) {
    var node = _root;
    for (final code in s.codeUnits) {
      final child = node.children[code];
      if (child == null) return null;
      node = child;
    }
    return node;
  }

  void _collectWords(
    TrieNode node,
    List<int> buffer,
    List<String> results,
    int limit,
  ) {
    if (results.length >= limit) return;
    if (node.isTerminal) {
      results.add(String.fromCharCodes(buffer));
    }
    for (final entry in node.children.entries) {
      if (results.length >= limit) return;
      buffer.add(entry.key);
      _collectWords(entry.value, buffer, results, limit);
      buffer.removeLast();
    }
  }
}

import 'dart:math';

import 'package:wordbound/features/word_engine/domain/models/letter.dart';
import 'package:wordbound/features/word_engine/domain/models/letter_rarity.dart';

class LetterGenerator {
  final Map<String, LetterRarity> _letterRarities;
  final Random _random;

  Map<String, LetterRarity> get letterRarities => _letterRarities;

  LetterGenerator({
    required Map<String, LetterRarity> letterRarities,
    Random? random,
  })  : _letterRarities = letterRarities,
        _random = random ?? Random();

  List<Letter> generate(int count) {
    final pool = _buildPool();
    return List.generate(count, (_) {
      final char = pool[_random.nextInt(pool.length)];
      return Letter(character: char, rarity: _letterRarities[char]!);
    });
  }

  List<String> _buildPool() {
    final pool = <String>[];
    for (final entry in _letterRarities.entries) {
      pool.addAll(List.filled(entry.value.weight, entry.key));
    }
    return pool;
  }

  static Map<String, LetterRarity> indonesianLetterRarities() => {
        'A': LetterRarity.common,
        'D': LetterRarity.common,
        'E': LetterRarity.common,
        'I': LetterRarity.common,
        'K': LetterRarity.common,
        'M': LetterRarity.common,
        'N': LetterRarity.common,
        'O': LetterRarity.common,
        'R': LetterRarity.common,
        'S': LetterRarity.common,
        'T': LetterRarity.common,
        'U': LetterRarity.common,
        'B': LetterRarity.uncommon,
        'C': LetterRarity.uncommon,
        'G': LetterRarity.uncommon,
        'L': LetterRarity.uncommon,
        'P': LetterRarity.uncommon,
        'Y': LetterRarity.uncommon,
        'F': LetterRarity.rare,
        'H': LetterRarity.rare,
        'J': LetterRarity.rare,
        'W': LetterRarity.rare,
        'V': LetterRarity.epic,
        'Z': LetterRarity.epic,
        'Q': LetterRarity.legendary,
        'X': LetterRarity.legendary,
      };
}

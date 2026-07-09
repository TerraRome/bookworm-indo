# word-game-engine

**Version:** 1.0.0
**Category:** Gameplay
**Tags:** `trie` `dictionary` `word-validation` `prefix-search` `scoring` `damage-calculation` `combo` `critical` `letter-rarity` `board-generation` `turn-flow`
**Trigger Keywords:** Word validation, Trie, Dictionary lookup, Damage calculation, Combo system, Critical hit, Letter generation, Word score, Turn resolution
**Related Skills:** flame-core, battle-system, game-balance, flame-architecture

---

## Purpose

Covers the word puzzle engine: the core gameplay mechanic. Includes dictionary management via Trie, word validation, letter generation with rarity, damage calculation from formed words, combo/critical systems, and turn resolution.

**Load this skill when:** working on word validation, dictionary loading, damage formulas, letter generation, turn flow, or any core word puzzle logic.

**Do NOT load when:** implementing UI, board rendering, input handling, or combat flow.

---

## Learning Objectives

- Trie construction and word lookup
- Dictionary loading and hot-reload preparation
- Letter generation with weighted rarity pools
- Damage formula: base → length bonus → tile bonus → combo → crit
- Combo tracker with capped multiplier
- Critical hit chance calculation
- Prefix search for live validation
- Word history and duplicate prevention
- Turn resolution orchestration
- Multi-language dictionary support

---

## Architecture

```
┌─────────────────────────────────────────────┐
│                Use Cases                     │
│  ValidateWord  │  ResolveTurn  │  GetLetters │
├─────────────────────────────────────────────┤
│              WordEngine (Facade)             │
│  Delegates to internal calculators/services  │
├────────────────────┬────────────────────────┤
│  Dictionary Repo   │  Engine Internals       │
│  (interface)       │  Trie, DamageCalc,     │
│                    │  LetterGen, ComboTrack, │
│                    │  ScoreCalc, WordHistory │
├────────────────────┴────────────────────────┤
│          Data Sources                        │
│  LocalDictionary  │  RemoteDictionary        │
└─────────────────────────────────────────────┘
```

### File Structure

```
features/word_engine/
├── domain/
│   ├── models/
│   │   ├── letter_rarity.dart
│   │   ├── letter.dart
│   │   ├── tile.dart
│   │   ├── tile_bonus.dart
│   │   ├── formed_word.dart
│   │   ├── damage_breakdown.dart
│   │   ├── word_validation_result.dart
│   │   ├── word_result.dart
│   │   └── combo_state.dart
│   └── interfaces/
│       ├── word_engine.dart
│       └── dictionary_repository.dart
├── engine/
│   ├── trie.dart
│   ├── trie_node.dart
│   ├── letter_generator.dart
│   ├── damage_calculator.dart
│   ├── combo_tracker.dart
│   ├── critical_hit_calculator.dart
│   ├── score_calculator.dart
│   ├── word_validator.dart
│   ├── word_history.dart
│   └── turn_resolver.dart
├── data/
│   ├── datasources/
│   └── repositories/
└── use_cases/
```

---

## Trie

```dart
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
}
```

### Complexity

| Operation | Time | Memory |
|---|---|---|
| Insert | O(L) — word length | O(total chars) — nodes |
| Search | O(L) | — |
| Prefix check | O(L) | — |
| Suggestions | O(L + results × branch) | — |

---

## Damage Formula

```
baseDamage     = Σ(tile.letter.rarity.damage)
lengthBonus    = baseDamage × 0.20 × max(0, word.length - 3)
tileApplied    = (base + lengthBonus) × tileMultiplier
comboApplied   = tileApplied × comboMultiplier (1.0 + combo × 0.15, cap 3.0)
finalDamage    = comboApplied × (isCrit ? 2.0 : 1.0)
score          = finalDamage
```

### Implementation

```dart
class DamageCalculator {
  const DamageCalculator();

  DamageBreakdown calculate({
    required FormedWord word,
    required double comboMultiplier,
    required bool isCrit,
  }) {
    final base = word.tiles.fold<int>(
      0, (sum, tile) => sum + tile.letter.rarity.damage,
    );

    final length = word.word.length;
    final lengthBonus = length > 3
        ? (base * 0.20 * (length - 3)).round()
        : 0;

    var tileMultiplier = 1.0;
    for (final tile in word.tiles) {
      if (tile.bonus != null) {
        tileMultiplier *= tile.bonus!.multiplier;
      }
    }

    final tileApplied = ((base + lengthBonus) * tileMultiplier).round();
    final comboApplied = (tileApplied * comboMultiplier).round();
    final total = isCrit ? comboApplied * 2 : comboApplied;

    return DamageBreakdown(
      base: base,
      lengthBonus: lengthBonus,
      tileApplied: tileApplied,
      comboApplied: comboApplied,
      isCrit: isCrit,
      total: total,
    );
  }
}
```

---

## Letter Rarity & Distribution

| Rarity | Weight | Damage | Crit Mod | Letter Pool |
|---|---|---|---|---|
| Common | 50% | 1 | 0% | A, D, E, I, K, M, N, O, R, S, T, U |
| Uncommon | 25% | 2 | +1% | B, C, G, L, P, Y |
| Rare | 15% | 4 | +2% | F, H, J, W |
| Epic | 8% | 7 | +2% | V, Z |
| Legendary | 2% | 12 | +2% | Q, X |

### Letter Generator

```dart
class LetterGenerator {
  final Map<String, LetterRarity> _letterRarities;
  final Random _random;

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
}
```

---

## Turn Resolution Flow

```
User submits word
    ↓
WordValidator.validate()
    ├── tooShort (< 2 chars)    → reject, combo reset
    ├── notInDictionary          → reject, combo reset
    ├── duplicate (used before)  → reject, combo reset
    └── valid                    → continue
    ↓
WordHistory.add(word)
ComboTracker.addStreak()
CriticalHitCalculator.calculate()
DamageCalculator.calculate()
ScoreCalculator.calculate()
    ↓
WordResult returned
```

---

## Critical Hit System

```dart
class CriticalHitCalculator {
  final Random _random;

  bool calculate({required FormedWord word}) {
    var chance = 5.0;  // base 5%

    for (final tile in word.tiles) {
      chance += tile.letter.rarity.critModifier;  // +1/2% per rarity
    }

    if (word.word.length > 4) {
      chance += (word.word.length - 4) * 1.0;  // +1% per letter beyond 4
    }

    return _random.nextDouble() * 100 < chance;
  }
}
```

---

## Combo System

| Streak | Multiplier | Bonus Damage |
|---|---|---|
| 0 | 1.0x | 0% |
| 1 | 1.15x | +15% |
| 3 | 1.45x | +45% |
| 6 | 1.9x | +90% |
| 10 | 2.5x | +150% |
| 13+ | 3.0x (cap) | +200% |

---

## Performance Budget

| Operation | Target |
|---|---|
| Trie load (50K words) | < 100ms |
| Word validation | < 1μs |
| Prefix check | < 1μs |
| Damage calculation | < 10μs |
| Turn resolution | < 10μs |
| Letter generation (16) | < 100μs |
| Trie memory (ID) | 3-5MB |

---

## Dictionary Data

```json
// assets/dictionaries/id_ID.json
["aku", "kamu", "dia", "makan", "minum", "tidur", ...]
```

### Multi-Language Support

```dart
class DictionaryRepositoryImpl implements DictionaryRepository {
  Future<void> initialize() async {
    final words = await _source.loadWords(_assetPath);
    for (final word in words) {
      _trie.insert(word.toLowerCase());
    }
  }
}
```

Switch language by changing `_assetPath` — no code changes needed.

---

## Anti-Patterns

| Anti-Pattern | Why |
|---|---|
| In-memory word list instead of Trie | O(n) lookup per validation — unacceptable for 50K+ words |
| Loading dictionary from network at startup | Blocks gameplay — bundle JSON, network update optional background |
| Damage formula with magic numbers | Unbalanced, impossible to tune — extract to config |
| No combo cap | Infinite damage scaling breaks game |
| Same word reuse in same battle | Trivializes combat — use WordHistory per battle |
| Generating letters with pure RNG | Frustrating streaks of all-rare or all-common — use weighted pool |
| Case-sensitive dictionary | Misses matches — normalize to lowercase |

---

## Checklist

- [ ] Trie implemented with HashMap-based children (Unicode-safe)
- [ ] Dictionary loaded from bundled JSON asset
- [ ] Word validation checks: length, dictionary, duplicate
- [ ] Damage formula has no magic numbers (all constants configurable)
- [ ] Combo multiplier has cap (3.0x)
- [ ] Critical hit has base chance (5%) with modifiers
- [ ] Letter generation uses weighted pool
- [ ] WordHistory resets per battle
- [ ] Multi-language support via asset path change
- [ ] All engine operations are synchronous (no async in hot path)
- [ ] All engine models are immutable (freezed)
- [ ] Engine performance profiled (< 1ms per turn)

---

## Prompt Hints

When implementing word validation:
- Always normalize input to lowercase
- Check length before dictionary lookup (cheaper check first)
- Use Trie.isPrefix for real-time validation as player taps tiles

When calculating damage:
- Sum base damage from each tile's letter rarity
- Apply length bonus for words > 3 letters
- Apply tile bonus multipliers
- Apply combo multiplier (capped at 3.0x)
- Roll for critical hit (double damage)
- Return DamageBreakdown for UI display

When generating letters:
- Build weighted pool once, cache it
- Generate 16 letters for 4x4 grid
- Replace consumed tiles with new ones from the same pool

When resolving a turn:
- Validate first, reset combo on failure
- On success: record word, increment combo, calculate damage + score
- Return WordResult for UI to display

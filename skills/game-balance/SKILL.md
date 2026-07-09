# game-balance

**Version:** 1.0.0
**Category:** Design
**Tags:** `exp-curve` `loot` `economy` `gold` `progression` `difficulty` `scaling` `risk-vs-reward`
**Trigger Keywords:** Game balancing, EXP curve, Level progression, Loot tables, Economy design, Difficulty scaling, Reward tuning, Progression system
**Related Skills:** battle-system, word-game-engine, flame-architecture, save-system, ui-game

---

## Purpose

Covers game balance design and implementation: EXP curves, level progression, loot tables, in-game economy (gold), difficulty scaling, and the risk-vs-reward trade-offs that drive engagement.

**Load this skill when:** designing progression, tuning damage numbers, implementing loot, setting EXP requirements, balancing difficulty, or adjusting the economy.

**Do NOT load when:** implementing combat logic, UI, or save systems.

---

## Learning Objectives

- EXP curve design (linear vs exponential vs logarithmic)
- Level-up stat progression
- Loot table design with rarity tiers
- Gold economy and sinks
- Difficulty scaling: enemy stats per level/zone
- Word puzzle difficulty tuning (letter rarity distribution)
- Risk-vs-reward decision points
- Data-driven balance configuration

---

## EXP Curve

### Formula

```
expForLevel(n) = baseExp × n^expCurveExponent

Level 1  → 100 XP
Level 2  → 200 XP
Level 10 → 1000 XP
Level 20 → 2000 XP
Level 50 → 5000 XP
```

### Implementation

```dart
class ExpCurve {
  final int baseExp;
  final double exponent;
  final int maxLevel;

  const ExpCurve({
    this.baseExp = 100,
    this.exponent = 1.5,
    this.maxLevel = 100,
  });

  int expForLevel(int level) {
    if (level <= 1) return 0;
    return (baseExp * pow(level, exponent)).round();
  }

  int totalExpForLevel(int level) {
    var total = 0;
    for (var i = 2; i <= level; i++) {
      total += expForLevel(i);
    }
    return total;
  }

  int levelFromExp(int totalExp) {
    var accumulated = 0;
    for (var level = 2; level <= maxLevel; level++) {
      accumulated += expForLevel(level);
      if (accumulated > totalExp) return level - 1;
    }
    return maxLevel;
  }
}
```

### Curve Comparison

| Curve | Exponent | Feel | Use Case |
|---|---|---|---|
| Linear | 1.0 | Constant growth | Early game only |
| Moderate | 1.5 | Steady ramp | Primary curve |
| Steep | 2.0 | Fast late-game wall | Hardcore games |
| Logarithmic | log(n) | Quick early, flat late | Skill-based games |

---

## Level-Up Stats

```dart
@freezed
class LevelUpRewards with _$LevelUpRewards {
  const factory LevelUpRewards({
    required int hpGain,
    required int attackGain,
    required int defenseGain,
    @Default(1) int skillPoints,
    @Default(false) bool newSkillUnlocked,
  }) = _LevelUpRewards;
}

class LevelUpService {
  LevelUpRewards calculateRewards(int newLevel, {required String characterClass}) {
    switch (characterClass) {
      case 'warrior':
        return LevelUpRewards(
          hpGain: 12 + (newLevel * 2),
          attackGain: 3 + (newLevel ~/ 5),
          defenseGain: 2 + (newLevel ~/ 4),
        );
      case 'mage':
        return LevelUpRewards(
          hpGain: 6 + newLevel,
          attackGain: 5 + (newLevel ~/ 3),
          defenseGain: 1 + (newLevel ~/ 5),
        );
      default:
        return LevelUpRewards(
          hpGain: 8 + newLevel,
          attackGain: 3 + (newLevel ~/ 4),
          defenseGain: 2 + (newLevel ~/ 5),
        );
    }
  }
}
```

---

## Loot Tables

```dart
@freezed
class LootEntry with _$LootEntry {
  const factory LootEntry({
    required String itemId,
    required double dropChance,  // 0.0 - 1.0
    @Default(1) int minQuantity,
    @Default(1) int maxQuantity,
  }) = _LootEntry;
}

@freezed
class LootTable with _$LootTable {
  const factory LootTable({
    required String id,
    required List<LootEntry> guaranteed,
    required List<LootEntry> random,
    @Default(1) int randomRolls,
  }) = _LootTable;
}

class LootService {
  final Random _random = Random();
  final Map<String, ItemDefinition> _itemDatabase;

  List<Item> rollLoot(LootTable table) {
    final items = <Item>[];

    // Guaranteed drops
    for (final entry in table.guaranteed) {
      final quantity = entry.minQuantity == entry.maxQuantity
          ? entry.minQuantity
          : entry.minQuantity + _random.nextInt(entry.maxQuantity - entry.minQuantity + 1);
      items.addAll(_createItems(entry.itemId, quantity));
    }

    // Random rolls
    for (var i = 0; i < table.randomRolls; i++) {
      for (final entry in table.random) {
        if (_random.nextDouble() < entry.dropChance) {
          items.add(_createItems(entry.itemId, 1).first);
        }
      }
    }

    return items;
  }

  List<Item> _createItems(String itemId, int quantity) {
    final def = _itemDatabase[itemId];
    if (def == null) return [];
    return List.generate(quantity, (_) => Item(
      id: itemId,
      name: def.name,
      rarity: def.rarity,
      type: def.type,
    ));
  }
}
```

### Loot Rarity Distribution

| Rarity | Drop Chance | Stat Multiplier | Sell Price |
|---|---|---|---|
| Common | 50% | 1.0x | 10g |
| Uncommon | 30% | 1.5x | 25g |
| Rare | 15% | 2.0x | 75g |
| Epic | 4% | 3.0x | 200g |
| Legendary | 1% | 5.0x | 500g |

---

## Gold Economy

```dart
class EconomyConfig {
  // Income sources
  final int goldPerBattle = 10 + Random().nextInt(20);    // 10-30g
  final int goldPerLevel = 50;
  final int goldPerWordLength = 5;                         // bonus per letter
  final int goldPerRareLetter = 3;                         // bonus per rare tile used

  // Sinks
  final int potionCost = 50;
  final int equipmentUpgradeCost = 100;
  final int skillUnlockCost = 200;
  final int reviveCost = 100;

  // Balance
  final double sinkRatio = 0.7;  // players should spend 70% of gold earned
}
```

### Gold Balance Formula

```
goldEarned = baseReward + (wordLength × lengthBonus) + (rareLettersUsed × rareBonus)
goldPerBattle (average) = 20g
battlesPerLevel (average) = 5
goldPerLevel = 100g

Sinks:
  Potion per 3 battles = 50g
  Upgrade every 3 levels = 100g
  Skill unlock every 5 levels = 200g
```

---

## Difficulty Scaling

```dart
class EnemyScalingConfig {
  final double hpScale = 1.15;        // +15% HP per zone
  final double attackScale = 1.12;     // +12% attack per zone
  final double defenseScale = 1.08;    // +8% defense per zone
  final int wordLengthMin = 2;         // minimum word length required
  final int wordLengthMax = 8;         // endgame word length expected

  CharacterStats scaleEnemy(EnemyTemplate template, int zone) {
    final scaleFactor = pow(scalingExponent, zone).toDouble();
    return CharacterStats(
      maxHp: (template.baseHp * scaleFactor).round(),
      currentHp: (template.baseHp * scaleFactor).round(),
      attack: (template.baseAttack * scaleFactor).round(),
      defense: (template.baseDefense * scaleFactor).round(),
    );
  }
}
```

### Zone Difficulty Table

| Zone | HP Mult | Atk Mult | Def Mult | Min Word | Recommended Level |
|---|---|---|---|---|---|
| 1 | 1.0x | 1.0x | 1.0x | 2 | 1-3 |
| 2 | 1.3x | 1.2x | 1.1x | 3 | 4-7 |
| 3 | 1.7x | 1.5x | 1.3x | 3 | 8-12 |
| 4 | 2.3x | 1.8x | 1.5x | 4 | 13-18 |
| 5 | 3.2x | 2.2x | 1.7x | 4 | 19-25 |
| 6+ | ×1.4/zone | ×1.3/zone | ×1.2/zone | 5 | 26+ |

---

## Word Puzzle Difficulty

```dart
class WordDifficultyConfig {
  /// Zone 1: mostly common letters
  /// Zone 5+: more rare/epic/legendary letters
  Map<String, double> letterRarityDistribution(int zone) {
    if (zone <= 2) {
      return {'common': 0.60, 'uncommon': 0.25, 'rare': 0.10, 'epic': 0.04, 'legendary': 0.01};
    } else if (zone <= 4) {
      return {'common': 0.45, 'uncommon': 0.25, 'rare': 0.18, 'epic': 0.10, 'legendary': 0.02};
    } else {
      return {'common': 0.30, 'uncommon': 0.25, 'rare': 0.22, 'epic': 0.15, 'legendary': 0.08};
    }
  }

  /// Board composition changes per zone
  int tileBonusCount(int zone) => (zone ~/ 2) + 1;  // 1 at zone 1, 2 at zone 2-3, etc.
}
```

---

## Risk vs Reward

| Player Action | Risk | Reward |
|---|---|---|
| Short word (2-3 letters) | Low damage | Quick turn, safe |
| Long word (6-8 letters) | Harder to find | High damage, more gold, crit chance |
| Use rare letters | Lose valuable tile | High damage, higher crit |
| Use all letters in one word | No tiles for defense | Massive damage, board reset |
| Skip/fail word | Combo reset | Avoid bad situation |
| Use skill with mana | Mana depleted | Status effects, burst damage |

---

## Data-Driven Configuration

All balance values live in JSON or constants, not scattered across code:

```dart
abstract class GameBalance {
  // Core formulas
  int expForLevel(int level);
  int damageReduction(int defense, int rawDamage);
  double comboMultiplier(int streak);

  // Economy
  int goldForBattle(int zone);
  int goldForWordLength(int length);
  int potionCost();

  // Difficulty
  CharacterStats enemyStats(String enemyId, int zone);
  double letterRarityWeight(String rarity, int zone);

  // Loot
  LootTable lootTable(String enemyId);
}
```

Implementation loads from bundled JSON, allowing balance patches without code changes.

---

## Anti-Patterns

| Anti-Pattern | Why |
|---|---|
| Magic numbers in damage formula | Impossible to tune — extract to config |
| Flat EXP requirements | Boring progression — use curve |
| No gold sinks | Hyperinflation, players hoard |
| Linear difficulty scaling | Stale at early and late game — use curve |
| Same loot at all levels | No incentive to progress — tier loot tables |
| Balance values split across files | Hard to audit — centralize in GameBalance |
| Tuning without player data | Guessing — collect analytics |

---

## Checklist

- [ ] EXP curve implemented (moderate exponent ~1.5)
- [ ] Level-up stats differentiated by class
- [ ] Loot tables with rarity-tiers (common through legendary)
- [ ] Gold economy has income sources and sinks
- [ ] Sink ratio ~70% of income
- [ ] Difficulty scales per zone with configurable multipliers
- [ ] Word puzzle difficulty tuned per zone (letter distribution)
- [ ] All balance values in centralized config (not scattered)
- [ ] Risk-vs-reward matrix documented
- [ ] Balance values loadable from JSON for patching

---

## Prompt Hints

When designing EXP curves:
- Use exponent 1.5 for moderate pacing
- First level requires 100 XP, level 50 requires ~35K XP total
- One battle = 50-100 XP depending on difficulty

When designing economy:
- Battles yield 10-30 gold
- Potions cost 50g (use every 3 battles)
- Equipment upgrades cost 100-500g
- Players should feel resource-constrained but not frustrated

When scaling difficulty:
- HP scales fastest, defense slowest
- Word length requirement increases with zones
- Rare letters appear more frequently in later zones
- Enemy resistances/weaknesses introduced from zone 3

When balancing loot:
- Common: 50%, Uncommon: 30%, Rare: 15%, Epic: 4%, Legendary: 1%
- Guaranteed + random rolls system
- Loot table per enemy type, scaled by zone

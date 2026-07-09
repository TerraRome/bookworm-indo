# battle-system

**Version:** 1.0.0
**Category:** Gameplay
**Tags:** `turn-based-combat` `player-turn` `enemy-turn` `buff` `debuff` `status-effects` `critical-hit` `skill-system` `battle-state` `damage-formula` `victory` `defeat`
**Trigger Keywords:** Turn-based combat, Battle flow, Enemy AI, Status effects, Skill system, Battle state machine, Damage application, Victory/defeat conditions
**Related Skills:** word-game-engine, flame-architecture, game-balance, flame-effects, ai-gameplay, ui-game

---

## Purpose

Covers the turn-based combat system: battle state machine, player/enemy turn flow, damage application, status effects (buff/debuff), skill system, and victory/defeat resolution.

**Load this skill when:** implementing combat flow, battle state management, enemy turns, status effects, skill usage, or battle win/loss conditions.

**Do NOT load when:** implementing the word puzzle engine, rendering, or audio.

---

## Learning Objectives

- Battle state machine (phases, transitions)
- Player turn: word submission → damage → animation
- Enemy turn: AI decision → attack → damage to player
- Status effects: application, tick, expiration
- Buff/debuff system with stacking rules
- Skill system for abilities and special attacks
- Damage application and mitigation (defense, resistances)
- Victory and defeat conditions
- Battle statistics tracking

---

## Battle State Machine

```
┌──────────┐     word submitted    ┌────────────┐
│  PLAYER  │ ───────────────────►  │  RESOLVE   │
│   TURN   │                       │   WORD     │
└──────────┘                       └─────┬──────┘
      ▲                                  │ damage applied
      │                                  ▼
      │                         ┌────────────────┐
      │                         │   ANIMATION    │
      │                         │    PLAYING     │
      │                         └───────┬────────┘
      │                                 │ animation done
      │                                 ▼
      │                        ┌──────────────────┐
      │                        │   CHECK VICTORY  │
      │                        │   enemy HP ≤ 0?  │
      │                        └───┬──────────┬───┘
      │                     dead    │          │ alive
      │                             ▼          ▼
      │                        ┌────────┐ ┌────────┐
      │                        │VICTORY │ │ ENEMY  │
      │                        │  FLOW  │ │  TURN  │
      │                        └────────┘ └────┬───┘
      │                                         │
      │                                         ▼
      │                                ┌──────────────┐
      │                                │ ENEMY ATTACK │
      │                                │  (AI selects │
      │                                │   action)    │
      │                                └──────┬───────┘
      │                                       │
      │                                       ▼
      │                                ┌────────────────┐
      │                                │   ANIMATION    │
      │                                │    PLAYING     │
      │                                └───────┬────────┘
      │                                       │ animation done
      │                                       ▼
      │                              ┌──────────────────┐
      │                              │  CHECK DEFEAT    │
      │                              │  player HP ≤ 0?  │
      │                              └───┬──────────┬───┘
      │                           dead   │          │ alive
      │                                   ▼          ▼
      │                              ┌────────┐  ┌──────────┐
      │                              │DEFEAT  │  │  PLAYER  │
      │                              │  FLOW  │  │   TURN   │◄────
      │                              └────────┘  └──────────┘
```

---

## Battle Bloc

```dart
// Battle State
@freezed
class BattleState with _$BattleState {
  const factory BattleState({
    required BattlePhase phase,
    required CharacterStats playerStats,
    required CharacterStats enemyStats,
    required List<StatusEffect> playerEffects,
    required List<StatusEffect> enemyEffects,
    required ComboState combo,
    required int turn,
    @Default([]) List<Letter> boardLetters,
    @Default([]) List<String> wordHistory,
  }) = _BattleState;

  const factory BattleState.initial({
    required CharacterStats playerStats,
    required CharacterStats enemyStats,
  }) = _Initial;
}

// Battle Events
@freezed
sealed class BattleEvent with _$BattleEvent {
  const factory BattleEvent.startBattle() = StartBattle;
  const factory BattleEvent.submitWord(FormedWord word) = SubmitWord;
  const factory BattleEvent.animationComplete() = AnimationComplete;
  const factory BattleEvent.skillUsed(String skillId) = SkillUsed;
  const factory BattleEvent.enemyTurnComplete() = EnemyTurnComplete;
  const factory BattleEvent.flee() = FleeBattle;
}
```

---

## Character Stats

```dart
@freezed
class CharacterStats with _$CharacterStats {
  const factory CharacterStats({
    required int maxHp,
    required int currentHp,
    required int attack,
    required int defense,
    required double critChance,
    required double critMultiplier,
    @Default(0) int shield,
    @Default([]) List<String> resistances,
    @Default([]) List<String> weaknesses,
  }) = _CharacterStats;

  const CharacterStats._();

  bool get isAlive => currentHp > 0;
  double get hpPercent => currentHp / maxHp;
}
```

---

## Damage Application

```dart
class DamageService {
  int calculateAppliedDamage({
    required int rawDamage,
    required CharacterStats defender,
    List<StatusEffect> defenderEffects = const [],
  }) {
    var damage = rawDamage;

    // Defense reduction
    damage = (damage * (100 / (100 + defender.defense))).round();

    // Status effect modifications
    for (final effect in defenderEffects) {
      if (effect is DamageReductionEffect) {
        damage = (damage * effect.multiplier).round();
      }
    }

    // Shield absorption
    if (defender.shield > 0) {
      final absorbed = damage.clamp(0, defender.shield);
      damage -= absorbed;
      // Shield reduced elsewhere
    }

    return damage.clamp(0, damage);  // minimum 1 damage?
  }

  bool isFatal(int damage, CharacterStats stats) {
    return stats.currentHp - damage <= 0;
  }
}
```

---

## Status Effects

```dart
@freezed
sealed class StatusEffect with _$StatusEffect {
  const factory StatusEffect.burn({
    required int damagePerTurn,
    required int remainingTurns,
  }) = BurnEffect;

  const factory StatusEffect.poison({
    required int damagePerTurn,
    required int remainingTurns,
  }) = PoisonEffect;

  const factory StatusEffect.stun({
    required int remainingTurns,
  }) = StunEffect;

  const factory StatusEffect.shield({
    required int amount,
    required int remainingTurns,
  }) = ShieldEffect;

  const factory StatusEffect.attackBuff({
    required double multiplier,
    required int remainingTurns,
  }) = AttackBuffEffect;

  const factory StatusEffect.defenseDebuff({
    required double multiplier,
    required int remainingTurns,
  }) = DefenseDebuffEffect;
}

// Status effect tick
List<StatusEffect> processEffects(List<StatusEffect> effects) {
  return effects.map((effect) {
    return effect.maybeWhen(
      burn: (dmg, turns) =>
          turns > 1 ? BurnEffect(damagePerTurn: dmg, remainingTurns: turns - 1) : effect,
      poison: (dmg, turns) =>
          turns > 1 ? PoisonEffect(damagePerTurn: dmg, remainingTurns: turns - 1) : effect,
      stun: (turns) =>
          turns > 1 ? StunEffect(remainingTurns: turns - 1) : effect,
      shield: (amt, turns) =>
          turns > 1 ? ShieldEffect(amount: amt, remainingTurns: turns - 1) : effect,
      attackBuff: (mult, turns) =>
          turns > 1 ? AttackBuffEffect(multiplier: mult, remainingTurns: turns - 1) : effect,
      defenseDebuff: (mult, turns) =>
          turns > 1 ? DefenseDebuffEffect(multiplier: mult, remainingTurns: turns - 1) : effect,
      orElse: () => effect,
    );
  }).where((e) => e.remainingTurns > 0).toList();
}
```

---

## Skill System

```dart
@freezed
class Skill with _$Skill {
  const factory Skill({
    required String id,
    required String name,
    required SkillType type,
    required int manaCost,
    required double damageMultiplier,
    required int cooldown,
    @Default(null) StatusEffect? appliedEffect,
    @Default(null) StatusEffect? selfEffect,
  }) = _Skill;
}

enum SkillType {
  damage,
  heal,
  buff,
  debuff,
  shield,
  ultimate,
}

class SkillService {
  SkillResult useSkill(Skill skill, CharacterStats user, CharacterStats target) {
    switch (skill.type) {
      case SkillType.damage:
        final damage = (skill.damageMultiplier * user.attack).round();
        return SkillResult(damage: damage, effect: skill.appliedEffect);
      case SkillType.heal:
        final heal = (skill.damageMultiplier * user.attack).round();
        return SkillResult(heal: heal);
      case SkillType.buff:
        return SkillResult(selfEffect: skill.selfEffect);
      case SkillType.shield:
        return SkillResult(shield: (skill.damageMultiplier * user.defense).round());
      default:
        return const SkillResult();
    }
  }
}
```

---

## Turn Orchestration

```dart
class TurnOrchestrator {
  final WordEngine wordEngine;
  final DamageService damageService;
  final StatusEffectService effectService;

  BattleState processPlayerTurn(BattleState state, FormedWord word) {
    // 1. Resolve word
    final wordResult = wordEngine.resolveTurn(word);

    if (wordResult.validation is! Valid) {
      return state.copyWith(
        combo: ComboState(streak: 0, maxStreak: state.combo.maxStreak),
        phase: wordResult.validation is TooShort
            ? state.phase
            : BattlePhase.playerTurn,
      );
    }

    // 2. Calculate damage to enemy
    final rawDamage = wordResult.damage!.total;
    final applied = damageService.calculateAppliedDamage(
      rawDamage: rawDamage,
      defender: state.enemyStats,
      defenderEffects: state.enemyEffects,
    );

    // 3. Apply damage
    final newEnemyStats = state.enemyStats.copyWith(
      currentHp: state.enemyStats.currentHp - applied,
    );

    // 4. Check victory
    if (!newEnemyStats.isAlive) {
      return state.copyWith(
        phase: BattlePhase.victory,
        enemyStats: newEnemyStats,
        wordHistory: [...state.wordHistory, word.word],
      );
    }

    // 5. Progress to animation phase
    return state.copyWith(
      phase: BattlePhase.animation,
      enemyStats: newEnemyStats,
      combo: ComboState(streak: wordResult.newCombo, maxStreak: state.combo.maxStreak),
      wordHistory: [...state.wordHistory, word.word],
    );
  }
}
```

---

## Victory & Defeat

```dart
@freezed
class BattleResult with _$BattleResult {
  const factory BattleResult.victory({
    required int turnsUsed,
    required int maxCombo,
    required int totalDamage,
    required int wordsFormed,
    required List<String> wordHistory,
    required List<String> rewards,
  }) = Victory;

  const factory BattleResult.defeat({
    required int turnsUsed,
    required int maxCombo,
    required int totalDamage,
    required int wordsFormed,
    required List<String> wordHistory,
  }) = Defeat;

  const factory BattleResult.fled() = Fled;
}
```

---

## Anti-Patterns

| Anti-Pattern | Why |
|---|---|
| Battle logic in Bloc only | Bloc becomes unmanageable — split into services/orchestrators |
| Damage formula duplicated in multiple places | Inconsistent — single DamageService |
| Status effects as raw maps | Unsafe, untestable — use sealed classes |
| Skills hardcoded in battle logic | Not extensible — use data-driven skill definitions |
| Enemy AI embedded in enemy component | Hard to tune — separate AI decision into strategy pattern |
| No animation phase between turns | Player can't see what happened |
| Instant victory/defeat without transition | Breaks game feel — always animate |

---

## Checklist

- [ ] Battle state machine has all phases (playerTurn, resolve, animation, enemyTurn, victory, defeat)
- [ ] Player turn flow: word submission → validation → damage → animation → check victory
- [ ] Enemy turn flow: AI decision → action → animation → check defeat
- [ ] Status effects have: application, per-turn tick, expiration
- [ ] Damage formula considers: raw damage, defense, effects, shield
- [ ] Skills are data-driven (configurable, not hardcoded)
- [ ] Victory/defeat conditions checked after every action
- [ ] Battle statistics tracked (turns, combo, damage, words)
- [ ] Animation phase prevents state transitions until complete
- [ ] All models immutable (freezed)

---

## Prompt Hints

When implementing battle flow:
- Use `BattleBloc` with sealed `BattleState` for all phase transitions
- Separate orchestration (TurnOrchestrator) from services (DamageService, EffectService)
- Always wait for animation to complete before transitioning to next phase

When implementing status effects:
- Use sealed class hierarchy for effect types
- Track remaining turns per effect
- Tick effects at start of affected entity's turn
- Remove expired effects after tick

When implementing skills:
- Define skills as data (freezed model), not code
- Common skills: attack, defend, heal
- Advanced skills: burn, poison, shield, buff, debuff
- Ultimate skills: high cooldown, high impact

When implementing victory/defeat:
- Create BattleResult with full statistics
- Pass rewards (gold, XP, items) from enemy definition
- Trigger scene transition after battle result is acknowledged

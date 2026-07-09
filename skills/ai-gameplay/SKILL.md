# ai-gameplay

**Version:** 1.0.0
**Category:** AI
**Tags:** `finite-state-machine` `behavior-tree` `decision-making` `boss-ai` `enemy-ai` `difficulty-adaptation` `target-selection` `combat-strategy`
**Trigger Keywords:** Enemy AI, Finite State Machine, Behavior Tree, Boss AI, Decision making, Target selection, Difficulty adaptation, Combat strategy
**Related Skills:** battle-system, game-balance, flame-architecture

---

## Purpose

Covers AI decision-making for enemies and bosses: Finite State Machines, Behavior Trees, target selection, difficulty adaptation, and combat strategy patterns.

**Load this skill when:** implementing enemy AI behavior, boss fight patterns, decision trees, difficulty scaling AI, or tactical combat decisions.

**Do NOT load when:** implementing game balance, UI, or player controls.

---

## Learning Objectives

- Finite State Machine (FSM) for simple enemy AI
- Behavior Trees for complex decision making
- Target selection strategies
- Difficulty adaptation: dynamic difficulty adjustment
- Boss AI pattern phases
- Combat strategy: when to use each action
- Action selection with utility-based scoring

---

## Architecture

```
game/
    ai/
        fsm/
            fsm_component.dart       ← FSM base class
            states/
                idle_state.dart
                patrol_state.dart
                attack_state.dart
                flee_state.dart
        behavior_tree/
            behavior_tree.dart        ← BT root node
            nodes/
                selector.dart
                sequence.dart
                condition.dart
                action.dart
        strategies/
            target_selection.dart     ← nearest, weakest, etc.
            difficulty_adjuster.dart  ← DDA tuning
        bosses/
            boss_ai.dart              ← phase-based boss pattern
    components/
        enemy_component.dart          ← uses AI component
```

---

## Finite State Machine

```dart
abstract class AiState {
  String get name;
  void onEnter(EnemyComponent enemy);
  void onExit(EnemyComponent enemy);
  AiState? update(EnemyComponent enemy, double dt);
}

class FsmComponent extends Component {
  AiState? _currentState;
  EnemyComponent _enemy;

  FsmComponent(this._enemy);

  void transitionTo(AiState newState) {
    _currentState?.onExit(_enemy);
    _currentState = newState;
    _currentState!.onEnter(_enemy);
  }

  @override
  void update(double dt) {
    if (_currentState == null) return;
    final next = _currentState!.update(_enemy, dt);
    if (next != null && next != _currentState) {
      transitionTo(next);
    }
  }
}
```

### Example State

```dart
class IdleState extends AiState {
  @override
  String get name => 'idle';

  @override
  void onEnter(EnemyComponent enemy) {
    enemy.velocity = Vector2.zero();
  }

  @override
  void onExit(EnemyComponent enemy) {}

  @override
  AiState? update(EnemyComponent enemy, double dt) {
    _idleTimer -= dt;
    if (_idleTimer <= 0) {
      if (enemy.detectsPlayer()) return AlertState();
      return PatrolState();
    }
    return null;
  }

  double _idleTimer = 2.0;
}

class AttackState extends AiState {
  @override
  String get name => 'attack';

  @override
  void onEnter(EnemyComponent enemy) {
    enemy.startAttackAnimation();
  }

  @override
  void onExit(EnemyComponent enemy) {
    enemy.endAttackAnimation();
  }

  @override
  AiState? update(EnemyComponent enemy, double dt) {
    if (enemy.attackAnimationComplete) {
      enemy.dealDamageToPlayer();
      if (enemy.playerInRange()) {
        return CooldownState();
      }
      return ChaseState();
    }
    return null;
  }
}
```

### FSM for Battle Enemies

```
          ┌────────────┐
          │   IDLE     │
          │  (wait)    │
          └─────┬──────┘
                │ turn starts
                ▼
       ┌────────────────┐
       │  DECIDE_ACTION  │
       │  (AI select)    │
       └───┬────┬────┬──┘
           │    │    │
     ┌─────┘    │    └─────┐
     ▼          ▼          ▼
┌────────┐ ┌────────┐ ┌────────┐
│ ATTACK │ │  SKILL │ │ DEFEND │
└───┬────┘ └───┬────┘ └───┬────┘
    │          │          │
    └──────────┴──────────┘
               │ action complete
               ▼
       ┌──────────────┐
       │  END_TURN     │
       │  (wait for    │
       │  player turn) │
       └──────────────┘
               │ next turn
               ▼
           (IDLE)
```

---

## Behavior Tree

```dart
// Base Node
abstract class BtNode {
  BtStatus update(EnemyComponent enemy, Blackboard blackboard);
}

enum BtStatus { success, failure, running }

// Selector: tries children in order, returns first success
class Selector extends BtNode {
  final List<BtNode> children;

  Selector(this.children);

  @override
  BtStatus update(EnemyComponent enemy, Blackboard blackboard) {
    for (final child in children) {
      final status = child.update(enemy, blackboard);
      if (status == BtStatus.success) return BtStatus.success;
      if (status == BtStatus.running) return BtStatus.running;
    }
    return BtStatus.failure;
  }
}

// Sequence: runs children until one fails
class Sequence extends BtNode {
  final List<BtNode> children;

  Sequence(this.children);

  @override
  BtStatus update(EnemyComponent enemy, Blackboard blackboard) {
    for (final child in children) {
      final status = child.update(enemy, blackboard);
      if (status == BtStatus.failure) return BtStatus.failure;
      if (status == BtStatus.running) return BtStatus.running;
    }
    return BtStatus.success;
  }
}

// Condition: checks blackboard or entity state
class Condition extends BtNode {
  final bool Function(EnemyComponent, Blackboard) predicate;

  Condition(this.predicate);

  @override
  BtStatus update(EnemyComponent enemy, Blackboard blackboard) {
    return predicate(enemy, blackboard) ? BtStatus.success : BtStatus.failure;
  }
}

// Action: performs an operation
class Action extends BtNode {
  final BtStatus Function(EnemyComponent, Blackboard) perform;

  Action(this.perform);

  @override
  BtStatus update(EnemyComponent enemy, Blackboard blackboard) {
    return perform(enemy, blackboard);
  }
}
```

### Battle AI Behavior Tree

```dart
class BattleAiTree {
  static BtNode build() {
    return Selector([
      // Priority 1: Use ultimate if ready
      Sequence([
        Condition((e, b) => b.canUseUltimate),
        Action((e, b) {
          e.useSkill('ultimate');
          b.usedUltimate = true;
          return BtStatus.success;
        }),
      ]),
      // Priority 2: Use skill if available and effective
      Sequence([
        Condition((e, b) => b.mana >= skillCost && e.playerHasVulnerability()),
        Action((e, b) {
          e.useSkill(b.bestSkillAgainst(e.player));
          return BtStatus.success;
        }),
      ]),
      // Priority 3: Heal if low HP
      Sequence([
        Condition((e, b) => e.hpPercent < 0.3 && b.potionsAvailable > 0),
        Action((e, b) {
          e.usePotion();
          b.potionsAvailable--;
          return BtStatus.success;
        }),
      ]),
      // Priority 4: Basic attack
      Action((e, b) {
        e.basicAttack();
        return BtStatus.success;
      }),
    ]);
  }
}
```

---

## Target Selection

```dart
abstract class TargetSelectionStrategy {
  CharacterStats? selectTarget(
    EnemyComponent enemy,
    List<CharacterStats> potentialTargets,
    Blackboard blackboard,
  );
}

class NearestTargetStrategy extends TargetSelectionStrategy {
  @override
  CharacterStats? selectTarget(
    EnemyComponent enemy,
    List<CharacterStats> targets,
    Blackboard blackboard,
  ) {
    double minDist = double.infinity;
    CharacterStats? nearest;
    for (final target in targets) {
      final dist = enemy.position.distanceTo(target.position);
      if (dist < minDist) {
        minDist = dist;
        nearest = target;
      }
    }
    return nearest;
  }
}

class WeakestTargetStrategy extends TargetSelectionStrategy {
  @override
  CharacterStats? selectTarget(
    EnemyComponent enemy,
    List<CharacterStats> targets,
    Blackboard blackboard,
  ) {
    int minHp = 999999;
    CharacterStats? weakest;
    for (final target in targets) {
      if (target.currentHp < minHp) {
        minHp = target.currentHp;
        weakest = target;
      }
    }
    return weakest;
  }
}

class ElementalWeaknessStrategy extends TargetSelectionStrategy {
  @override
  CharacterStats? selectTarget(
    EnemyComponent enemy,
    List<CharacterStats> targets,
    Blackboard blackboard,
  ) {
    for (final target in targets) {
      if (target.weaknesses.contains(enemy.element)) {
        return target;  // exploit elemental weakness
      }
    }
    return null;  // fallback to another strategy
  }
}
```

---

## Difficulty Adaptation

```dart
class DynamicDifficultyAdjuster {
  final Map<String, double> _difficultyFactors = {
    'hp_mult': 1.0,
    'damage_mult': 1.0,
    'attack_chance': 0.5,
    'skill_usage_chance': 0.3,
    'response_time': 1.0,  // delay before AI acts
  };

  int _playerWins = 0;
  int _playerLosses = 0;
  final int sampleSize = 5;

  void recordBattleResult(bool playerWon) {
    if (playerWon) _playerWins++; else _playerLosses++;
    if (_playerWins + _playerLosses >= sampleSize) {
      _adjust();
    }
  }

  void _adjust() {
    final ratio = _playerWins / (_playerWins + _playerLosses);

    if (ratio > 0.7) {
      // Player winning too much — increase difficulty
      _difficultyFactors['hp_mult'] = (_difficultyFactors['hp_mult']! * 1.1).clamp(1.0, 2.0);
      _difficultyFactors['damage_mult'] = (_difficultyFactors['damage_mult']! * 1.08).clamp(1.0, 2.0);
      _difficultyFactors['skill_usage_chance'] = (_difficultyFactors['skill_usage_chance']! + 0.05).clamp(0.0, 0.8);
    } else if (ratio < 0.3) {
      // Player losing too much — decrease difficulty
      _difficultyFactors['hp_mult'] = (_difficultyFactors['hp_mult']! * 0.95).clamp(0.5, 2.0);
      _difficultyFactors['damage_mult'] = (_difficultyFactors['damage_mult']! * 0.95).clamp(0.5, 2.0);
      _difficultyFactors['skill_usage_chance'] = (_difficultyFactors['skill_usage_chance']! - 0.05).clamp(0.0, 0.8);
    }

    _playerWins = 0;
    _playerLosses = 0;
  }
}
```

---

## Boss AI Patterns

```dart
class BossAiComponent extends Component {
  final List<BossPhase> phases;
  int _currentPhaseIndex = 0;
  double _phaseTimer = 0;

  BossAiComponent({required this.phases});

  BossPhase get currentPhase => phases[_currentPhaseIndex];

  @override
  void update(double dt) {
    _phaseTimer += dt;
    final phase = currentPhase;

    // Check phase transitions
    if (_phaseTimer >= phase.minDuration && _enemy.hpPercent <= phase.hpThreshold) {
      _transitionToNextPhase();
      return;
    }

    // Execute phase behavior
    phase.execute(_enemy, dt);
  }

  void _transitionToNextPhase() {
    _currentPhaseIndex = (_currentPhaseIndex + 1).clamp(0, phases.length - 1);
    _phaseTimer = 0;
    currentPhase.onEnter(_enemy);
  }
}

class BossPhase {
  final String name;
  final double hpThreshold;     // switch phase below this HP %
  final double minDuration;     // minimum time before phase switch
  final double attackSpeed;
  final List<String> availableSkills;
  final List<StatusEffect>? auras;
  final void Function(EnemyComponent) onEnter;

  BotNode behaviorTree;

  void execute(EnemyComponent enemy, double dt) {
    // Run behavior tree for this phase
    behaviorTree.update(enemy, _blackboard);
    // Apply auras
    auras?.forEach((aura) => enemy.applyEffect(aura));
  }
}
```

---

## Action Selection (Utility-Based)

```dart
class ActionScorer {
  double scoreAction(BattleAction action, EnemyComponent enemy, CharacterStats player) {
    switch (action.type) {
      case ActionType.basicAttack:
        return _scoreBasicAttack(enemy, player);
      case ActionType.skill:
        return _scoreSkillUsage(enemy, player);
      case ActionType.defend:
        return _scoreDefense(enemy);
      case ActionType.heal:
        return _scoreHealing(enemy);
    }
  }

  double _scoreBasicAttack(EnemyComponent enemy, CharacterStats player) {
    var score = 50.0;  // baseline
    if (player.currentHp < 30) score += 30;   // finish off
    if (enemy.hasBuff('attack_up')) score += 20;
    return score;
  }

  double _scoreSkillUsage(EnemyComponent enemy, CharacterStats player) {
    if (enemy.mana < enemy.bestSkill.manaCost) return 0;
    var score = 30.0;
    if (player.weaknesses.contains(enemy.bestSkill.element)) score += 40;
    if (player.currentHp < 50) score += 20;  // overkill potential
    return score;
  }

  double _scoreHealing(EnemyComponent enemy) {
    if (enemy.hpPercent > 0.5) return 0;
    return (1.0 - enemy.hpPercent) * 100;  // lower HP = higher score
  }
}
```

---

## Anti-Patterns

| Anti-Pattern | Why |
|---|---|
| AI logic in EnemyComponent update | Untestable, not reusable — separate into AI component |
| Hardcoded boss phases without data | Can't tune — define phases as data |
| No DDA in long games | Same difficulty regardless of player skill |
| FSM for complex boss AI | Spaghetti state transitions — use Behavior Tree for bosses |
| Perfect AI that never makes mistakes | Frustrating — add randomness and reaction delay |
| Single target selection strategy | Exploitable — use weighted combination |
| AI that ignores its own state (HP, mana) | Unrealistic — AI should consider self-preservation |

---

## Checklist

- [ ] Simple enemies use FSM (idle, attack, cooldown)
- [ ] Boss enemies use Behavior Tree or phase-based AI
- [ ] Target selection strategy configurable per enemy
- [ ] Dynamic difficulty adjustment tracks player win/loss ratio
- [ ] AI actions have weighted utility scoring
- [ ] AI considers own HP, mana, buffs/debuffs
- [ ] AI considers player state (HP, weaknesses)
- [ ] Boss phases have HP thresholds and minimum durations
- [ ] AI response delay prevents instant reactions
- [ ] Behavior Tree nodes: Selector, Sequence, Condition, Action

---

## Prompt Hints

When implementing enemy AI:
- Start with FSM for basic enemies (idle → alert → attack → cooldown)
- Use Behavior Tree when AI needs complex decision making
- Keep AI decision logic in `game/ai/`, not in enemy component

When implementing boss AI:
- Use phase system with HP thresholds
- Each phase has unique behavior tree + visual changes
- Transitions are dramatic (screen shake, dialogue, pause)

When implementing difficulty adaptation:
- Track last 5 battles win/loss
- Adjust enemy HP, damage, skill usage accordingly
- Never make AI impossible — always allow player skill to overcome

When implementing target selection:
- Combine strategies with weighted scores
- Basic enemies: nearest or random
- Smart enemies: exploit weaknesses, focus low HP
- Bosses: target based on phase-specific logic

When implementing behavior trees:
- Always check preconditions before actions (mana, cooldown, range)
- Use Selector for priorities (heal > buff > attack)
- Use Sequence for multi-step actions (approach → attack)

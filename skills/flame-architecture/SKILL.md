# flame-architecture

**Version:** 1.0.0
**Category:** Architecture
**Tags:** `feature-first` `clean-architecture` `game-systems` `services` `repositories` `dependency-injection` `folder-structure` `events` `communication`
**Trigger Keywords:** Game architecture, Feature-first, Clean architecture in Flame, Game systems pattern, ECS, Service locator, Game event bus, Component communication
**Related Skills:** flame-core, flame-performance, flame-ai, battle-system, save-system

---

## Purpose

Teaches how to structure a large-scale Flame game project using Clean Architecture and feature-first organization. Covers game systems, component communication patterns, dependency injection for game components, and the boundary between game code and presentation code.

**Load this skill when:** designing folder structure, creating a new feature, wiring DI for game components, designing component communication, or establishing architectural patterns.

**Do NOT load when:** implementing specific game mechanics, rendering, audio, or input handling.

---

## Project Structure

```
lib/
├── main.dart                        ← App entry, DI setup
├── app.dart                         ← MaterialApp, router
│
├── core/
│   ├── di/
│   │   └── injection_container.dart ← get_it + injectable config
│   ├── router/
│   │   └── app_router.dart          ← go_router config
│   ├── theme/
│   │   └── app_theme.dart           ← ThemeData, colors, text styles
│   ├── services/
│   │   ├── audio_service.dart       ← BGM/SFX management
│   │   ├── asset_service.dart       ← Preloading, caching
│   │   └── save_service.dart        ← Isar persistence wrapper
│   ├── constants/
│   │   └── game_constants.dart      ← Tuning values, formulas
│   ├── errors/
│   │   └── failures.dart            ← Failure sealed class
│   └── extensions/
│       └── vector2_ext.dart         ← Flame Vector2 extensions
│
├── features/
│   ├── battle/                      ← Battle feature
│   │   ├── data/
│   │   ├── domain/
│   │   └── presentation/
│   │       ├── bloc/
│   │       ├── pages/
│   │       └── widgets/
│   │
│   ├── word_engine/                 ← Word puzzle engine
│   │   ├── domain/
│   │   ├── engine/
│   │   ├── data/
│   │   └── use_cases/
│   │
│   ├── inventory/
│   ├── progression/
│   │   └── ...
│   └── ...
│
└── game/                            ← Flame game code
    ├── wordbound_game.dart           ← FlameGame subclass
    ├── world/
    │   ├── world_config.dart
    │   └── world_builder.dart
    ├── components/
    │   ├── player_component.dart
    │   ├── enemy_component.dart
    │   ├── board_component.dart       ← 4x4 tile grid
    │   ├── tile_component.dart
    │   └── effects/
    │       ├── damage_number_component.dart
    │       └── screen_flash_component.dart
    ├── systems/
    │   ├── combat_system.dart         ← Coordinates damage application
    │   ├── movement_system.dart
    │   └── camera_system.dart
    └── mixins/
        ├── game_state_mixin.dart
        └── input_mixin.dart
```

---

## Component Communication

Flame components communicate with each other and with the Bloc layer through these patterns:

```
┌──────────────┐     Events (Bloc)     ┌──────────────┐
│  Game Widget  │ ◄──────────────────► │  Battle Bloc  │
│  (Flutter)    │                      │  (Logic)      │
└──────────────┘                      └──────┬───────┘
       ▲                                      │
       │ Game calls                           │ State changes
       ▼                                      ▼
┌─────────────────────────────────────────────────────┐
│              WordboundGame (FlameGame)               │
│              (gets BlocState via listener)           │
├─────────────────────────────────────────────────────┤
│  Component Tree                                      │
│  ├── BoardComponent   ───┐                          │
│  ├── TileComponent    ───┤→ dispatch() → Bloc event  │
│  ├── EnemyComponent   ───┘                          │
│  └── EffectsLayer                                    │
└─────────────────────────────────────────────────────┘
```

### Communication Rules

| From | To | Method |
|---|---|---|
| Component | Component | Direct method call (if coupled) or EventBus (if decoupled) |
| Component | Bloc | `context.read<BattleBloc>().add(Event())` via GameWidget |
| Bloc | Component | Listen to Bloc state, call component methods |
| System | Component | System iterates components and modifies them directly |
| Service | Component | Service is injected, component calls service methods |

---

## Game Systems Pattern

Systems are classes called each frame from `FlameGame.update()` that coordinate multiple components.

```dart
class CombatSystem {
  final WordboundGame game;

  CombatSystem(this.game);

  void update(double dt) {
    final battleState = game.battleState;
    if (battleState == null || battleState.phase != BattlePhase.enemyTurn) return;

    final enemy = game.delta.query<EnemyComponent>().firstOrNull;
    final player = game.delta.query<PlayerComponent>().firstOrNull;
    if (enemy == null || player == null) return;

    if (enemy.isReadyToAct) {
      final damage = enemy.calculateAttack();
      player.takeDamage(damage);
      game.events.add(EnemyAttackedEvent(damage: damage));
    }
  }
}
```

---

## Dependency Injection for Game

```dart
// injection_container.dart
final sl = GetIt.instance;

Future<void> initDependencies() async {
  // Core services
  sl.registerLazySingleton<AudioService>(() => AudioServiceImpl());
  sl.registerLazySingleton<SaveService>(() => SaveServiceImpl());

  // Game engine (singleton)
  sl.registerSingleton<WordEngine>(WordEngineFactory.createIndonesian());

  // Features
  sl.registerFactory(() => BattleBloc(
    sl<WordEngine>(),
    sl<AudioService>(),
  ));
}
```

### Game Component Injection

Game components are NOT registered in DI — they're created by the game itself. Only services, repositories, and Blocs use DI.

```dart
// Correct: game creates its own components
class BoardComponent extends Component {
  final WordEngine _engine;

  BoardComponent({required WordEngine engine}) : _engine = engine;
}

// In game setup:
add(BoardComponent(engine: sl<WordEngine>()));
```

---

## Bloc ↔ Game Communication

### Component → Bloc

```dart
class TileComponent extends Component with TapCallbacks {
  late final BattleBloc _bloc;  // Injected via constructor or context

  @override
  void onTapUp(TapUpEvent event) {
    _bloc.add(TileTappedEvent(tileId: id));
  }
}
```

### Bloc → Component

```dart
// In GameWidget's overlayBuilderMap or via BlocListener
class BattlePage extends StatelessWidget {
  @override
  Widget build(BuildContext context) {
    return BlocListener<BattleBloc, BattleState>(
      listener: (ctx, state) {
        final game = ctx.findAncestorWidgetOfExactType<GameWidget>()?.game;
        if (game != null) {
          (game as WordboundGame).onBattleStateChanged(state);
        }
      },
      child: GameWidget(game: WordboundGame()),
    );
  }
}
```

---

## Feature Boundaries

### Rule: A feature never imports from another feature.

```
battle/    ← can import core/, game/
inventory/ ← can import core/, game/
word_engine/ ← can import core/

battle/ must NOT import word_engine/ directly.
Instead, word_engine/ exposes its interface in domain/, which battle/ uses.
```

### Exceptions

- `core/` is importable by everything
- `game/` is importable by features (it's the shared game runtime)
- Presentation layers import domain models, not data implementations

---

## Testing Strategy

| Layer | Test Type | What to Test |
|---|---|---|
| Domain models | Unit | Immutability, equality, computed properties |
| Use Cases | Unit | Input → output mapping |
| Engine | Unit | Trie, damage calculation, combo, validation |
| Bloc | Unit | Event → State transitions |
| Components | Widget/Flame | Rendering, hitbox, callbacks |
| Repositories | Integration | Dictionary loading, database read/write |
| Systems | Integration | Multi-component coordination |

---

## Anti-Patterns

| Anti-Pattern | Why |
|---|---|
| Game logic inside widgets | Untestable, ties game state to widget lifecycle |
| `globalKey<GameWidget>()` to access game methods | Fragile, defeats DI — inject game reference instead |
| Bloc dependency inside Flame components | Breaks separation — pass data via constructor |
| ECS (Entity Component System) without need | Adds complexity for a word game with few entities |
| Singletons for everything | Tight coupling, hard to test — use DI with scoped lifetimes |
| Importing data layer directly from presentation | Breaches Clean Architecture — go through domain interfaces |

---

## Checklist

- [ ] Project follows feature-first structure
- [ ] game/ directory separated from features/
- [ ] Components don't import Bloc directly (receive data via constructor)
- [ ] Blocs don't import game components
- [ ] All cross-feature communication goes through core/ interfaces
- [ ] DI container set up before runApp()
- [ ] GameWidget created per-route, destroyed on navigation
- [ ] Systems pattern used for cross-component coordination
- [ ] No global state outside of DI container
- [ ] Each feature is independently testable

---

## Prompt Hints

When creating a new feature:
- Create `feature_name/data/`, `feature_name/domain/`, `feature_name/presentation/`
- Domain contains models + interfaces only (no Flutter/Flame imports)
- Data contains implementations + datasources
- Presentation contains Bloc + pages + widgets

When creating a game component:
- Place in `game/components/` with a descriptive name
- Receive dependencies via constructor
- Use `QueryList` for sibling lookups

When connecting Bloc to game:
- BlocListener watches state changes and calls game methods
- Components dispatch events to Bloc via injected reference
- Never call Bloc methods from inside `update()` unless triggered by state change

When deciding between System and Component:
- Component: owns its own state and behavior (player, enemy, tile)
- System: coordinates multiple components (combat, camera, input)
- System is called from FlameGame.update()

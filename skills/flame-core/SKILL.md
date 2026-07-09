# flame-core

**Version:** 1.0.0
**Category:** Engine
**Tags:** `game-loop` `game-widget` `components` `world` `camera` `scene` `lifecycle`
**Trigger Keywords:** Flame game loop, GameWidget, Component hierarchy, World, Camera, Scene management
**Related Skills:** flame-rendering, flame-architecture, flame-camera, flame-collision, flame-input

---

## Purpose

Teaches how to structure the core Flame game lifecycle, component hierarchy, and scene management. This is the foundation skill — every game built with Flame depends on these concepts.

**Load this skill when:** implementing a new game scene, setting up the GameWidget, managing component lifecycles, or structuring the game loop.

**Do NOT load when:** working on UI outside the game canvas, rendering optimization, audio, or input handling specifically.

---

## Learning Objectives

- GameWidget integration with Flutter widget tree
- FlameGame lifecycle: onLoad, update, render
- Component hierarchy and composition
- World and Camera relationship
- Scene/route management patterns
- Coordinate system fundamentals

---

## Best Practices

- Always extend `Component` for game entities, never put game logic in widgets
- Use `onLoad()` for async initialization, never block the constructor
- Keep `update()` under 1ms — heavy work belongs in isolates or deferred tasks
- Children are owned by their parent; manual `remove()` + null avoids dangling references
- Prefer `addToParent()` over direct `add()` for decoupled component setup
- Use `ChangeNotifier` or Bloc for game state that UI widgets observe — never poll
- One `GameWidget` per route — create/destroy cleanly on navigation

---

## Architecture

```
Flutter Widget Tree
    └── GameWidget
            └── FlameGame
                    ├── World (background, tiles, environment)
                    │       ├── TileMapComponent
                    │       ├── ParallaxBackgroundComponent
                    │       └── ...
                    ├── Camera (viewport into World)
                    ├── HUD (overlay, fixed to screen)
                    │       ├── TextComponent
                    │       └── ...
                    └── Game entities
                            ├── PlayerComponent
                            ├── EnemyComponent
                            ├── ProjectileComponent
                            └── ...
```

### Clean Architecture Position

```
presentation/
    pages/
        BattlePage.dart  ← contains GameWidget
    widgets/
        BattleHUD.dart   ← Flutter widgets overlaid on GameWidget
game/
    core/                ← FlameGame subclass, component registration
    components/          ← PlayerComponent, EnemyComponent, etc.
    systems/             ← MovementSystem, CombatSystem (called in update)
    world/              ← World configuration, tile maps
```

Game logic lives in `game/` — outside of `features/`. It communicates with presentation via Bloc.

---

## Component Lifecycle

| Phase | Method | Purpose |
|---|---|---|
| Creation | constructor | Set initial state, NEVER async |
| Loading | onLoad() | Load assets, initialize children |
| Ready | | Component is active and rendering |
| Update | update(dt) | Per-frame logic, capped at 60 fps |
| Render | render(Canvas) | Custom drawing (rarely override) |
| Removal | onRemove() | Cleanup timers, listeners, controllers |

---

## Coordinate System

- Origin: top-left corner of the game canvas
- X: right-positive
- Y: down-positive
- `size` is set by `GameWidget` sizing
- `canvasToWorld()` and `worldToCanvas()` for camera-aware coordinate conversion
- Always use `Vector2` for positions, never separate x/y

---

## Common Patterns

### Game Setup

```dart
class WordboundGame extends FlameGame {
  late final World world;
  late final CameraComponent camera;

  @override
  Future<void> onLoad() async {
    world = World();
    camera = CameraComponent(world: world);
    camera.viewfinder.anchor = Anchor.center;
    addAll([world, camera]);
  }
}
```

### GameWidget Integration

```dart
GameWidget(
  game: WordboundGame(),
  overlayBuilderMap: {
    'hud': (ctx, game) => BattleHUD(game: game as WordboundGame),
  },
)
```

### Component Registration

```dart
class BoardComponent extends Component {
  @override
  Future<void> onLoad() async {
    // Load sprites, create tile children
    for (var row = 0; row < 4; row++) {
      for (var col = 0; col < 4; col++) {
        add(TileComponent(position: Vector2(col * 80.0, row * 80.0)));
      }
    }
  }
}
```

---

## Anti-Patterns

| Anti-Pattern | Why |
|---|---|
| Game logic in widget build methods | Breaks separation, impossible to test, causes rebuild storms |
| Blocking constructor with asset loading | Blocks the widget tree, causes jank |
| Polling game state from widgets each frame | Wastes CPU, use ChangeNotifier or Bloc subscription |
| Modifying component tree during render | Use `add()` / `remove()` outside of render callbacks |
| Using `Game` instead of `FlameGame` | Missing component system and camera support |

---

## Performance

- `update()` runs every frame (16.6ms target at 60fps). Budget: < 1ms for logic, 15ms+ for rendering
- Component tree traversal is O(n) — keep active component count under 500
- Use `with Pausable` for components that don't need per-frame updates (idle enemies, static tiles)
- Use `QueryList` for efficient entity lookups, avoid `findByKeyName()` in hot paths
- `HasUpdate()` mixin: only add when the component needs per-frame updates
- Priority-based component ordering: sort background < game entities < effects < UI

---

## Checklist

- [ ] GameWidget wraps the game in a single route
- [ ] FlameGame.onLoad handles all async init
- [ ] CameraComponent separates world from viewport
- [ ] update(dt) is guarded by delta cap (max 0.05s to prevent spiral)
- [ ] Components are removed cleanly with onRemove()
- [ ] No game logic inside Flutter widgets
- [ ] Game communicates state changes via Bloc events
- [ ] Component tree depth stays under 10 levels
- [ ] HUD uses overlayBuilderMap, not world-space components
- [ ] Coordinate system is consistent (Vector2 everywhere)

---

## Prompt Hints

When creating a new scene:
- Extend `Component` for the scene root
- Add it to the `World` via `camera.world.add(scene)`
- Use `SequentialSceneController` or manual `remove()`/`add()` for transitions

When setting up the game:
- Always use `FlameGame` (not `Game`) for component system access
- Inject game services (audio, input, save) via constructor, never resolve from global locator inside game loop

When using `GameWidget`:
- Wrap the page in a BlocProvider that the `overlayBuilderMap` widgets consume
- Never nest `GameWidget` inside scrollable views

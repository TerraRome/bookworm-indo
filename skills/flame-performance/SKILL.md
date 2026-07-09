# flame-performance

**Version:** 1.0.0
**Category:** Optimization
**Tags:** `profiling` `memory` `pooling` `rendering` `optimization` `object-lifecycle` `asset-loading` `60-fps`
**Trigger Keywords:** Performance profiling, Memory optimization, Object pooling, Render optimization, FPS, Asset loading, GC pressure, Draw call optimization
**Related Skills:** flame-rendering, flame-animation, flame-core, flame-audio, flame-collision

---

## Purpose

Covers all performance optimization techniques for Flame games: profiling, memory management, object pooling, render optimization, GC pressure reduction, and maintaining 60 FPS on mobile devices.

**Load this skill when:** optimizing frame rate, reducing memory usage, implementing object pools, profiling bottlenecks, or debugging performance issues.

**Do NOT load when:** implementing new features, unless performance is an explicit requirement.

---

## Learning Objectives

- Profiling tools and workflow (Flame dev tools, DevTools, timeline)
- 60 FPS budget breakdown
- Object pooling patterns
- Render optimizations (draw calls, overdraw, batch)
- Memory management (asset lifecycle, cache strategy)
- GC pressure reduction techniques
- Component tree optimization
- Async asset loading strategies

---

## 60 FPS Budget

```
Total frame budget: 16.6ms

┌─────────────────────────────────┐
│ Input processing      ~1ms      │
│ Game logic (update)   ~2ms      │
│ Collision detection   ~1ms      │
│ Animation update      ~0.5ms    │
│ Rendering             ~10ms     │
│ Buffer/VSync          ~2ms      │
└─────────────────────────────────┘
```

If any stage exceeds its budget by >3ms consistently, frame drops occur.

---

## Profiling Workflow

```dart
// Add FpsCounterComponent to game
add(FpsCounterComponent());

// Start with:
// 1. Flame DevTools extension (flutter: flame inspector)
// 2. Flutter DevTools > Performance > Timeline
// 3. Flutter DevTools > Memory
// 4. Custom stopwatch logging

class Profiler {
  final Map<String, _Metric> _metrics = {};

  void begin(String label) => _metrics[label] = _Metric(DateTime.now());

  void end(String label) {
    final metric = _metrics[label];
    if (metric != null) {
      metric.elapsed = DateTime.now().difference(metric.start);
      if (metric.elapsed > Duration(milliseconds: 3)) {
        print('[PERF] $label: ${metric.elapsed.inMicroseconds}µs');
      }
    }
  }
}

class _Metric {
  final DateTime start;
  Duration elapsed = Duration.zero;
  _Metric(this.start);
}
```

### Optimization Order

1. Profile and identify bottleneck (never guess)
2. Fix the bottleneck with the highest time contribution
3. Re-profile to verify improvement
4. Repeat

---

## Object Pooling

```dart
class ComponentPool<T extends Component> {
  final Queue<T> _pool = Queue();
  final T Function() _factory;
  final void Function(T) _reset;

  ComponentPool({required T Function() factory, required void Function(T) reset})
      : _factory = factory,
        _reset = reset;

  T obtain() {
    if (_pool.isEmpty) return _factory();
    final item = _pool.removeFirst();
    _reset(item);
    return item;
  }

  void release(T item) {
    item.removeFromParent();
    _pool.add(item);
  }

  void prewarm(int count) {
    for (var i = 0; i < count; i++) {
      _pool.add(_factory());
    }
  }
}

// Usage
final damageNumberPool = ComponentPool<DamageNumberComponent>(
  factory: () => DamageNumberComponent(text: '', position: Vector2.zero()),
  reset: (c) { c.opacity = 1; c.lifetime = 0; },
);
```

### What to Pool

| Type | Pool? | Reason |
|---|---|---|
| Damage numbers | Yes | Spawn frequently in combat |
| Projectiles | Yes | 5-10 active, rapid spawn/kill |
| Particles | Yes | Hundreds per second |
| Enemies | Maybe | If frequent spawning |
| Tiles | No | Persistent, never destroyed |
| HUD components | No | Persistent |

---

## Render Optimization

```dart
// BAD: per-sprite rendering
void render(Canvas canvas) {
  for (final tile in _tiles) {
    tile.sprite.render(canvas);  // N draw calls
  }
}

// GOOD: SpriteBatch (1 draw call)
final batch = SpriteBatch(_atlasImage);
for (final tile in _tiles) {
  batch.add(
    source: tile.sourceRect,
    transform: Matrix4.translationValues(tile.x, tile.y, 0),
  );
}
batch.render(canvas);
```

### Draw Call Budget

| Device | Max Draw Calls | Target |
|---|---|---|
| High-end (iPhone 15, S23) | 300-500 | Keep under 200 |
| Mid-range (iPhone 11, A50) | 150-250 | Keep under 100 |
| Low-end (budget Android) | 50-100 | Keep under 50 |

---

## Memory Management

```dart
class AssetManager {
  final Map<String, List<String>> _sceneAssets = {};
  final Set<String> _loaded = {};

  void register(String scene, List<String> assets) {
    _sceneAssets[scene] = assets;
  }

  Future<void> loadScene(String scene) async {
    final assets = _sceneAssets[scene] ?? [];
    await Future.wait(assets.map((a) => _load(a)));
    _unloadUnused(scene);
  }

  Future<void> _load(String asset) async {
    if (_loaded.contains(asset)) return;
    await Flame.images.load(asset);
    _loaded.add(asset);
  }

  void _unloadUnused(String currentScene) {
    final active = _sceneAssets[currentScene]?.toSet() ?? {};
    for (final asset in _loaded.toSet()) {
      if (!active.contains(asset)) {
        Flame.images.remove(asset);
        _loaded.remove(asset);
      }
    }
  }
}
```

### Memory Budgets

| Asset Type | Budget | Notes |
|---|---|---|
| Textures (total) | < 50MB | Uncompressed sprite atlas |
| Audio (concurrent) | < 10MB | PCM decoded in memory |
| Trie (dictionary) | < 5MB | Indonesian only |
| Particle textures | < 2MB | Small, reusable |
| UI assets | < 10MB | Persistent |

---

## GC Pressure Reduction

```dart
// BAD: allocation in hot loop
void update(double dt) {
  final newPos = Vector2(x + 1, y + 1);  // allocated every frame
  position = newPos;
}

// GOOD: reuse
final _tempVector = Vector2.zero();
void update(double dt) {
  _tempVector.setValues(x + 1, y + 1);
  position = _tempVector;
}

// BAD: allocation in collision callback
void onCollisionStart(...) {
  final event = MyEvent(data);  // allocated on every collision
}

// GOOD: pre-allocate or use value objects
```

### Allocation Hotspots

| Location | Risk | Mitigation |
|---|---|---|
| update() per frame | High | Zero allocations in update |
| Input callbacks | High | Reuse event objects |
| Collision callbacks | Medium | Pre-allocate events |
| Effect animations | Medium | Pool effect objects |
| Bloc event mapping | Low | Immutable events are fine |

---

## Component Tree Optimization

- Keep active component count under 500
- Remove off-screen components (frustum culling)
- Use `HasUpdate` mixin only when needed — components without it skip update
- Batch children under shared parent for single traversal
- `QueryList` over `findByKeyName` for frequent lookups

```dart
// Efficient: QueryList cached reference
late final QueryList<EnemyComponent> _enemies;

@override
void onLoad() {
  _enemies = query<EnemyComponent>();
}

// Inefficient: findByKeyName per frame (O(n) scan of children)
```

---

## Anti-Patterns

| Anti-Pattern | Why |
|---|---|
| Premature optimization | Added complexity without data — always profile first |
| No pooling for frequently spawned objects | GC thrashing on mobile |
| Allocations in update() | Triggers GC during gameplay, frame drops |
| Unlimited component children | O(n) traversal per frame, memory leak |
| Loading all assets at startup | Slow initial load, memory waste |
| `OpacityEffect` on many components | Each forces a save/restore canvas layer — expensive |
| Overdraw from transparent overlapping sprites | GPU fills same pixel multiple times |

---

## Checklist

- [ ] FpsCounterComponent active during development
- [ ] Profile taken before and after optimizations
- [ ] All hot-path update() methods have zero allocations
- [ ] Pools implemented for damage numbers, projectiles, particles
- [ ] SpriteBatch used for tile grids and repeated sprites
- [ ] Draw calls < 100 for mid-range devices
- [ ] AssetManager manages per-scene loading/unloading
- [ ] Texture memory < 50MB total
- [ ] `HasUpdate` mixin only on components that need per-frame logic
- [ ] QueryList used for repeated entity queries
- [ ] Off-screen components removed or disabled
- [ ] No Canvas.save/restore in performance-critical paths

---

## Prompt Hints

When profiling:
- Add `FpsCounterComponent` first to establish baseline
- Check Flutter DevTools > Timeline for frame breakdown
- Look for >16ms frames and identify the bottleneck stage

When optimizing:
- Start with worst offender (highest ms contribution)
- Fix one bottleneck at a time, re-profile after each change
- Never optimize without profiling data

When implementing pools:
- Pre-warm with initial capacity matching expected concurrent count
- Reset() must fully restore component to fresh state
- Release back to pool instead of removing

When managing memory:
- Scene-based asset loading/unloading
- Clear audio cache on scene transitions
- Monitor with DevTools Memory tab for leaks

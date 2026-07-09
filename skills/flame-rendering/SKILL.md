# flame-rendering

**Version:** 1.0.0
**Category:** Rendering
**Tags:** `sprite` `sprite-sheet` `canvas` `text` `image-cache` `sprite-batch` `render-pipeline` `layering` `paint` `blend-mode`
**Trigger Keywords:** Sprite rendering, SpriteSheet, Canvas drawing, Image cache, SpriteBatch, Render layering, Paint
**Related Skills:** flame-core, flame-animation, flame-performance, asset-pipeline

---

## Purpose

Covers all rendering techniques in Flame: sprites, sprite sheets, direct canvas drawing, text rendering, image caching, batching, and render pipeline optimization.

**Load this skill when:** implementing any visual rendering, optimizing draw calls, working with sprite sheets, or applying visual effects.

**Do NOT load when:** handling input, audio, game logic, or component architecture.

---

## Learning Objectives

- Sprite loading, caching, and rendering
- SpriteSheet parsing and frame extraction
- Direct Canvas drawing for custom effects
- Text rendering with TextComponent and TextRenderer
- Image cache management and preloading
- SpriteBatch for GPU-instanced rendering
- Render layer ordering and priority
- Paint configuration and blend modes

---

## Best Practices

- Preload all sprites in `onLoad()` via `Flame.images.load()` or `Sprite.load()`
- Use `SpriteBatch` for static geometry (tile maps, particle systems)
- Never create `Paint` objects in render loops — cache them
- Use `SpritePath` for animated skeletal sprites when needed
- Prefer `SpriteComponent` over raw canvas drawing
- Use `Anchor` consistently across all sprites (default: top-left)
- Layer ordering: `priority` field on Component (lower = drawn first)
- Use `Canvas.save()` / `restore()` for temporary transform changes

---

## Architecture

```
Rendering Pipeline
    FlameGame.render()
        └── CameraComponent.render()
                ├── World.render()              ← priority sorted
                │       ├── Background (priority -100)
                │       ├── Tiles (priority 0)
                │       ├── Entities (priority 10)
                │       ├── Particles (priority 50)
                │       └── ...
                └── HUD render()                ← fixed to viewport
```

### Clean Architecture Position

Sprites and rendering config live in `assets/` and are accessed via repository/service in `core/assets/`. Components receive pre-loaded sprites via constructor injection — they never load assets themselves.

```
core/
    assets/
        asset_service.dart       ← preloads, caches, provides sprites
        sprite_sheet_service.dart  ← parses and caches sprite sheets
game/
    components/
        TileComponent.dart       ← receives Sprite via constructor
```

---

## Sprite Loading

```dart
// Preload in game service
await Flame.images.load('tiles/letter_tile.png');
await Sprite.load('tiles/letter_tile.png');  // alternative

// Use in component
final sprite = Sprite(flameImage);  // from already-loaded image
```

### Image Cache

```dart
// Check cache
Flame.images.containsKey('tiles/letter_tile.png');

// Manual cache management
Flame.images.clear();          // clear all
Flame.images.remove('path');   // single entry

// Loading with progress
final images = <String>[];
for (final entry in manifest) {
  await Flame.images.load(entry);
  images.add(entry);
}
```

---

## SpriteSheet

```dart
final sheet = SpriteSheet(
  image: await Flame.images.load('ui/icons.png'),
  srcSize: Vector2(32, 32),      // each cell
  columns: 10,
  rows: 5,
);

// Get single frame
final frame = sheet.getSprite(0, 2);

// Animation from sequence
final anim = sheet.createAnimation(
  row: 1,
  stepTime: 0.1,
  from: 0, to: 5,
);
```

---

## SpriteBatch (GPU Instancing)

Use when rendering many identical sprites (tile grid, particles):

```dart
final batch = SpriteBatch(sprite.image);
batch.add(source: Rect.fromLTWH(0, 0, 32, 32), transform: Matrix4.identity());
batch.add(source: Rect.fromLTWH(32, 0, 32, 32), transform: Matrix4.identity());

// In render method
batch.render(canvas);
```

**Performance gain:** 1 draw call vs N draw calls for N sprites. Critical for 4x4 tile grids or particle systems.

---

## Text Rendering

```dart
// TextComponent (preferred)
TextComponent(
  text: 'Damage: 42',
  textRenderer: TextPaint(
    style: TextStyle(fontSize: 24, color: Colors.white, fontFamily: 'GameFont'),
  ),
  anchor: Anchor.center,
);

// Direct canvas (custom effects)
final textPainter = TextPainter(
  text: TextSpan(text: 'Score', style: TextStyle(color: Colors.white)),
  textDirection: TextDirection.ltr,
)..layout();
textPainter.paint(canvas, Offset(10, 10));
```

---

## Render Layers

```dart
// Priority system
class BackgroundComponent extends Component {
  @override
  int get priority => -100;  // drawn first
}

class PlayerComponent extends Component {
  @override
  int get priority => 10;
}

class EffectComponent extends Component {
  @override
  int get priority => 50;   // drawn last (on top)
}
```

---

## Paint & Blend Modes

```dart
// Cached paint (never allocate in render loop)
final _whitePaint = Paint()..color = Color(0xFFFFFFFF);
final _glowPaint = Paint()
  ..color = Color(0x80FFFFFF)
  ..blendMode = BlendMode.add;

// In render
canvas.drawRect(rect, _whitePaint);
canvas.drawCircle(center, radius, _glowPaint);  // additive glow
```

---

## Anti-Patterns

| Anti-Pattern | Why |
|---|---|
| Creating `Paint()` in render/update | GC pressure, frame drops |
| Loading sprites per-component | Slow startup, duplicate memory |
| Raw canvas drawing for simple sprites | Misses Flame optimizations, harder to maintain |
| SpriteSheet.createAnimation per frame | Creates list each call — cache the animation |
| Unbounded image cache | Memory leak on scene transitions |
| No priority on components | Undefined draw order, z-fighting |

---

## Performance

| Technique | Draw Calls | Use Case |
|---|---|---|
| Direct Sprite.render() | 1 per sprite | UI, player, enemies |
| SpriteBatch | 1 total | Tile maps, grid, particles |
| SpriteSheet.createAnimation | 1 per frame | Animated characters |
| Raw Canvas | N calls | Custom effects only |

- Keep draw calls under 100 for 60fps
- SpriteBatch reduces CPU-GPU transfer overhead
- Image cache: clear unused sprites on scene transition
- `Sprite.load()` caches internally — no need to double-cache
- Use `Canvas.clipRect()` sparingly (stalls GPU pipeline)

---

## Checklist

- [ ] All sprites preloaded before GameWidget mounts
- [ ] Paint objects cached as fields, not allocated per frame
- [ ] Priority assigned to every rendered component
- [ ] SpriteBatch used for repeated geometry (tiles)
- [ ] Image cache cleared on scene transitions
- [ ] Anchor consistent across all sprites
- [ ] Blend modes used only where visually necessary
- [ ] No raw Canvas drawing for standard sprite rendering
- [ ] TextRenderer configured once, reused
- [ ] SpriteSheet parsed once, cached

---

## Prompt Hints

When rendering a tile grid:
- Use `SpriteBatch` for the entire grid in a single draw call
- Generate the batch once when tiles change, not every frame

When rendering damage numbers:
- Use `TextComponent` with a timer-based remove
- Cache the `TextPaint` instance globally

When rendering backgrounds:
- Use lowest priority (-100 or lower)
- Parallax: use `ParallaxComponent` with `ParallaxImageData`

When optimizing:
- Profile with Flutter DevTools > Flame tab
- Check draw calls in the inspector
- Reduce overdraw by minimizing transparent sprite overlap

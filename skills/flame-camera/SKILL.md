# flame-camera

**Version:** 1.0.0
**Category:** Rendering
**Tags:** `camera-component` `viewfinder` `viewport` `world` `zoom` `follow` `camera-shake` `parallax`
**Trigger Keywords:** Camera movement, Viewport, Zoom in/out, Follow target, Camera shake, Parallax scrolling, World bounds
**Related Skills:** flame-core, flame-rendering, flame-animation, flame-performance

---

## Purpose

Covers the CameraComponent in Flame: viewport management, world following, zoom, camera shake, parallax backgrounds, and bounds clamping.

**Load this skill when:** implementing camera movement, scrolling levels, screen shake, zoom effects, parallax backgrounds, or following a target entity.

**Do NOT load when:** managing UI/HUD overlays, input handling, or audio.

---

## Learning Objectives

- CameraComponent structure: viewfinder + viewport
- World vs viewport coordinate systems
- FollowComponent for target tracking
- Zoom levels and transitions
- Camera shake effect
- ParallaxComponent for depth scrolling
- Bounds clamping (prevent showing outside world)

---

## Best Practices

- Always separate `World` from `CameraComponent` — never mutate world entities' positions to simulate camera movement
- Use `CameraComponent` with `Viewfinder` for all camera movement — never modify entity positions for scroll
- Set `worldBounds` on the viewfinder to prevent showing empty space outside the world
- Use `FollowComponent` for smooth player tracking with configurable offsets
- Zoom: animate `viewfinder.zoom` with effects, never snap
- Camera shake: apply to `viewfinder` position, offset it momentarily and restore
- Parallax: use `ParallaxComponent` in world space, not camera space

---

## Architecture

```
CameraComponent
    ├── Viewport         ← screen area the camera sees (usually full game canvas)
    │       └── size     ← pixel dimensions of the view
    └── Viewfinder       ← position/zoom/rotation of what the camera is looking at
            ├── position ← world coordinate the camera is centered on
            ├── zoom     ← scale factor (1.0 = normal)
            ├── angle    ← rotation
            └── anchor   ← which part of the viewfinder aligns with position
```

### Clean Architecture Position

Camera configuration is part of `game/` setup, initialized alongside the World. Camera commands are called from systems (e.g., `CameraSystem`) or from Bloc event handlers.

```
game/
    systems/
        camera_system.dart   ← processes camera commands from Bloc
    world/
        world_config.dart    ← world bounds, camera defaults
```

---

## Camera Setup

```dart
class WordboundGame extends FlameGame {
  late final CameraComponent camera;
  late final World world;

  @override
  Future<void> onLoad() async {
    world = World();
    camera = CameraComponent(world: world);

    // Configure viewfinder
    camera.viewfinder.anchor = Anchor.center;
    camera.viewfinder.position = Vector2(400, 300);
    camera.viewfinder.zoom = 1.0;

    // Clamp to world bounds
    camera.viewfinder.worldBounds = Rect.fromLTWH(0, 0, 800, 600);

    addAll([world, camera]);
  }
}
```

---

## Following a Target

```dart
// Simple follow (instant)
void updateCamera(double dt) {
  camera.viewfinder.position = player.position;
}

// Smooth follow with offset
class CameraFollowSystem {
  void follow(Viewfinder vf, Vector2 target, Vector2 offset) {
    final desired = target + offset;
    vf.position = vf.position.lerp(desired, 0.05);
  }
}

// Bounds-aware follow
void followWithBounds(Viewfinder vf, Vector2 target, Rect bounds) {
  var x = target.x.clamp(bounds.left + vf.size.x / 2, bounds.right - vf.size.x / 2);
  var y = target.y.clamp(bounds.top + vf.size.y / 2, bounds.bottom - vf.size.y / 2);
  vf.position = Vector2(x, y);
}
```

---

## Zoom

```dart
// Animated zoom
add(
  ScaleEffect.to(
    Vector2(1.5, 1.5),  // target zoom
    EffectController(duration: 0.5, curve: Curves.easeInOut),
  )..onComplete(() {
    camera.viewfinder.zoom = 1.5;
  }),
);

// Zoom directly
camera.viewfinder.zoom = 1.0;  // normal
camera.viewfinder.zoom = 2.0;  // 2x zoomed in

// Zoom while keeping world position centered
camera.viewfinder.zoom = newZoom;
```

---

## Camera Shake

```dart
// Manual shake
Future<void> shake(CameraComponent camera, {double intensity = 10, double duration = 0.3}) async {
  final original = camera.viewfinder.position;
  var elapsed = 0.0;
  const frequency = 15.0;

  while (elapsed < duration) {
    final decay = 1.0 - (elapsed / duration);
    final offsetX = sin(elapsed * frequency * 2 * pi) * intensity * decay;
    final offsetY = cos(elapsed * frequency * 2 * pi) * intensity * decay;
    camera.viewfinder.position = original + Vector2(offsetX, offsetY);
    elapsed += 1 / 60;
    await Future.delayed(const Duration(milliseconds: 16));
  }

  camera.viewfinder.position = original;
}

// Using ShakeEffect (from flame_effects)
add(ShakeEffect(
  strength: Vector2(8, 8),
  duration: 0.25,
  frequency: 20,
));
```

---

## Parallax

```dart
add(ParallaxComponent(
  loadFrom: {
    ParallaxImageData('background/stars.png'),
    ParallaxImageData('background/mountains.png'),
    ParallaxImageData('background/forest.png'),
  },
  baseVelocity: Vector2(20, 0),  // auto-scroll speed
  velocityMultiplierDelta: Vector2(0.1, 0),  // depth factor per layer
));
```

---

## Coordinate Conversion

```dart
// Canvas → World (for input)
final worldPos = camera.canvasToWorld(canvasPosition);

// World → Canvas (for overlay HUD)
final canvasPos = camera.worldToCanvas(worldPos);

// Check if entity is visible (frustum culling)
final isVisible = camera.containsEntity(entity);
```

---

## Anti-Patterns

| Anti-Pattern | Why |
|---|---|
| Moving World children instead of Camera | Breaks all coordinate conversions, breaks input hit-testing |
| No worldBounds set | Camera shows empty void outside world edges |
| Snapping camera position | Jarring visual — always interpolate |
| Per-frame shake in update without decay | Shake never stops or looks mechanical |
| ParallaxComponent inside CameraComponent | Parallax moves with camera, defeating the effect — place in World |
| Multiple CameraComponents active | Only one camera renders at a time |

---

## Performance

- Camera transform recalculated once per frame — negligible cost
- Zoom: no performance impact (GPU handles scale)
- Shake: pure position math, < 0.01ms per frame
- Parallax: 3-5 layers with auto-scroll, < 0.1ms per frame
- World bounds: frustum culling is automatic for components outside viewport
- Overdraw: camera doesn't affect overdraw — that's render layer optimization
- Follow interpolation: lerp factor of 0.05 gives smooth 200ms catch-up

---

## Checklist

- [ ] CameraComponent created with World reference
- [ ] viewfinder.anchor set (usually Anchor.center)
- [ ] worldBounds set to prevent showing void
- [ ] Follow system uses interpolation, not snap
- [ ] Camera shake has decay curve
- [ ] Coordinate conversions use camera.canvasToWorld / worldToCanvas
- [ ] ParallaxComponent in World, not Camera
- [ ] Only one active CameraComponent
- [ ] Zoom transitions animated, never snapped
- [ ] Frustum culling checked for off-screen entities

---

## Prompt Hints

When setting up the game world:
- Create CameraComponent in onLoad() after World creation
- Set default zoom to 1.0 (pixel-perfect)
- worldBounds = full level rectangle

When following the player:
- Smooth follow: lerp with factor 0.05-0.1
- Bounds-aware: clamp to prevent showing outside world
- Offset: shift camera slightly in movement direction for "look ahead"

When implementing shake:
- Use ShakeEffect from flame_effects
- Intensity: 8-12px for hits, 3-5px for footsteps
- Duration: 0.15-0.3s (short and punchy)

When implementing parallax:
- Layer 0 (furthest): 0.1x speed multiplier (stars)
- Layer 1: 0.3x (mountains)
- Layer 2 (nearest): 0.6x (trees/foreground)
- Never put gameplay-relevant entities on parallax layers

# flame-collision

**Version:** 1.0.0
**Category:** Physics
**Tags:** `collision-callbacks` `rectangle-hitbox` `circle-hitbox` `polygon-hitbox` `sensors` `collision-type` `collision-optimization`
**Trigger Keywords:** Collision detection, Hitbox, RectangleHitbox, CircleHitbox, PolygonHitbox, CollisionCallbacks, Sensor collision, Spatial partitioning
**Related Skills:** flame-core, flame-input, flame-performance, flame-architecture

---

## Purpose

Covers collision detection in Flame: hitbox types, collision callbacks, passive sensors, collision filtering, and spatial optimization for large entity counts.

**Load this skill when:** implementing any collision between game entities (player-enemy, projectile-target), hitbox-based tap detection, or physics interactions.

**Do NOT load when:** rendering, animation, audio, or input handling without spatial components.

---

## Learning Objectives

- Hitbox shape types and configuration
- CollisionCallbacks mixin: onCollisionStart, onCollision, onCollisionEnd
- Sensor hitboxes (no physical response)
- CollisionType: active, passive, inactive
- Spatial partitioning for optimization
- Hitbox offset, size, and anchor alignment
- Compound hitboxes (multiple shapes per component)

---

## Best Practices

- Always pair `CollisionCallbacks` with at least one hitbox child
- Match hitbox shape to visual sprite shape for fair gameplay
- Use `CollisionType.passive` for tiles, walls, and terrain
- Use `CollisionType.active` for moving entities (player, enemies, projectiles)
- Use `CollisionType.inactive` for entities that never collide (HUD, particle emitters)
- Sensors: extend `Hitbox` with `isSensor = true` for overlap detection without physics response
- Offset hitboxes to match sprite center/anchor
- Compound hitboxes: add multiple hitbox shapes to a single component for complex collision profiles

---

## Architecture

```
Component with CollisionCallbacks
    ├── RectangleHitbox    ← primary hitbox
    ├── CircleHitbox       ← secondary (e.g., head hitbox for height)
    └── ...

Collision Detection Flow:
    FlameGame.update()
        → HasCollisionDetection mixin
            → Spatial hash check
                → Broad phase (AABB overlap)
                    → Narrow phase (shape-specific)
                        → CollisionCallbacks invoked
```

### Clean Architecture Position

Collision callbacks are in `game/components/`. They dispatch events (e.g., `HitByProjectile`) to Bloc — they never contain game logic directly.

```
game/
    components/
        PlayerComponent.dart    ← CollisionCallbacks
            → dispatches PlayerHitEvent to Bloc
```

---

## Hitbox Setup

```dart
class PlayerComponent extends PositionComponent with CollisionCallbacks {
  @override
  Future<void> onLoad() async {
    add(RectangleHitbox(
      size: Vector2(48, 64),
      anchor: Anchor.center,
      position: Vector2(-24, -32),  // offset relative to component
    ));
  }

  @override
  void onCollisionStart(Set<Vector2> intersectionPoints, PositionComponent other) {
    if (other is EnemyComponent) {
      // dispatch damage event
    }
  }

  @override
  void onCollisionEnd(PositionComponent other) {
    if (other is EnemyComponent) {
      // left collision zone
    }
  }
}
```

### Hitbox Types

| Shape | Constructor | Use Case |
|---|---|---|
| RectangleHitbox | `(size, position, anchor)` | Most entities |
| CircleHitbox | `(radius, position)` | Rounded entities, projectiles |
| PolygonHitbox | `(vertices)` | Complex shapes, hitbox tuning |

---

## Sensors

```dart
// Detection zone without physical collision
class PickupRange extends CircleHitbox {
  PickupRange() : super(radius: 64) {
    isSensor = true;
  }
}

// Component with both contact hitbox and sensor
class PlayerComponent extends PositionComponent with CollisionCallbacks {
  @override
  Future<void> onLoad() async {
    add(RectangleHitbox(size: Vector2(40, 56)));  // body collision
    add(PickupRange());  // pickup detection (sensor)
  }
}
```

---

## CollisionType

| Type | Detects | Detected By | Physical Response |
|---|---|---|---|
| active | active + passive | active + passive | Both pushed apart |
| passive | active | active | Pushed by active |
| inactive | nothing | nothing | Nothing |

```dart
class WallComponent extends PositionComponent {
  @override
  Future<void> onLoad() async {
    add(RectangleHitbox()..collisionType = CollisionType.passive);
  }
}
```

---

## Spatial Partitioning

For scenes with >50 collidable entities:

```dart
class WordboundGame extends FlameGame with HasCollisionDetection {
  @override
  Future<void> onLoad() async {
    // Spatial hash auto-configured based on world size
    // Grid cell size: default 1000px
    // Tune via CollisionDetection.gridSize
  }
}
```

### Optimization Rules

- < 50 entities: no optimization needed, default broad phase is fine
- 50-200: spatial hash (default) works well
- > 200: custom spatial partition (quadtree) or reduce active hitboxes
- Static geometry (walls, tiles): `CollisionType.passive` — spatial hash efficiently skips them

---

## Compound Hitboxes

```dart
class CharacterComponent extends PositionComponent with CollisionCallbacks {
  @override
  Future<void> onLoad() async {
    // Primary body hitbox
    add(RectangleHitbox(
      size: Vector2(40, 56),
      anchor: Anchor.center,
    ));
    // Head hitbox (critical hit zone)
    add(CircleHitbox(
      radius: 14,
      position: Vector2(0, -28),
    ));
  }
}
```

---

## Anti-Patterns

| Anti-Pattern | Why |
|---|---|
| CollisionCallbacks without hitbox children | Silently fails — callbacks never trigger |
| Active hitboxes on static terrain | Wasted CPU checks against other static objects |
| Giant hitboxes (covering full screen) | Every entity overlaps it — burning O(n²) checks |
| Per-frame hitbox recreation | Allocates hitbox objects every frame |
| Game logic inside onCollisionStart | Breaks testability, couples collision to domain |
| isSensor = true but expecting push-out | Sensors detect only, no physical response |

---

## Performance

- Collision detection runs every frame. Budget: < 2ms for up to 100 entities
- Broad phase (AABB): O(n + collisions) with spatial hash
- Narrow phase (shape-specific): O(1) per collision pair
- Rectangle-Rectangle: fastest (4 comparisons)
- Circle-Circle: 1 distance check
- Polygon: most expensive, use sparingly
- Spatial hash grid size: tune to average entity size (e.g., 64px for 32px entities)

---

## Checklist

- [ ] Every collidable component has at least one hitbox child
- [ ] CollisionType correctly assigned (active/passive/inactive)
- [ ] Sensor hitboxes marked isSensor = true
- [ ] Spatial partitioning active for >50 entities
- [ ] No game logic in collision callbacks — dispatch events instead
- [ ] Hitbox size/offset matches visual sprite
- [ ] Compound hitboxes used for complex shapes
- [ ] Collision detection mixin added to FlameGame
- [ ] PolygonHitbox vertices are convex and clockwise
- [ ] No hitbox recreation in update loop

---

## Prompt Hints

When implementing player-enemy collision:
- Player: RectangleHitbox, CollisionType.active
- Enemy: RectangleHitbox, CollisionType.active
- onCollisionStart dispatches PlayerHitEvent

When implementing projectile-target collision:
- Projectile: CircleHitbox (radius = visual size / 2)
- onCollisionStart dispatches ProjectileHitEvent
- Remove projectile on collision (removeFromParent())

When implementing pickup detection:
- Player sensor: larger CircleHitbox with isSensor = true
- Pickup: RectangleHitbox, CollisionType.passive
- Sensor overlap triggers onCollisionStart without pushing either entity

When implementing walls:
- Wall: RectangleHitbox, CollisionType.passive
- Player: RectangleHitbox, CollisionType.active
- Player automatically pushed out of wall by collision resolution

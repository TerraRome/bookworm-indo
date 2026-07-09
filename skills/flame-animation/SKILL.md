# flame-animation

**Version:** 1.0.0
**Category:** Animation
**Tags:** `sprite-animation` `effects` `move-effect` `rotate-effect` `scale-effect` `opacity-effect` `animation-group` `animation-ticker` `particles` `screen-shake`
**Trigger Keywords:** Sprite animation, MoveTo, ScaleTo, FadeIn, AnimationGroup, ParticleSystem, Screen shake, Tween animation
**Related Skills:** flame-rendering, flame-core, flame-effects, flame-performance

---

## Purpose

Covers all animation techniques in Flame: sprite-based animation (flipbook), tween-driven component effects, particle systems, and screen-wide effects like shake.

**Load this skill when:** animating characters, creating visual effects, implementing screen shake, using particles, or chaining animation sequences.

**Do NOT load when:** setting up static rendering, handling input, or managing game state.

---

## Learning Objectives

- SpriteAnimation from SpriteSheet sequences
- Effect system: MoveEffect, RotateEffect, ScaleEffect, OpacityEffect
- AnimationGroup for parallel/sequential chaining
- AnimationTicker for frame-by-frame control
- Particle systems: built-in and custom
- Screen shake implementation
- Effect lifecycle management

---

## Best Practices

- Cache `SpriteAnimation` instances — never recreate per animation start
- Use `HasPaint` mixin with `OpacityEffect` for fade transitions
- Chain complex sequences with `AnimationGroup` instead of nested callbacks
- Remove effects on component removal to prevent ghost listeners
- Use `removeOnFinish = true` for one-shot effects (damage numbers, hit sparks)
- Particles: pool reusable emitters, don't create/destroy every frame
- Screen shake: use `CameraComponent.viewfinder` shake, not entity position jitter

---

## Architecture

```
Component
    └── Effects (added via add(Effect))
            ├── MoveEffect         → position
            ├── RotateEffect       → angle
            ├── ScaleEffect        → scale
            ├── OpacityEffect      → opacity (requires HasPaint)
            └── AnimationGroup     → container
                    ├── SequentialEffect
                    └── ParallelEffect

Component
    └── SpriteAnimationComponent  → flipbook animation
            └── SpriteAnimation   → list of frames with stepTime
```

Effects live in `game/components/effects/` — one file per effect type. Particle emitters in `game/particles/`.

---

## SpriteAnimation

```dart
// From SpriteSheet
final sheet = SpriteSheet(...);
final runAnim = sheet.createAnimation(
  row: 0, stepTime: 0.1, from: 0, to: 7,
);

// Component with looping animation
final player = SpriteAnimationComponent()
  ..animation = runAnim
  ..size = Vector2(64, 64);

// One-shot animation (explosion, hit spark)
final explosion = SpriteAnimationComponent()
  ..animation = explosionAnim
  ..removeOnFinish = true;
```

---

## Tween Effects

```dart
// Move effect
add(
  MoveEffect.to(
    Vector2(100, 200),
    EffectController(duration: 0.5, curve: Curves.easeOut),
  ),
);

// Chained effects
add(
  MoveEffect.to(
    Vector2(100, 200),
    EffectController(duration: 0.3),
  )..then(
    ScaleEffect.to(
      Vector2(2, 2),
      EffectController(duration: 0.2),
    ),
  ),
);
```

### EffectController Options

| Parameter | Purpose |
|---|---|
| duration | Total effect time |
| speed | Alternative to duration (pixels/sec) |
| curve | Easing curve (default: linear) |
| alternate | Forward then reverse |
| repeatCount | Loop N times (infinite: -1) |
| startDelay | Delay before effect begins |

---

## AnimationGroup

```dart
// Parallel: move AND fade simultaneously
add(
  AnimationGroup(
    [
      MoveEffect.to(Vector2(200, 0), EffectController(duration: 1.0)),
      OpacityEffect.fadeOut(EffectController(duration: 1.0)),
    ],
  ),
);

// Sequential: move THEN fade
add(
  AnimationGroup.sequence([
    MoveEffect.to(Vector2(200, 0), EffectController(duration: 0.5)),
    OpacityEffect.fadeOut(EffectController(duration: 0.3)),
  ]),
);
```

---

## Particles

```dart
// Built-in particle
add(
  ParticleSystemComponent(
    particle: Particle.generate(
      count: 20,
      generator: (i) => AcceleratedParticle(
        acceleration: Vector2(0, 200),
        speed: Vector2(50, -200),
        position: position,
        child: CircleParticle(
          radius: 3.0,
          paint: Paint()..color = Colors.yellow,
        ),
      ),
    ),
  ),
);
```

### Particle Pool Pattern

```dart
class ParticlePool {
  final Queue<ParticleSystemComponent> _pool = Queue();

  ParticleSystemComponent obtain() {
    return _pool.isNotEmpty
        ? _pool.removeFirst()
        : ParticleSystemComponent();
  }

  void release(ParticleSystemComponent p) {
    p.remove();
    _pool.add(p);
  }
}
```

---

## Screen Shake

```dart
// Via CameraComponent viewfinder
camera.viewfinder.moveBy(Vector2(5, 0));
await Future.delayed(Duration(milliseconds: 50));
camera.viewfinder.moveBy(Vector2(-5, 0));
// ... repeat for shake pattern

// Better: use ShakeEffect
add(ShakeEffect(
  strength: Vector2(10, 10),
  duration: 0.3,
  frequency: 15,  // oscillations per second
));
```

---

## Anti-Patterns

| Anti-Pattern | Why |
|---|---|
| Creating SpriteAnimation in update() | Allocation per frame, GC thrashing |
| Nested callbacks for animation chains | Unreadable, hard to cancel mid-chain |
| Moving camera target instead of viewfinder | Breaks parallax, causes coordinate drift |
| Particles as individual Components | Thousands of entities — use SpriteBatch or ParticleSystemComponent |
| Infinite effects without removal | Memory leak, stale animations |
| OpacityEffect on component without HasPaint | Silently fails no-op |
| Modifying component position in update while effect is active | Fight between effect and manual control |

---

## Performance

- SpriteAnimation: cache all animation instances, they're lightweight (just frame indices + timings)
- Effects: each effect adds ~0.01ms overhead. 50 concurrent effects is fine
- Particles: keep under 200 active particles. Use SpriteBatch for >500
- Screen shake: limit to 0.3s max, frequency under 20Hz
- AnimationGroup: nesting beyond 3 levels is a code smell, not a perf issue
- Profile with `FpsCounterComponent` to measure animation overhead

---

## Checklist

- [ ] All SpriteAnimations cached and reused
- [ ] One-shot effects set `removeOnFinish = true`
- [ ] Effects removed when component is removed (override onRemove)
- [ ] AnimationGroup used for multi-step sequences
- [ ] Particles pooled for reuse
- [ ] Screen shake applied to viewfinder, not individual entities
- [ ] OpacityEffect components have HasPaint mixin
- [ ] No manual position/scale/angle writes while effects are active
- [ ] EffectController curves applied (avoid linear for natural feel)
- [ ] FpsCounterComponent confirms 60fps during heavy effects

---

## Prompt Hints

When implementing character animation:
- Use `SpriteAnimationComponent` for walk/attack/idle cycles
- Switch animations by reassigning `animation` property
- Use `AnimationTicker` for frame-synced hit detection

When implementing UI animations:
- Use tween effects (MoveEffect, ScaleEffect) on HUD components
- SequentialGroup for multi-step UI transitions (slide in → fade)

When implementing hit feedback:
- Short screen shake (0.15s, 10px, 15Hz)
- Flash effect: OpacityEffect flicker (opacity: 1→0.3→1, 0.1s)
- Damage number: MoveEffect upward + OpacityEffect.fadeOut, removeOnFinish

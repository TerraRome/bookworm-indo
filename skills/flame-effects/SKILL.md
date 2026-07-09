# flame-effects

**Version:** 1.0.0
**Category:** Visual Effects
**Tags:** `tween` `glow` `flash` `damage-numbers` `floating-text` `screen-transitions` `visual-feedback`
**Trigger Keywords:** Damage numbers, Floating text, Screen flash, Glow effect, Screen transition, Visual feedback, Hit effect, Tween animation
**Related Skills:** flame-animation, flame-rendering, flame-performance, flame-camera, ui-game

---

## Purpose

Covers visual feedback effects in Flame: damage numbers, floating text, screen flash, glow/shine, screen transitions (fade, wipe), and all forms of hit/pickup/level-up visual feedback.

**Load this skill when:** implementing damage numbers, floating combat text, screen flash on hit, glow effects, screen transition animations, or any visual feedback component.

**Do NOT load when:** implementing sprite animation loops, camera shake, or audio feedback.

---

## Learning Objectives

- Damage number components with floating animation
- Floating text (heal numbers, status messages, XP gain)
- Screen flash/hit feedback
- Glow and shine effects
- Screen transitions (fade in/out, wipe, circle reveal)
- Visual feedback catalog: hit, crit, dodge, block, heal, level up
- Effect composition patterns

---

## Best Practices

- Every gameplay action needs at least one visual feedback effect — no silent state changes
- Damage numbers: float upward + fade out over 0.8-1.2s
- Crit damage: larger font, yellow/orange color, slight scale bounce
- Heal numbers: green, float upward, slightly larger than damage
- Screen flash: 0.1s full-screen overlay, 50% opacity red for hits, white for heals
- All effects must be pooled or have `removeOnFinish = true` to prevent memory leaks
- Effects layer on highest priority to render above all game entities
- Never block gameplay for an effect — effects are visual-only, game state advances regardless

---

## Architecture

```
game/
    components/
        effects/
            damage_number_component.dart
            floating_text_component.dart
            screen_flash_component.dart
            glow_component.dart
            screen_transition_component.dart
    systems/
        effect_system.dart          ← manages effect lifetimes, pooling
        feedback_service.dart       ← API: showDamage, showHeal, flash, etc.
```

### Effect Priority

```
Priority: 100 = HUD overlay
Priority: 50  = Screen effects (flash, transition)
Priority: 40  = Damage numbers, floating text
Priority: 30  = Glow, shine
Priority: 10  = Game entities
```

---

## Damage Numbers

```dart
class DamageNumberComponent extends TextComponent {
  final Vector2 _startPosition;
  double _lifetime = 0;

  DamageNumberComponent({
    required String text,
    required Vector2 position,
    this.isCrit = false,
    Color color = Colors.white,
  }) : _startPosition = position.clone(),
       super(
         text: text,
         textRenderer: TextPaint(
           style: TextStyle(
             fontSize: isCrit ? 28 : 20,
             color: color,
             fontWeight: FontWeight.bold,
           ),
         ),
         anchor: Anchor.center,
       ) {
    position = position;
    priority = 40;
  }

  @override
  void update(double dt) {
    _lifetime += dt;
    if (_lifetime > 1.2) {
      removeFromParent();
      return;
    }
    // Float up
    y = _startPosition.y - (_lifetime * 60);
    // Fade out
    opacity = 1.0 - (_lifetime / 1.2);
  }
}
```

### Factory

```dart
class DamageNumberFactory {
  static void showDamage(Component parent, Vector2 position, int damage, {bool isCrit = false}) {
    parent.add(DamageNumberComponent(
      text: damage.toString(),
      position: position,
      isCrit: isCrit,
      color: isCrit ? Colors.orange : Colors.white,
    ));
  }

  static void showHeal(Component parent, Vector2 position, int amount) {
    parent.add(DamageNumberComponent(
      text: '+$amount',
      position: position,
      color: Colors.green,
    ));
  }

  static void showMiss(Component parent, Vector2 position) {
    parent.add(FloatingTextComponent(
      text: 'MISS',
      position: position,
      color: Colors.grey,
      fontSize: 18,
    ));
  }
}
```

---

## Screen Flash

```dart
class ScreenFlashComponent extends Component {
  final Color _color;
  double _opacity;
  double _lifetime = 0;

  ScreenFlashComponent({Color color = Colors.red, double opacity = 0.5})
      : _color = color,
        _opacity = opacity {
    priority = 50;
  }

  @override
  void render(Canvas canvas) {
    super.render(canvas);
    canvas.drawRect(
      Rect.fromLTWH(0, 0, size.x, size.y),
      Paint()..color = _color.withValues(alpha: _opacity),
    );
  }

  @override
  void update(double dt) {
    _lifetime += dt;
    _opacity = 0.5 * (1 - _lifetime / 0.15);
    if (_lifetime > 0.15) removeFromParent();
  }
}
```

---

## Screen Transitions

```dart
class ScreenTransitionComponent extends Component {
  final TransitionType type;
  final VoidCallback onComplete;
  double _progress = 0;
  final double _duration;

  ScreenTransitionComponent({
    required this.type,
    required this.onComplete,
    double duration = 0.5,
  }) : _duration = duration {
    priority = 100;
  }

  @override
  void update(double dt) {
    _progress += dt / _duration;
    if (_progress >= 1) {
      onComplete();
      removeFromParent();
    }
  }

  @override
  void render(Canvas canvas) {
    final t = type == TransitionType.fadeIn
        ? _progress
        : 1 - _progress;

    canvas.drawRect(
      Rect.fromLTWH(0, 0, size.x, size.y),
      Paint()..color = Colors.black.withValues(alpha: t),
    );
  }
}

enum TransitionType { fadeIn, fadeOut }
```

---

## Glow Effect

```dart
class GlowComponent extends Component {
  final Sprite _sprite;
  double _pulse;

  GlowComponent({required Sprite sprite}) : _sprite = sprite {
    priority = 30;
  }

  @override
  void update(double dt) {
    _pulse = (sin(_elapsed * 3) + 1) / 2;  // 0..1 oscillation
  }

  @override
  void render(Canvas canvas) {
    canvas.save();
    canvas.translate(x, y);
    final glowPaint = Paint()
      ..color = Colors.yellow.withValues(alpha: 0.3 * _pulse)
      ..maskFilter = const MaskFilter.blur(BlurStyle.normal, 12);
    _sprite.render(canvas, size: size * 1.15, overridePaint: glowPaint);
    canvas.restore();
  }
}
```

---

## Visual Feedback Catalog

| Event | Effect | Duration | Color | Priority |
|---|---|---|---|---|
| Normal hit | Damage number float | 1.0s | White | 40 |
| Critical hit | Damage number + bounce + screen flash | 1.2s | Orange | 40 |
| Heal | Green number float | 1.0s | Green | 40 |
| Miss | "MISS" text | 0.8s | Grey | 40 |
| Dodge | "DODGE" text | 0.8s | Blue | 40 |
| Block | "BLOCK" text + spark | 0.8s | Silver | 40 |
| Level up | Screen flash + scale text | 2.0s | Gold | 50 |
| Enemy death | Screen shake + flash | 0.5s | Red | 50 |
| Item pickup | Float text + glow | 1.0s | Yellow | 40 |

---

## Anti-Patterns

| Anti-Pattern | Why |
|---|---|
| Effects that modify game state | Effects are visual only — they should never impact damage calculation |
| Infinite lifetime effects | Memory leak — always set removeOnFinish or lifetime cap |
| Effects without priority | Render order undefined, numbers may appear behind entities |
| Creating TextPaint per damage number | Allocate once, reuse globally — GC pressure |
| Blocking game loop for transition animation | Game state advances under transition — animation is cosmetic |
| Manual effect cleanup in parent's update | Fragile — effects should self-remove on completion |

---

## Performance

- Damage numbers: max 8 visible simultaneously. Pool text components if exceeding
- Screen flash: single DrawRect per component, negligible cost
- Glow: MaskFilter.blur is GPU-intensive — limit to 1-2 glow effects at a time
- Screen transitions: single DrawRect per frame, negligible
- Text: TextPainter layout is expensive — reuse across identical text
- 10 concurrent effects = ~0.5ms overhead. Keep under 20 for 60fps
- Profile with FpsCounterComponent during heavy combat (many damage numbers)

---

## Checklist

- [ ] Every gameplay action has visual feedback
- [ ] Damage numbers float upward and fade out
- [ ] Crit has distinct visual (color, size, screen flash)
- [ ] All effects set `removeOnFinish = true` or have lifetime cap
- [ ] Effects have correct priority (above entities, below HUD)
- [ ] TextPaint cached, not created per effect
- [ ] Screen flash duration < 0.2s (brief, punchy)
- [ ] Screen transitions are cosmetic (game state advances)
- [ ] Glow effects limited to 2 concurrent
- [ ] Pooling used for frequently spawned effects (damage numbers)

---

## Prompt Hints

When showing damage:
- Use `DamageNumberFactory.showDamage()` at enemy position
- Crit: pass `isCrit: true` for orange color + larger font
- Call from `BlocListener` when battle state updates

When showing heals:
- Use `DamageNumberFactory.showHeal()` at player position
- Green color, "+" prefix

When transitioning between scenes:
- `ScreenTransitionComponent` with fadeOut (0.3s), then scene swap, then fadeIn (0.3s)
- Call `onComplete` callback to trigger scene change

When creating custom effects:
- Extend `Component`, override `update()` for animation, `render()` for visuals
- Always set `priority` to ensure correct draw order
- Include `removeOnFinish` or lifetime logic to prevent leaks

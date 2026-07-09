# flame-input

**Version:** 1.0.0
**Category:** Input
**Tags:** `tap` `drag` `keyboard` `mouse` `hover` `joystick` `gesture` `gamepad` `input-events`
**Trigger Keywords:** Tap handling, Drag detection, Keyboard input, Mouse events, Joystick component, Gesture recognition, Gamepad support
**Related Skills:** flame-core, flame-collision, flame-performance

---

## Purpose

Covers all input handling in Flame: tap/drag on components, keyboard shortcuts, mouse hover, joystick for mobile, gamepad support, and gesture recognition for the word puzzle board.

**Load this skill when:** implementing any user interaction with the game canvas — tile tapping, drag-to-select, keyboard controls, virtual joystick, or gamepad support.

**Do NOT load when:** handling Flutter widget input (buttons, text fields), collision detection, or input-agnostic game logic.

---

## Learning Objectives

- TapCallbacks and DragCallbacks mixins
- Keyboard events via KeyboardHandler
- Mouse hover detection
- JoystickComponent for mobile controls
- Gamepad support
- Gesture recognition for word selection
- Input event propagation and consumption
- Multi-touch handling

---

## Best Practices

- Use mixins (`TapCallbacks`, `DragCallbacks`) on components — never subscribe to input from outside the component tree
- Consume events to prevent propagation through overlapping components
- Keyboard: use `KeyboardHandler` mixin on a dedicated input component, not scattered across entities
- Drag: use `DragCallbacks` for word selection (tap tiles in sequence) — not individual taps
- Debounce rapid taps (max 10/s) to prevent accidental double-submissions
- Joystick: always provide visual feedback for touch position
- Gamepad: treat as optional enhancement, never required for core gameplay

---

## Architecture

```
Input Flow:
    Physical Input (touch/keyboard/gamepad)
        ↓
    FlameGame.handleInput()
        ↓
    Component Tree (propagation via Hitbox)
        ↓
    Individual Component Callbacks
        ↓
    Game Service / Bloc (processed input)
```

### Clean Architecture Position

Input handling is presentation-layer only. Converted input (e.g., "tile (2,3) tapped") is dispatched as Bloc events. Game logic never touches raw input.

```
presentation/
    game/
        components/
            TileComponent.dart     ← TapCallbacks, dispatches to Bloc
            WordBarComponent.dart  ← TapCallbacks for deselect
            BoardComponent.dart    ← DragCallbacks for word selection
        systems/
            InputSystem.dart       ← Keyboard shortcuts, aggregates input
```

---

## Tap Handling

```dart
class TileComponent extends PositionComponent with TapCallbacks {
  final void Function(TileComponent) onTap;

  @override
  void onTapUp(TapUpEvent event) {
    onTap(this);
  }
}
```

### Consuming Events

```dart
// Prevent tap from propagating to parent/background
@override
bool onTapUp(TapUpEvent event) {
  // Handle and consume
  return true;  // event consumed
}
```

---

## Drag Handling (Word Selection)

```dart
class BoardComponent extends PositionComponent with DragCallbacks {
  final Set<TileComponent> _selected = {};

  @override
  void onDragStart(DragStartEvent event) {
    final tile = _tileAt(event.canvasPosition);
    if (tile != null) _selected.add(tile);
  }

  @override
  void onDragUpdate(DragUpdateEvent event) {
    final tile = _tileAt(event.canvasPosition);
    if (tile != null && !_selected.contains(tile) && _isAdjacent(tile)) {
      _selected.add(tile);
    }
  }

  @override
  void onDragEnd(DragEndEvent event) {
    _submitWord();
  }
}
```

---

## Keyboard Input

```dart
class GameKeyboardHandler extends Component with KeyboardHandler {
  @override
  bool onKeyEvent(KeyEvent event, Set<LogicalKeyboardKey> keysPressed) {
    if (event is KeyDownEvent) {
      switch (event.logicalKey) {
        case LogicalKeyboardKey.enter:
          _submitWord();
          return true;
        case LogicalKeyboardKey.backspace:
          _undoLastTile();
          return true;
        case LogicalKeyboardKey.escape:
          _pauseGame();
          return true;
      }
    }
    return false;
  }
}
```

---

## Joystick (Mobile)

```dart
final joystick = JoystickComponent(
  knob: JoystickKnob(),
  background: JoystickBackground(),
  size: 150,
);

add(joystick);

// Movement polling in update
if (joystick.direction != JoystickDirection.idle) {
  player.velocity = joystick.velocity * moveSpeed;
}
```

---

## Gamepad

```dart
class GamepadHandler extends Component {
  @override
  void onLoad() {
    final gamepad = Hardware.instance.gamepads.first;
    gamepad.onButtonEvent.listen((event) {
      if (event.pressed && event.button == GamepadButton.a) {
        _submitWord();
      }
    });
  }
}
```

---

## Input Event Flow

```
User touches screen
    → HitboxDetection
        → Component.hitbox.containsPoint?
            → TapCallbacks.onTapUp
                → returns bool (consumed?)
```

| Event | Mixin | Callback |
|---|---|---|
| Tap | TapCallbacks | onTapUp, onTapDown, onTapCancel |
| Drag | DragCallbacks | onDragStart, onDragUpdate, onDragEnd, onDragCancel |
| Long press | TapCallbacks | onLongPress |
| Keyboard | KeyboardHandler | onKeyEvent |
| Mouse move | HoverCallbacks | onHoverEnter, onHoverLeave, onHoverMove |
| Mouse scroll | ScrollCallbacks | onScroll |
| Gamepad | GamepadHandler | onButtonEvent |

---

## Anti-Patterns

| Anti-Pattern | Why |
|---|---|
| Global input listener bypassing component tree | Breaks hit-testing, makes UI state unpredictable |
| Tap handling without hitbox | Events won't trigger — component needs a hitbox |
| Drag without start/end validation | Selection state leaks across gestures |
| Keyboard shortcuts in every component | Hard to maintain, conflicting keys — centralize in one handler |
| Gamepad as primary input | Mobile-first game: gamepad is secondary |
| No debounce on submit button | Double-submission of words |

---

## Performance

- Input events fire at display refresh rate (60Hz). Per-callback budget: < 0.5ms
- Hitbox detection is O(n) for hitboxes in the tree. Keep hitbox count under 200
- Drag events: batch position updates if game logic doesn't need every frame
- Keyboard: `keysPressed` set is updated automatically — no manual tracking needed
- Multi-touch: Flame handles up to 10 simultaneous pointers
- No allocations in input callbacks (triggers GC on mobile)

---

## Checklist

- [ ] All interactive components have hitboxes
- [ ] TapCallbacks/DragCallbacks return true when event consumed
- [ ] Keyboard input centralized in single handler component
- [ ] Drag events validated (start → adjacent tiles only)
- [ ] Submit debounced (prevent double-submit)
- [ ] Gamepad treated as optional enhancement
- [ ] No input logic leaks into game services/repositories
- [ ] Multi-touch doesn't conflict with word selection
- [ ] Joystick has visual feedback
- [ ] Input callbacks do not allocate memory

---

## Prompt Hints

When implementing tile selection:
- Use DragCallbacks on the board component
- Track selected tiles in a Set, validate adjacency on each drag update
- On drag end, submit the word

When implementing word bar (selected word display):
- Use TapCallbacks on each letter in the word bar
- Tapping a letter deselects it and all letters after it

When implementing keyboard shortcuts:
- Create a single KeyboardHandler component added to the game root
- Map keys: Enter=submit, Backspace=undo, Escape=pause

When implementing mobile controls:
- JoystickComponent for movement in exploration scenes
- TapCallbacks for tile selection in battle scenes

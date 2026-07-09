# ui-game

**Version:** 1.0.0
**Category:** UI/UX
**Tags:** `hud` `hp-bar` `inventory` `tooltip` `pause` `popup` `dialog` `responsive-ui` `animation` `accessibility`
**Trigger Keywords:** Game HUD, Health bar, Inventory screen, Tooltip system, Pause menu, Popup dialog, Responsive game UI, UI animation, Accessibility in games
**Related Skills:** flame-core, flame-rendering, flame-animation, flame-effects, flame-architecture

---

## Purpose

Covers game UI design and implementation: HUD overlay over the game canvas, HP bars, inventory screens, tooltip system, pause menu, popup dialogs, responsive layout, and accessibility.

**Load this skill when:** implementing HUD, inventory UI, pause menu, tooltips, dialog boxes, or any player-facing interface.

**Do NOT load when:** working on game engine, combat logic, or audio.

---

## Architecture

```
lib/
├── core/
│   └── theme/
│       └── app_theme.dart          ← Game typography, colors, spacing
│
├── features/
│   ├── battle/
│   │   └── presentation/
│   │       ├── pages/
│   │       │   └── battle_page.dart    ← GameWidget + HUD overlay
│   │       ├── widgets/
│   │       │   ├── hud/
│   │       │   │   ├── hp_bar.dart
│   │       │   │   ├── combo_display.dart
│   │       │   │   ├── word_bar.dart
│   │       │   │   └── submit_button.dart
│   │       │   ├── game_overlay/
│   │       │   │   ├── tooltip_widget.dart
│   │       │   │   ├── pause_menu.dart
│   │       │   │   └── result_dialog.dart
│   │       │   └── inventory/
│   │       │       ├── inventory_sheet.dart
│   │       │       └── item_slot.dart
│   │       └── bloc/
│   │           └── battle_bloc.dart
```

### GameWidget + HUD Pattern

```
BattlePage (Flutter widget tree)
├── Stack
│   ├── GameWidget (game canvas)
│   └── Positioned HUD (Flutter widgets on top)
│       ├── TopBar (HP bars, turn counter)
│       ├── Center (word bar)
│       └── Bottom (skill buttons, submit)
```

Widget overlay is preferred over Flame's overlayBuilderMap for full widget flexibility.

---

## HUD Components

### HP Bar

```dart
class HpBar extends StatelessWidget {
  final int currentHp;
  final int maxHp;
  final Color barColor;
  final double height;

  const HpBar({
    required this.currentHp,
    required this.maxHp,
    this.barColor = Colors.red,
    this.height = 16,
  });

  @override
  Widget build(BuildContext context) {
    final fraction = maxHp > 0 ? currentHp / maxHp : 0.0;
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Text('$currentHp / $maxHp',
          style: TextStyle(fontSize: 12, color: Colors.white, fontWeight: FontWeight.bold),
        ),
        const SizedBox(height: 2),
        ClipRRect(
          borderRadius: BorderRadius.circular(height / 2),
          child: TweenAnimationBuilder<double>(
            tween: Tween(begin: 0, end: fraction),
            duration: const Duration(milliseconds: 300),
            curve: Curves.easeOut,
            builder: (ctx, value, _) => Container(
              height: height,
              width: 200 * value.clamp(0, 1),
              decoration: BoxDecoration(
                color: barColor,
                borderRadius: BorderRadius.circular(height / 2),
              ),
            ),
          ),
        ),
      ],
    );
  }
}
```

### Combo Display

```dart
class ComboDisplay extends StatelessWidget {
  final int combo;
  final double multiplier;

  const ComboDisplay({required this.combo, required this.multiplier});

  @override
  Widget build(BuildContext context) {
    if (combo == 0) return const SizedBox.shrink();
    return AnimatedScale(
      scale: combo > 0 ? 1.0 : 0.5,
      duration: const Duration(milliseconds: 200),
      child: Container(
        padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
        decoration: BoxDecoration(
          color: Colors.orange.withValues(alpha: 0.9),
          borderRadius: BorderRadius.circular(16),
        ),
        child: Text(
          '${combo}x COMBO',
          style: TextStyle(
            fontSize: 18,
            fontWeight: FontWeight.bold,
            color: Colors.white,
          ),
        ),
      ),
    );
  }
}
```

---

## Tooltip System

```dart
class GameTooltip extends StatefulWidget {
  final Widget child;
  final String title;
  final String description;
  final Widget? icon;

  const GameTooltip({required this.child, required this.title, required this.description, this.icon});

  @override
  State<GameTooltip> createState() => _GameTooltipState();
}

class _GameTooltipState extends State<GameTooltip> {
  final _overlay = OverlayEntry(builder: (ctx) => _TooltipOverlay());

  @override
  Widget build(BuildContext context) {
    return GestureDetector(
      onTap: () => Overlay.of(context).insert(_overlay),
      onLongPress: () => Overlay.of(context).insert(_overlay),
      child: widget.child,
    );
  }
}
```

---

## Pause Menu

```dart
class PauseMenu extends StatelessWidget {
  final VoidCallback onResume;
  final VoidCallback onSave;
  final VoidCallback onQuit;

  @override
  Widget build(BuildContext context) {
    return Container(
      color: Colors.black54,
      child: Center(
        child: Card(
          child: Padding(
            padding: const EdgeInsets.all(32),
            child: Column(
              mainAxisSize: MainAxisSize.min,
              children: [
                Text('PAUSED', style: Theme.of(context).textTheme.headlineMedium),
                const SizedBox(height: 24),
                _MenuButton(label: 'Resume', onTap: onResume),
                _MenuButton(label: 'Save & Exit', onTap: onSave),
                _MenuButton(label: 'Quit', onTap: onQuit),
              ],
            ),
          ),
        ),
      ),
    );
  }
}
```

---

## Result Dialog

```dart
class BattleResultDialog extends StatelessWidget {
  final BattleResult result;

  @override
  Widget build(BuildContext context) {
    return result.when(
      victory: (turns, maxCombo, damage, words, history, rewards) => AlertDialog(
        title: Text('VICTORY!', style: TextStyle(color: Colors.green)),
        content: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            Text('Turns: $turns'),
            Text('Max Combo: ${maxCombo}x'),
            Text('Total Damage: $damage'),
            Text('Words Formed: $words'),
            if (rewards.isNotEmpty) ...[
              const Divider(),
              Text('Rewards:', style: TextStyle(fontWeight: FontWeight.bold)),
              ...rewards.map((r) => Text(r)),
            ],
          ],
        ),
        actions: [
          TextButton(onPressed: () => Navigator.pop(context), child: Text('Continue')),
        ],
      ),
      defeat: (...) => AlertDialog(...),
      fled: () => AlertDialog(...),
    );
  }
}
```

---

## Responsive Layout

```dart
class BattleLayout extends StatelessWidget {
  @override
  Widget build(BuildContext context) {
    final screenSize = MediaQuery.of(context).size;
    final isLandscape = screenSize.width > screenSize.height;
    final isTablet = screenSize.width > 600;

    return Stack(
      children: [
        GameWidget(game: WordboundGame()),
        if (isLandscape)
          _buildLandscapeHUD(context)
        else
          _buildPortraitHUD(context),
      ],
    );
  }

  Widget _buildPortraitHUD(BuildContext context) {
    return Column(
      children: [
        // Top: HP bars
        _buildTopBar(),
        // Center: word bar
        Expanded(child: Center(child: _buildWordBar())),
        // Bottom: submit button + skills
        _buildBottomBar(),
      ],
    );
  }

  Widget _buildLandscapeHUD(BuildContext context) {
    return Row(
      children: [
        // Left: game grid
        Expanded(flex: 2, child: SizedBox()),
        // Right: HUD panel
        Expanded(
          flex: 1,
          child: Column(children: [_buildTopBar(), _buildWordBar(), _buildBottomBar()]),
        ),
      ],
    );
  }
}
```

---

## Accessibility

```dart
class AccessibleButton extends StatelessWidget {
  final String label;
  final VoidCallback onTap;
  final IconData? icon;

  // Minimum 44x44 tap target
  @override
  Widget build(BuildContext context) {
    return Semantics(
      button: true,
      label: label,
      child: SizedBox(
        width: 44,
        height: 44,
        child: Material(
          color: Colors.transparent,
          child: InkWell(
            onTap: onTap,
            child: icon != null ? Icon(icon) : Text(label),
          ),
        ),
      ),
    );
  }
}
```

### Accessibility Checklist

- [ ] All interactive elements ≥ 44x44 tap target
- [ ] Color contrast ≥ 4.5:1 for text
- [ ] Semantics labels on all buttons
- [ ] Text scalable with system font size
- [ ] No information conveyed by color alone
- [ ] Touch targets have visual feedback (InkWell)
- [ ] Animations respect `reduceMotion` setting

---

## Anti-Patterns

| Anti-Pattern | Why |
|---|---|
| Widgets inside Game overlayBuilderMap for complex UI | Can't use Scaffold, Navigator, or complex layout — use Flutter Stack |
| HP bar without animation | Can't see damage taken — use TweenAnimationBuilder |
| Tooltips on small targets | Frustrating on mobile — minimum 44px touch target |
| Fixed-position UI without layout adaptation | Breaks on tablets, landscape — responsive layout |
| No pause menu on app lifecycle | Players lose progress if interrupted |
| HUD elements with RenderBox in game loop | Expensive — use Flutter widgets for UI |

---

## Checklist

- [ ] HUD uses Flutter widgets via Stack (not game canvas)
- [ ] HP bars animated with TweenAnimationBuilder
- [ ] Combo display animated (AnimatedScale/AnimatedOpacity)
- [ ] Tooltip system exists (long-press + tap)
- [ ] Pause menu accessible via button + system back
- [ ] Battle result dialog shows full statistics
- [ ] Layout adapts to portrait/landscape/tablet
- [ ] All touch targets ≥ 44x44
- [ ] Animations respect reduceMotion
- [ ] Semantics labels on all interactive elements

---

## Prompt Hints

When building HUD:
- Use `Stack` with `GameWidget` + positioned Flutter widgets
- Never render HUD elements as game Components unless they interact with the game world
- HP bars should animate smoothly: 300ms ease-out

When building inventory:
- Use Draggable/DragTarget for equipment slots
- Bottom sheet or full page overlay
- Tooltip on each item showing stats and description

When building pause menu:
- Overlay with semi-transparent background
- Resume → dismiss overlay, Save → persist, Quit → navigate to title
- Handle Android back button → show pause

When building dialogs:
- Use AlertDialog wrapped in stateful result handling
- BattleResult.dialog() factory constructor
- "Continue" button navigates to next scene

When handling responsiveness:
- Check MediaQuery for orientation and screen size
- Portrait: vertical layout, HUD top/bottom
- Landscape: horizontal layout, HUD as side panel
- Tablet: larger spacing, more visible info

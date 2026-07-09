# asset-pipeline

**Version:** 1.0.0
**Category:** Assets
**Tags:** `asset-organization` `sprite-atlas` `compression` `naming` `localization` `fonts` `audio-pipeline` `versioning`
**Trigger Keywords:** Asset organization, Sprite atlas, Image compression, File naming conventions, Localization, Game fonts, Audio asset pipeline, Asset versioning
**Related Skills:** flame-rendering, flame-animation, flame-audio, flame-performance

---

## Purpose

Covers the complete asset pipeline for a Flutter + Flame game: asset organization, sprite atlasing, compression strategies, naming conventions, localization setup, font integration, audio pipeline, and versioning.

**Load this skill when:** setting up assets directory, creating sprite atlases, configuring flutter_gen, setting up localization, integrating fonts, or managing asset versions.

**Do NOT load when:** implementing gameplay logic, UI, or audio playback.

---

## Asset Directory Structure

```
assets/
├── images/
│   ├── ui/
│   │   ├── buttons/
│   │   │   ├── btn_attack.png
│   │   │   ├── btn_attack_highlight.png
│   │   │   └── btn_attack_disabled.png
│   │   ├── icons/
│   │   │   ├── icon_health.png
│   │   │   ├── icon_mana.png
│   │   │   ├── icon_combo.png
│   │   │   └── icon_settings.png
│   │   ├── frames/
│   │   │   ├── frame_portrait.png
│   │   │   └── frame_item_slot.png
│   │   └── hud/
│   │       ├── hud_hp_bar_bg.png
│   │       ├── hud_hp_bar_fill.png
│   │       ├── hud_exp_bar_bg.png
│   │       └── hud_exp_bar_fill.png
│   ├── tiles/
│   │   ├── tile_letter_common.png
│   │   ├── tile_letter_uncommon.png
│   │   ├── tile_letter_rare.png
│   │   ├── tile_letter_epic.png
│   │   ├── tile_letter_legendary.png
│   │   ├── tile_bonus_2x.png
│   │   └── tile_bonus_3x.png
│   ├── characters/
│   │   ├── player/
│   │   │   ├── player_idle.png
│   │   │   ├── player_attack.png
│   │   │   └── player_hurt.png
│   │   └── enemies/
│   │       ├── enemy_goblin_idle.png
│   │       ├── enemy_goblin_attack.png
│   │       ├── enemy_slime_idle.png
│   │       └── enemy_slime_attack.png
│   ├── effects/
│   │   ├── effect_hit_spark.png
│   │   ├── effect_crit_flash.png
│   │   ├── effect_heal_glow.png
│   │   ├── effect_explosion.png
│   │   └── effect_shield.png
│   └── backgrounds/
│       ├── bg_battle_forest.png
│       ├── bg_battle_cave.png
│       └── bg_battle_castle.png
├── audio/
│   ├── bgm/
│   │   ├── bgm_title.ogg
│   │   ├── bgm_battle.ogg
│   │   └── bgm_victory.ogg
│   ├── sfx/
│   │   ├── sfx_tile_tap.ogg
│   │   ├── sfx_tile_select.ogg
│   │   ├── sfx_word_submit.ogg
│   │   ├── sfx_hit.ogg
│   │   ├── sfx_crit.ogg
│   │   ├── sfx_heal.ogg
│   │   ├── sfx_button.ogg
│   │   ├── sfx_level_up.ogg
│   │   └── sfx_victory.ogg
│   └── ui/
│       ├── ui_click.ogg
│       ├── ui_hover.ogg
│       ├── ui_open.ogg
│       └── ui_close.ogg
├── dictionaries/
│   ├── id_ID.json
│   └── en_US.json
├── fonts/
│   ├── MagicFont-Regular.ttf
│   ├── MagicFont-Bold.ttf
│   └── NotoSans-Regular.ttf       ← fallback for missing characters
└── localizations/
    ├── en.json
    └── id.json
```

---

## Naming Conventions

| Asset Type | Pattern | Example |
|---|---|---|
| UI elements | `{type}_{name}.png` | `btn_attack.png` |
| Icons | `icon_{name}.png` | `icon_health.png` |
| Tiles | `tile_{variant}.png` | `tile_letter_rare.png` |
| Characters | `{char}_{state}.png` | `player_idle.png` |
| Effects | `effect_{name}.png` | `effect_hit_spark.png` |
| Backgrounds | `bg_{scene}_{variant}.png` | `bg_battle_forest.png` |
| BGM | `bgm_{scene}.ogg` | `bgm_battle.ogg` |
| SFX | `sfx_{action}.ogg` | `sfx_tile_tap.ogg` |
| UI audio | `ui_{action}.ogg` | `ui_click.ogg` |
| Dictionary | `{lang}.json` | `id_ID.json` |

### Rules

- Lowercase only
- Underscore separators
- Type prefix for grouping
- No spaces or special characters
- Consistent suffixes for states/variants

---

## Sprite Atlas

### When to Atlas

| Use Case | Atlas? | Reason |
|---|---|---|
| Tile sprites (16 tiles, 1 state) | Yes | Single draw call for grid |
| UI buttons (5-10 buttons) | Yes | Faster load, fewer draw calls |
| Character animations (many frames) | Yes | Sheet-based animation |
| Backgrounds (1-2 per scene) | No | Large images, atlasing wastes memory |
| Effects (1-3 per effect) | Maybe | If >5 effects, combine into atlas |

### Atlas Configuration

```dart
// At generation time: use tools like TexturePacker or Aseprite
// Output: atlas.png + atlas.json (Flame SpriteSheet format)

// Usage
final atlas = await SpriteSheet.load(
  imagePath: 'images/atlas/tiles.png',
  dataPath: 'images/atlas/tiles.json',
);
final sprite = atlas.getSprite('tile_letter_common');
```

### TexturePacker Settings

- Format: JSON (Hash)
- Trim: None (don't trim tiles, consistent size)
- Extrude: 1px (prevent bleeding)
- Size: POT (power of two) — 512, 1024, 2048

---

## Compression Strategy

| Asset Type | Format | Compression | Notes |
|---|---|---|---|
| UI elements | PNG | lossless | Sharp edges needed |
| Character sprites | PNG | lossless | Transparency, sharp details |
| Backgrounds | JPEG | 85% quality | No transparency needed |
| Sprite atlas | PNG | lossless | Consistency |
| BGM | OGG Vorbis | ~128kbps | Good quality/size balance |
| SFX | OGG Vorbis | ~96kbps | Shorter, less detail needed |
| Dictionary | JSON | None → gzip bundle | Small file |

### Pixel Art Guidelines

- Use nearest-neighbor scaling (no blur)
- Export at exact game resolution (no downscaling)
- Consistent palette per scene
- Tile size: 64×64 or 80×80
- Character size: 64×64 (tile-aligned)

---

## flutter_gen Configuration

```yaml
# pubspec.yaml
flutter_gen:
  output: lib/core/assets/
  line_length: 120

  integrations:
    flutter_svg: false

  assets:
    enabled: true
    outputs:
      class_name: AppAssets

  fonts:
    enabled: true
    outputs:
      class_name: AppFonts
```

```dart
// Usage after generation
AppAssets.images.ui.icons.iconHealth;
AppAssets.images.tiles.tileLetterCommon;
AppAssets.audio.bgm.bgmBattle;
AppFonts.magicFontRegular;
```

---

## Audio Pipeline

### Asset Preparation

```bash
# Convert to OGG Vorbis
ffmpeg -i input.wav -c:a libvorbis -b:a 128k output.ogg

# Normalize volume
ffmpeg -i input.wav -af loudnorm=I=-16:LRA=11:TP=-1.5 output.ogg

# Trim silence
ffmpeg -i input.wav -af silenceremove=start=0:stop=1:window=0.1 output.ogg
```

### Audio Naming Convention

```
Type: bgm_/sfx_/ui_
Action: descriptive verb
Context: optional location/state
Format: .ogg
```

---

## Localization

```dart
// assets/localizations/en.json
{
  "game_title": "Wordbound",
  "battle_start": "Battle Start!",
  "damage_done": "{damage} damage!",
  "combo_display": "{streak}x Combo!",
  "word_too_short": "Word too short",
  "word_not_found": "Not in dictionary",
  "victory": "Victory!",
  "defeat": "Defeated"
}
```

```dart
class GameLocalization {
  final Map<String, dynamic> _strings;
  final String _locale;

  String translate(String key, {Map<String, dynamic> params = const {}}) {
    var text = _strings[key] as String? ?? key;
    for (final entry in params.entries) {
      text = text.replaceAll('{${entry.key}}', entry.value.toString());
    }
    return text;
  }
}
```

---

## Font Integration

```yaml
# pubspec.yaml
flutter:
  fonts:
    - family: MagicFont
      fonts:
        - asset: assets/fonts/MagicFont-Regular.ttf
        - asset: assets/fonts/MagicFont-Bold.ttf
          weight: 700
```

```dart
// Usage
TextStyle(
  fontFamily: 'MagicFont',
  fontSize: 24,
  fontWeight: FontWeight.bold,
);
```

### Font Selection

| Use Case | Font | Weight |
|---|---|---|
| Game title | MagicFont-Bold | 700 |
| HUD text | MagicFont-Regular | 400 |
| Damage numbers | MagicFont-Bold | 700 |
| Body text | NotoSans-Regular | 400 |
| Button labels | MagicFont-Regular | 400 |

---

## Asset Versioning

```dart
class AssetManifest {
  static const int version = 3;  // increment on asset changes

  static Future<bool> needsUpdate() async {
    final stored = await _getStoredVersion();
    return stored < version;
  }

  /// Path format includes version for cache busting
  static String path(String asset) =>
      'assets/$asset?v=$version';
}
```

### Update Strategy

- Version assets by build number
- On update: download new assets, store version locally
- Fallback: bundled assets always present
- Remote assets should be cached via Isar or file system
- Audio and image assets downloadable in background

---

## Anti-Patterns

| Anti-Pattern | Why |
|---|---|
| Inconsistent naming | Can't find assets, duplicates — enforce convention |
| Individual sprites without atlas | Hundreds of draw calls — use atlas for performance |
| Uncompressed audio | Slow downloads, large app size — always compress to OGG |
| Missing fallback font | Characters missing on some devices — include Noto or similar |
| Loading all assets at startup | Slow launch, memory waste — lazy load per scene |
| Hardcoded asset paths | Breaks on rename — use flutter_gen generated accessors |
| No localizations | Game only works in one language — plan from day one |

---

## Checklist

- [ ] Asset directory structure follows conventions
- [ ] All assets named with prefix pattern: type_variant
- [ ] Sprite atlas created for grouped sprites (tiles, UI, characters)
- [ ] PNG for UI/sprites, JPEG for backgrounds, OGG for audio
- [ ] flutter_gen configured and generated
- [ ] Audio normalized, trimmed, compressed
- [ ] Localization JSON files for each language
- [ ] Font files included with fallback
- [ ] Asset versioning strategy documented
- [ ] Scene-based asset loading (no full preload)
- [ ] All assets registered in pubspec.yaml
- [ ] TexturePacker settings: POT, 1px extrude, no trim

---

## Prompt Hints

When adding new assets:
- Create file with correct naming convention
- Add path to pubspec.yaml assets section (or parent directory)
- Run `fluttergen` to update generated accessors
- Use `AppAssets.images...` accessor, never hardcode paths

When creating sprite atlases:
- Group by usage: tiles, UI, effects
- Use TexturePacker with JSON (Hash) output
- Load via SpriteSheet, add to asset cache
- Verify atlas in performance profiler (single draw call)

When preparing audio:
- Convert to OGG Vorbis at 128kbps (BGM) or 96kbps (SFX)
- Normalize loudness to -16 LUFS
- Trim leading/trailing silence
- Name with type prefix: bgm_/sfx_/ui_

When structuring dictionaries:
- Word lists as JSON arrays
- Lowercase only
- No duplicates
- Sorted alphabetically for diff-friendly version control

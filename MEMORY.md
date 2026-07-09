# MEMORY.md

> Project knowledge base for Wordbound — a word-based RPG built with Flutter + Flame.
> Auto-updated after each implementation session.

---

## 1. Project Overview

| Field | Value |
|---|---|
| Name | Wordbound |
| Type | Word-based RPG (mobile-first) |
| Inspiration | Bookworm Adventures |
| Stack | Flutter Stable, Flame Engine, flutter_bloc, get_it, injectable, Isar, freezed, go_router, audioplayers, dartz |
| Architecture | Clean Architecture + Feature-first |
| Target | iOS, Android, Web, Desktop |
| State | Early development — core word engine built, architecture skeleton in place |

### Design Philosophy

- SOLID, Clean Code, DRY, KISS
- Composition over inheritance
- Immutable models everywhere
- No business logic in widgets
- No database access from UI
- No repository implementation inside presentation
- Feature-first folder organization

---

## 2. Architecture Decisions (ADRs)

### ADR-001: Feature-first Architecture

**Context:** The game needs to scale for years with many features (battle, inventory, shop, quests, etc.).

**Decision:** Each feature owns its own `data/`, `domain/`, `presentation/` layers. No feature imports another feature's internals — only shared `core/` interfaces.

**Trade-off:** Slight duplication of some patterns across features vs. tight coupling of a flat structure. Worth it.

**Status:** Accepted.

### ADR-002: Trie over Word List

**Context:** Word validation must be near-instant for 50K+ Indonesian dictionary.

**Decision:** HashMap-based Trie with integer code units. O(L) lookup. ~3-5MB for Indonesian dictionary.

**Trade-off:** Higher memory usage than a sorted word list (~1MB) but O(L) vs O(log n). DAWG compression available later if memory becomes an issue.

**Status:** Implemented.

### ADR-003: Isar over SQLite/Hive

**Context:** Need fast local persistence with type safety, migration support, and complex query capability.

**Decision:** Isar. Provides reactive queries, embedded database, ACID transactions, and Dart-native code generation.

**Trade-off:** Newer ecosystem vs. Hive's maturity or SQLite's ubiquity. Acceptable for a new project.

**Status:** Listed in stack, not yet configured.

### ADR-004: Freezed for all Data Models

**Context:** Game state has many value objects that must be immutable, equatable, and serializable.

**Decision:** All domain models use freezed with immutable constructors, generated equality, copyWith, and JSON serialization where needed.

**Trade-off:** Code generation overhead (build_runner) vs. manual boilerplate. Worth it for correctness.

**Status:** Active. 9 domain models implemented.

### ADR-005: Weighted Letter Pool over Pure RNG

**Context:** Random letter generation must feel fair and avoid frustration streaks (all rare or all common).

**Decision:** Build a pool where each letter appears N times proportional to its rarity weight. Shuffle and draw from pool. Ensures distribution matches intended rarity ratios.

**Trade-off:** Deterministic by pool size (needs large enough pool for true randomness). Pool of 1000 letters is sufficient.

**Status:** Implemented.

### ADR-006: Game Components vs Widget HUD

**Context:** Game UI like HP bars, combo display, and word bar must be overlaid on the game canvas.

**Decision:** HUD uses Flutter widgets overlaid via Stack. Game canvas uses Flame's component system. Never mix: no Flutter widgets inside game components, no game logic inside HUD widgets.

**Trade-off:** Two rendering systems (Flutter + Canvas) vs. unified approach. Flutter widgets are more flexible for layout-rich UI.

**Status:** Pattern documented in skills/flame-architecture.

### ADR-007: Systems Pattern for Cross-Component Logic

**Context:** Combat, camera, and AI involve multiple components. Putting coordination logic in a single component creates coupling.

**Decision:** Systems are classes called from FlameGame.update() that iterate over component queries and orchestrate behavior. Components own their state; systems own inter-component logic.

**Trade-off:** Extra layer vs. God components. Worth it for testability.

**Status:** Pattern documented. Not yet implemented (no gameplay components exist).

---

## 3. Feature Registry

### Feature: Word Engine (v1.0.0 — COMPLETE)

**Path:** `lib/features/word_engine/`

**Files:**

| Layer | File | Responsibility |
|---|---|---|
| Domain | `letter_rarity.dart` | Enum: common/uncommon/rare/epic/legendary with damage, critModifier, weight |
| Domain | `letter.dart` | Freezed: character + rarity |
| Domain | `tile_bonus.dart` | Freezed: TileBonusType + multiplier |
| Domain | `tile.dart` | Freezed: id, row, col, letter, bonus |
| Domain | `formed_word.dart` | Freezed: selected tiles + computed word string |
| Domain | `damage_breakdown.dart` | Freezed: base → lengthBonus → tileApplied → comboApplied → isCrit → total |
| Domain | `word_validation_result.dart` | Freezed sealed: valid, notInDictionary, duplicate, tooShort |
| Domain | `word_result.dart` | Freezed: validation + damage + score + newCombo |
| Domain | `combo_state.dart` | Freezed: streak + maxStreak + computed multiplier |
| Interface | `word_engine.dart` | Abstract facade: validate, resolveTurn, generateLetters, getSuggestions |
| Interface | `dictionary_repository.dart` | Abstract: initialize, isWord, isPrefix |
| Engine | `trie_node.dart` | HashMap<int, TrieNode> children + bool isTerminal |
| Engine | `trie.dart` | insert, search (O(L)), isPrefix, getSuggestions |
| Engine | `letter_generator.dart` | Weighted pool generation per rarity distribution |
| Engine | `damage_calculator.dart` | Formula: base → length bonus → tile mult → combo mult → crit |
| Engine | `combo_tracker.dart` | Streak tracking, multiplier cap at 3.0x |
| Engine | `critical_hit_calculator.dart` | Base 5% + rarity modifiers + length bonus |
| Engine | `score_calculator.dart` | 1:1 damage to score |
| Engine | `word_validator.dart` | Length check → diction check → duplicate check |
| Engine | `word_history.dart` | Set-based per-battle word tracking |
| Engine | `turn_resolver.dart` | Orchestrates validate → record → calc → score |
| Engine | `word_engine_impl.dart` | Concrete WordEngine implementation |
| Engine | `word_engine_factory.dart` | Static factory for Indonesian configuration |
| Data | `local_dictionary_source.dart` | Loads JSON array from assets |
| Data | `dictionary_repository_impl.dart` | Wraps LocalDictionarySource + Trie |
| Use Case | `validate_word.dart` | Thin wrapper over WordEngine |
| Use Case | `resolve_turn.dart` | Thin wrapper over WordEngine |
| Use Case | `generate_letters.dart` | Thin wrapper over WordEngine |
| Use Case | `get_suggestions.dart` | Thin wrapper over WordEngine |

### Feature: Skills (v1.0.0 — COMPLETE)

**Path:** `skills/`

17 skill files, each with metadata, purpose, architecture, patterns, anti-patterns, performance, and checklists:

| Skill | Focus |
|---|---|
| flame-core | Game lifecycle, GameWidget, Component hierarchy, World/Camera, coordinate system |
| flame-rendering | Sprite, SpriteSheet, Canvas, Image cache, SpriteBatch, layering, blend modes |
| flame-animation | SpriteAnimation, tween effects, particles, screen shake |
| flame-input | Tap, drag, keyboard, joystick, gamepad, gesture recognition |
| flame-audio | BGM, SFX pooling, crossfade, volume management |
| flame-collision | Hitboxes, sensors, CollisionType, spatial partitioning |
| flame-camera | Viewport, follow, zoom, shake, parallax, coordinate conversion |
| flame-effects | Damage numbers, screen flash, glow, screen transitions, feedback catalog |
| flame-performance | Profiling, 60fps budget, object pooling, GC reduction, draw calls |
| flame-architecture | Feature-first folder structure, systems pattern, Bloc ↔ game communication |
| word-game-engine | Trie, dictionary, damage formula, combo, crit, letter generation |
| battle-system | State machine, status effects, skills, victory/defeat, turn orchestration |
| game-balance | EXP curves, loot tables, gold economy, difficulty scaling |
| ui-game | HUD, HP bar, tooltip, pause, result dialog, responsive layout, accessibility |
| asset-pipeline | Asset organization, sprite atlas, compression, naming, flutter_gen |
| save-system | Isar schemas, serialization, auto-save, migration, cloud sync prep |
| ai-gameplay | FSM, behavior trees, DDA, boss phases, target selection |

---

## 4. File Manifest (Complete)

```
lib/
├── main.dart                               (122L) — App entry point
│
└── features/word_engine/
    ├── domain/
    │   ├── models/
    │   │   ├── letter_rarity.dart           (16L)
    │   │   ├── letter.dart                  (9L)
    │   │   ├── tile_bonus.dart              (14L)
    │   │   ├── tile.dart                    (12L)
    │   │   ├── formed_word.dart             (14L)
    │   │   ├── damage_breakdown.dart        (10L)
    │   │   ├── word_validation_result.dart  (8L)
    │   │   ├── word_result.dart             (12L)
    │   │   └── combo_state.dart             (13L)
    │   └── interfaces/
    │       ├── word_engine.dart             (16L)
    │       └── dictionary_repository.dart   (7L)
    ├── engine/
    │   ├── trie_node.dart                   (4L)
    │   ├── trie.dart                        (45L)
    │   ├── letter_generator.dart            (52L)
    │   ├── damage_calculator.dart           (42L)
    │   ├── combo_tracker.dart               (24L)
    │   ├── critical_hit_calculator.dart     (26L)
    │   ├── score_calculator.dart            (9L)
    │   ├── word_validator.dart              (32L)
    │   ├── word_history.dart                (12L)
    │   ├── turn_resolver.dart               (55L)
    │   ├── word_engine_impl.dart            (85L)
    │   └── word_engine_factory.dart         (20L)
    ├── data/
    │   ├── datasources/
    │   │   └── local_dictionary_source.dart (10L)
    │   └── repositories/
    │       └── dictionary_repository_impl.dart (26L)
    └── use_cases/
        ├── validate_word.dart               (9L)
        ├── resolve_turn.dart                (9L)
        ├── generate_letters.dart            (9L)
        └── get_suggestions.dart             (9L)
```

**Total:** 28 source files + 13 generated (.freezed.dart, .g.dart)

---

## 5. Engine Specifications

### Damage Formula (v1.0)

```
baseDamage     = Σ(tile.letter.rarity.damage)
lengthBonus    = baseDamage × 0.20 × max(0, word.length - 3)
tileMultiplied = (baseDamage + lengthBonus) × tileBonusMultiplier
comboApplied   = tileMultiplied × comboMultiplier
finalDamage    = isCrit ? comboApplied × 2.0 : comboApplied
score          = finalDamage (1:1)
```

### Letter Rarity Table

| Rarity | Weight | Damage | Crit Mod | Letters |
|---|---|---|---|---|
| Common | 50% | 1 | 0% | A, D, E, I, K, M, N, O, R, S, T, U |
| Uncommon | 25% | 2 | +1% | B, C, G, L, P, Y |
| Rare | 15% | 4 | +2% | F, H, J, W |
| Epic | 8% | 7 | +2% | V, Z |
| Legendary | 2% | 12 | +2% | Q, X |

### Combo Curve

```
multiplier = min(1.0 + streak × 0.15, 3.0)
streak 0  → 1.0x
streak 3  → 1.45x
streak 6  → 1.9x
streak 10 → 2.5x
streak 14 → 3.0x (cap)
```

### Critical Hit Formula

```
chance = 5% (base)
       + Σ(tile.letter.rarity.critModifier)
       + max(0, word.length - 4) × 1.0%

rolled: random.nextDouble() × 100 < chance
```

### Performance Targets

| Operation | Target | Actual (estimated) |
|---|---|---|
| Trie load (50K words) | < 100ms | — |
| Word validation | < 1μs | < 1μs |
| Prefix check | < 1μs | < 1μs |
| Damage calculation | < 10μs | < 1μs |
| Turn resolution | < 10μs | < 5μs |
| Letter gen (16 tiles) | < 100μs | < 10μs |
| Trie memory (ID) | 3-5MB | — |
| Dictionary size | 50K words | ~1500 words (sample, will expand) |

---

## 6. Data Models (Freezed)

### Letter
```
- String character
- LetterRarity rarity
```

### Tile
```
- int id
- int row
- int col
- Letter letter
- TileBonus? bonus
```

### TileBonus
```
- TileBonusType type  (letter2x, word2x, letter3x)
- double multiplier
```

### FormedWord
```
- List<Tile> tiles
+ String get word  (computed from tiles)
```

### DamageBreakdown
```
- int base
- int lengthBonus
- int tileApplied
- int comboApplied
- bool isCrit
- int total
```

### WordValidationResult (sealed)
```
- Valid
- NotInDictionary
- Duplicate
- TooShort
```

### WordResult
```
- WordValidationResult validation
- DamageBreakdown? damage
- int score
- int newCombo
```

### ComboState
```
- int streak (default 0)
- int maxStreak (default 0)
+ double get multiplier  (computed: 1.0 + streak * 0.15, clamp 1.0–3.0)
```

---

## 7. Dependencies

### Runtime

| Package | Version | Purpose |
|---|---|---|
| flutter | SDK | Framework |
| cupertino_icons | ^1.0.8 | iOS icons |
| freezed_annotation | ^2.4.4 | Immutable model generation |
| json_annotation | ^4.9.0 | JSON serialization |

### Dev

| Package | Version | Purpose |
|---|---|---|
| flutter_test | SDK | Testing |
| flutter_lints | ^6.0.0 | Lint rules |
| build_runner | ^2.4.13 | Code generation |
| freezed | ^2.5.7 | Model code gen |
| json_serializable | ^6.8.0 | JSON code gen |

**Not yet installed (tech stack but pending):**
- flutter_bloc
- get_it + injectable
- go_router
- Isar
- dartz
- audioplayers
- flutter_gen

---

## 8. Dictionary Data

**File:** `assets/dictionaries/id_ID.json`
**Format:** JSON array of lowercase strings
**Current size:** ~1500 words (sample)
**Target size:** ~50K words
**Language:** Indonesian (id_ID)
**Extensible:** Add files for en_US, etc. — swap asset path in factory

---

## 9. Changelog

### 2026-07-09 — Session 1: Project Setup + Word Engine

**Accomplished:**
- Initialized Flutter project (was auto-generated)
- Defined game design document and tech stack
- Created feature-first folder structure
- Implemented complete Word Engine (28 source files):
  - 9 domain models (freezed)
  - 2 domain interfaces
  - 10 engine classes (Trie, DamageCalculator, TurnResolver, etc.)
  - 2 data layer files (LocalDictionarySource, DictionaryRepositoryImpl)
  - 4 use cases
  - 1 factory
- Set up freezed + json_serializable code generation (build.yaml)
- Created sample Indonesian dictionary (~1500 words)
- Built 17 agent skill files covering entire game development stack
- Documented architecture with MEMORY.md
- Pushed to GitHub (https://github.com/TerraRome/bookworm-indo)
- Removed old `skills/flame-core-1.0.0/` directory

**Architecture decisions made:**
- Trie over word list for O(L) validation
- Weighted letter pool over pure RNG
- Freezed for all domain models
- Feature-first with Clean Architecture layers
- Isar chosen for persistence (not yet configured)

**Next planned:**
- Install remaining dependencies (bloc, get_it, go_router, Isar, etc.)
- Set up DI container
- Set up routing with go_router
- Create app theme
- Battle feature (presentation layer)
- Board component (Flame game component)

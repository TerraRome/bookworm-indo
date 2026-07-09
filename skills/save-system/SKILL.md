# save-system

**Version:** 1.0.0
**Category:** Persistence
**Tags:** `isar` `serialization` `auto-save` `manual-save` `migration` `save-slots` `cloud-sync-preparation`
**Trigger Keywords:** Save system, Isar database, Game serialization, Auto-save, Manual save, Save file, Cloud save, Data migration, Save slots
**Related Skills:** flame-architecture, game-balance, flame-performance

---

## Purpose

Covers the save/load system using Isar: schema design, serialization of game state, auto-save and manual save flows, save slots, data migration strategy, and cloud sync preparation.

**Load this skill when:** implementing save/load, designing Isar schemas, adding auto-save, creating save slot UI, or preparing for cloud sync.

**Do NOT load when:** working on gameplay, UI (unless save UI), or audio.

---

## Architecture

```
Presentation (SaveSlotScreen, AutoSave)
    ↓
SaveService (abstract interface)
    ↓
SaveServiceImpl
    ├── Isar (local database)
    └── File system (save metadata)

SaveService API:
    Future<SaveSlot> save(SaveSlot slot)
    Future<SaveSlot?> load(String slotId)
    Future<List<SaveSlotMeta>> listSlots()
    Future<void> deleteSlot(String slotId)
    Future<void> autoSave(GameState state)
    Future<void> migrate()
```

### Clean Architecture Position

```
data/
    services/
        save_service.dart           ← SaveServiceImpl
    datasources/
        isar_datasource.dart        ← Isar operations
domain/
    interfaces/
        save_service.dart           ← abstract SaveService
    models/
        save_slot.dart              ← serializable game state
        save_slot_meta.dart         ← slot metadata (timestamp, level, name)
```

---

## Save Schema

```dart
@collection
class SaveSlot {
  Id id = Isar.autoIncrement;

  late String slotId;         // UUID
  late String slotName;       // "Slot 1", "Auto-Save"
  late DateTime createdAt;
  late DateTime updatedAt;
  late int playTimeSeconds;
  late String gameVersion;

  // Core progress
  late int playerLevel;
  late int currentExp;
  late int currentZone;
  late int currentScene;

  // Serialized state
  late String playerStatsJson;
  late String inventoryJson;
  late String questProgressJson;
  late String settingsJson;
}

@collection
class SaveSlotMeta {
  Id id = Isar.autoIncrement;

  late String slotId;
  late String slotName;
  late DateTime updatedAt;
  late int playerLevel;
  late int playTimeSeconds;
  late bool isAutoSave;
}
```

### Serialization Strategy

```dart
class SaveSerializer {
  // Game state → JSON string
  static String serializePlayerStats(CharacterStats stats) =>
      jsonEncode(stats.toJson());

  static String serializeInventory(List<Item> inventory) =>
      jsonEncode(inventory.map((i) => i.toJson()).toList());

  static String serializeQuestProgress(Map<String, QuestState> quests) =>
      jsonEncode(quests.map((k, v) => MapEntry(k, v.toJson())));

  // JSON string → Game state
  static CharacterStats deserializePlayerStats(String json) =>
      CharacterStats.fromJson(jsonDecode(json));

  static List<Item> deserializeInventory(String json) =>
      (jsonDecode(json) as List).map((e) => Item.fromJson(e)).toList();

  static Map<String, QuestState> deserializeQuestProgress(String json) {
    final map = jsonDecode(json) as Map<String, dynamic>;
    return map.map((k, v) => MapEntry(k, QuestState.fromJson(v)));
  }
}
```

---

## Save Service

```dart
abstract class SaveService {
  Future<SaveSlot> save(SaveSlot slot);
  Future<SaveSlot?> load(String slotId);
  Future<List<SaveSlotMeta>> listSlots();
  Future<void> deleteSlot(String slotId);
  Future<SaveSlot> autoSave(GameState state);
  Future<SaveSlot?> loadLatest();
  Future<void> migrateIfNeeded();
}

class SaveServiceImpl implements SaveService {
  final Isar _isar;
  final String _gameVersion;

  SaveServiceImpl({required Isar isar, String gameVersion = '1.0.0'})
      : _isar = isar,
        _gameVersion = gameVersion;

  @override
  Future<SaveSlot> save(SaveSlot slot) async {
    slot.updatedAt = DateTime.now();
    slot.gameVersion = _gameVersion;
    await _isar.writeTxn(() async {
      await _isar.saveSlots.put(slot);
    });
    return slot;
  }

  @override
  Future<SaveSlot?> load(String slotId) async {
    return await _isar.saveSlots.filter().slotIdEqualTo(slotId).findFirst();
  }

  @override
  Future<List<SaveSlotMeta>> listSlots() async {
    return await _isar.saveSlotMetas.where().findAll();
  }

  @override
  Future<void> deleteSlot(String slotId) async {
    await _isar.writeTxn(() async {
      await _isar.saveSlots.filter().slotIdEqualTo(slotId).deleteAll();
      await _isar.saveSlotMetas.filter().slotIdEqualTo(slotId).deleteAll();
    });
  }

  @override
  Future<SaveSlot> autoSave(GameState state) async {
    final slot = _buildSlot('Auto-Save', state, isAutoSave: true);
    return await save(slot);
  }

  @override
  Future<SaveSlot?> loadLatest() async {
    return await _isar.saveSlots.where().sortByUpdatedAtDesc().findFirst();
  }

  SaveSlot _buildSlot(String name, GameState state, {bool isAutoSave = false}) {
    final now = DateTime.now();
    return SaveSlot()
      ..slotId = isAutoSave ? 'autosave' : const Uuid().v4()
      ..slotName = name
      ..createdAt = now
      ..updatedAt = now
      ..playTimeSeconds = state.playTimeSeconds
      ..gameVersion = _gameVersion
      ..playerLevel = state.playerStats.level
      ..currentExp = state.playerStats.exp
      ..currentZone = state.currentZone
      ..currentScene = state.currentScene
      ..playerStatsJson = SaveSerializer.serializePlayerStats(state.playerStats)
      ..inventoryJson = SaveSerializer.serializeInventory(state.inventory)
      ..questProgressJson = SaveSerializer.serializeQuestProgress(state.quests)
      ..settingsJson = jsonEncode(state.settings.toJson());
  }
}
```

---

## Auto-Save Flow

```
┌──────────────┐    every 60s     ┌──────────────┐
│  Game Timer   │ ──────────────► │  SaveService  │
│  (Bloc)       │                 │  .autoSave()  │
└──────────────┘                 └──────┬───────┘
                                       │
                                       ▼
                               ┌──────────────┐
                               │  Serialize    │
                               │  GameState    │
                               └──────┬───────┘
                                      │
                                      ▼
                               ┌──────────────┐
                               │  Isar write   │
                               │  transaction  │
                               └──────────────┘
```

### Auto-Save Triggers

| Trigger | Type | Details |
|---|---|---|
| Every 60 seconds | Timer | Background periodic save |
| Battle start | Event | Save pre-battle state |
| Battle victory | Event | Save progress + rewards |
| Level up | Event | Save new stats |
| Zone transition | Event | Save world state |
| App lifecycle pause | Event | Save before background |
| App quit | Event | Final save |

---

## Save Slot Management

```dart
class SaveSlotManager {
  final SaveService _saveService;
  static const int maxSlots = 10;

  Future<Result<SaveSlot, SaveError>> createSlot(String name, GameState state) async {
    final slots = await _saveService.listSlots();
    if (slots.length >= maxSlots) {
      return Result.left(const SaveError.noSpace());
    }

    final slot = SaveSlot()
      ..slotId = const Uuid().v4()
      ..slotName = name;
    await _saveService.save(slot);
    return Result.right(slot);
  }

  Future<Result<SaveSlot, SaveError>> overwriteSlot(String slotId, GameState state) async {
    final existing = await _saveService.load(slotId);
    if (existing == null) {
      return Result.left(const SaveError.notFound());
    }
    // Preserve slot metadata (name, createdAt), update only game data
    final updated = _preserveMetadata(existing);
    await _saveService.save(updated);
    return Result.right(updated);
  }
}
```

---

## Migration

```dart
class SaveMigration {
  static const int currentVersion = 2;

  Future<void> migrate(Isar isar) async {
    final version = await _getSchemaVersion(isar);

    if (version < 1) await _migrateV1(isar);
    if (version < 2) await _migrateV2(isar);
    // Future migrations go here
  }

  Future<void> _migrateV1(Isar isar) async {
    // Example: add defense field to stats
    await isar.writeTxn(() async {
      final slots = await isar.saveSlots.where().findAll();
      for (final slot in slots) {
        final stats = SaveSerializer.deserializePlayerStats(slot.playerStatsJson);
        if (stats.defense == null) {
          final migrated = stats.copyWith(defense: stats.level * 2);
          slot.playerStatsJson = SaveSerializer.serializePlayerStats(migrated);
          await isar.saveSlots.put(slot);
        }
      }
    });
  }

  Future<void> _migrateV2(Isar isar) async {
    // Future migration logic
  }

  Future<int> _getSchemaVersion(Isar isar) async {
    try {
      final meta = await isar.saveSlots.where().findFirst();
      return meta?.schemaVersion ?? 0;
    } catch (_) {
      return 0;
    }
  }
}
```

### Migration Rules

- Never delete user data — transform it
- Test migrations on backup data first
- Each migration is idempotent (can run multiple times)
- Version-tag each save with game version
- Corrupt saves: log error, offer to start new game

---

## Cloud Sync Preparation

```dart
abstract class CloudSyncService {
  Future<void> upload(SaveSlot slot);
  Future<SaveSlot?> download(String slotId);
  Future<DateTime?> lastSyncTime();
  Future<SyncResolution> resolveConflict(SaveSlot local, SaveSlot remote);
}

enum SyncResolution { useLocal, useRemote, keepBoth }

class SyncManager {
  final SaveService local;
  final CloudSyncService? cloud;
  final Duration syncInterval = const Duration(minutes: 5);

  Future<void> syncIfNeeded() async {
    if (cloud == null) return;

    final lastSync = await cloud!.lastSyncTime();
    if (lastSync != null &&
        DateTime.now().difference(lastSync) < syncInterval) return;

    await _sync();
  }

  Future<void> _sync() async {
    final localSlot = await local.loadLatest();
    final remoteSlot = await cloud!.download('autosave');

    if (localSlot == null && remoteSlot == null) return;
    if (localSlot == null) { await cloud!.upload(remoteSlot!); return; }
    if (remoteSlot == null) { await cloud!.upload(localSlot); return; }

    final resolution = await cloud!.resolveConflict(localSlot, remoteSlot);
    switch (resolution) {
      case SyncResolution.useLocal:
        await cloud!.upload(localSlot);
      case SyncResolution.useRemote:
        await local.save(remoteSlot);
      case SyncResolution.keepBoth:
        // Create a new local save for the remote state
    }
  }
}
```

---

## Anti-Patterns

| Anti-Pattern | Why |
|---|---|
| Saving entire game state as single blob | Migration impossible, partial corruption destroys everything |
| No transaction around writes | Partial writes = corrupted saves |
| Sync save on main thread | Blocks UI — write operations are fast (Isar) but still async |
| No version field | Can't migrate — game version must be in every save |
| Infinite save slots | UI complexity, storage waste — cap at 10 |
| Autosave overwriting manual saves | Silently loses player's named save — separate auto/manual storage |
| Cloud sync without conflict resolution | Lost progress if user plays on two devices |

---

## Performance

- Isar write: < 5ms for typical game state (10KB)
- Isar read: < 2ms
- Auto-save: async, never blocks game loop
- Serialization: JSON encoding/decoding on Isar's internal thread
- Storage: ~50KB per save slot, 10 slots = ~500KB total
- Migration: one-time cost at load, < 100ms

---

## Checklist

- [ ] Isar schemas defined for SaveSlot and SaveSlotMeta
- [ ] SaveService abstract interface in domain
- [ ] SaveServiceImpl in data layer
- [ ] Serialization strategy for all game state
- [ ] Auto-save on timer (60s) and key events
- [ ] Auto-save on app lifecycle pause
- [ ] Manual save with named slots (max 10)
- [ ] Save migration system with versioning
- [ ] No blocking writes on main thread
- [ ] Cloud sync interface prepared (can be no-op)
- [ ] Save metadata (timestamp, level, playtime) tracked
- [ ] Game version stored in every save

---

## Prompt Hints

When implementing save:
- Serialize game state as JSON strings stored in Isar fields
- Each major domain object has its own JSON field for partial migration
- Auto-save to dedicated slot 'autosave' — never overwrite manual slots

When implementing load:
- Load latest save or show slot selection screen
- Deserialize each JSON field independently
- Run migrations before returning game state

When implementing auto-save:
- Timer: save every 60 seconds
- Events: save on battle start/victory/level up
- Lifecycle: save on app pause (WidgetsBindingObserver)

When designing for cloud sync:
- Keep timestamps on every save
- Conflict resolution: newest wins by default, manual merge option
- Interface first — implementation can come later

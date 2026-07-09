# flame-audio

**Version:** 1.0.0
**Category:** Audio
**Tags:** `music` `bgm` `sfx` `looping` `pooling` `fade` `volume` `performance`
**Trigger Keywords:** Background music, Sound effects, Audio pooling, Volume control, Fade in/out, BGM crossfade, SFX pooling
**Related Skills:** flame-core, asset-pipeline, flame-performance, flame-architecture

---

## Purpose

Covers all audio management in Flame using the `flame_audio` package: background music, sound effects, pooling, volume control, crossfade transitions, and memory optimization.

**Load this skill when:** implementing BGM, playing SFX, managing audio pools, fading between tracks, or optimizing audio memory.

**Do NOT load when:** rendering, input handling, game logic, or asset organization.

---

## Learning Objectives

- AudioPool for efficient SFX playback
- BGM management with crossfade
- Volume control (master, BGM, SFX)
- Audio caching and preloading
- Looping vs one-shot configuration
- Fade in/out transitions
- Memory management for audio assets

---

## Best Practices

- Always use `AudioPool` for SFX that play frequently (hit sounds, tile taps)
- Preload all audio in `onLoad()` — never load audio during gameplay
- One `AudioPool` per unique SFX, shared across the game
- BGM: use a dedicated `BgMusicManager` service, not scattered across components
- Volume settings persisted via save system, applied on audio service initialization
- Fade: use `AudioPool.fadeIn()` / `fadeOut()` for smooth transitions
- Memory: unload unused audio on scene transitions via `AudioCache.clear()`

---

## Architecture

```
core/
    services/
        audio_service.dart          ← BgmMusicManager + AudioPoolManager
            ├── BgMusicManager      ← current track, crossfade, volume
            └── AudioPoolManager    ← pool registry, SFX playback
```

### Audio Service Interface

```dart
abstract class AudioService {
  Future<void> preload();
  void playBgm(String key, {bool loop = true, double volume = 1.0});
  void stopBgm({double fadeOutDuration = 0.5});
  void crossfadeBgm(String key, {double duration = 1.0});
  void playSfx(String key, {double volume = 1.0});
  void setMasterVolume(double volume);
  void setBgmVolume(double volume);
  void setSfxVolume(double volume);
  void dispose();
}
```

---

## AudioPool (SFX)

```dart
class AudioPoolManager {
  final Map<String, AudioPool> _pools = {};
  final AudioCache _cache;

  AudioPoolManager(this._cache);

  AudioPool _pool(String key) {
    return _pools.putIfAbsent(key, () => AudioPool(
      _cache.load(key),
      maxPoolSize: 4,    // max concurrent instances
    ));
  }

  void play(String key, {double volume = 1.0}) {
    _pool(key).start(volume: volume);
  }
}
```

---

## BGM Management

```dart
class BgMusicManager {
  AudioPlayer? _currentPlayer;
  String? _currentKey;

  Future<void> play(String key, {bool loop = true, double volume = 1.0}) async {
    await _currentPlayer?.stop();
    _currentPlayer = AudioPlayer();
    await _currentPlayer!.setVolume(volume);
    await _currentPlayer!.setReleaseMode(loop ? ReleaseMode.loop : ReleaseMode.stop);
    await _currentPlayer!.setSource(AssetSource('audio/bgm/$key.mp3'));
    await _currentPlayer!.resume();
    _currentKey = key;
  }

  Future<void> crossfade(String key, {double duration = 1.0}) async {
    final oldPlayer = _currentPlayer;
    final newPlayer = AudioPlayer();
    await newPlayer.setSource(AssetSource('audio/bgm/$key.mp3'));
    await newPlayer.setVolume(0);
    await newPlayer.resume();

    // Fade out old, fade in new
    await Future.wait([
      oldPlayer?.setVolume(0) ?? Future.value(),
      newPlayer.setVolume(1.0),
    ]);
    await Future.delayed(Duration(milliseconds: (duration * 1000).toInt()));

    await oldPlayer?.stop();
    oldPlayer?.dispose();
    _currentPlayer = newPlayer;
    _currentKey = key;
  }
}
```

---

## Volume Management

```dart
class VolumeController {
  double _master = 1.0;
  double _bgm = 1.0;
  double _sfx = 1.0;

  double get bgmVolume => _master * _bgm;
  double get sfxVolume => _master * _sfx;

  void setMaster(double v) { _master = v.clamp(0, 1); _apply(); }
  void setBgm(double v) { _bgm = v.clamp(0, 1); _apply(); }
  void setSfx(double v) { _sfx = v.clamp(0, 1); _apply(); }

  void _apply() {
    // Update all audio players and pools
    // ... called when volume changes
  }
}
```

---

## Preloading

```dart
class AudioService {
  final AudioCache _cache = AudioCache();

  Future<void> preloadAll(List<String> assets) async {
    await Future.wait(assets.map(_cache.load));
  }

  // During scene transitions
  void unloadUnused(Set<String> activeKeys) {
    for (final key in _cache.loadedFiles.keys.toList()) {
      if (!activeKeys.contains(key)) {
        _cache.clear(key);
      }
    }
  }
}
```

---

## Anti-Patterns

| Anti-Pattern | Why |
|---|---|
| Creating AudioPlayer per SFX play | Object churn, GC pressure — use AudioPool |
| Loading audio mid-gameplay | Frame drops, audio delay — preload everything |
| Multiple BGM players overlapping | Clashing music — single BGM manager |
| Ignoring AudioPool maxPoolSize | Runs out of channels on mobile (>16 concurrent is undefined) |
| No volume persistence | Players expect volume remembered across sessions |
| AudioCache without clear() | Memory grows unbounded across scene transitions |

---

## Performance

- AudioPool: maxPoolSize of 4-6 covers 99% of use cases without channel exhaustion
- Preloading: 500KB of audio loads in ~50ms on modern devices
- Memory: uncompressed PCM in memory; OGG/Vorbis compressed on disk. Prefer OGG.
- Decoding: audio decoded once, PCM cached in memory
- Dispose: call `player.dispose()` when BGM track changes permanently
- Background audio: respect `AudioPlayer.dispose()` on app lifecycle pause

---

## Checklist

- [ ] AudioService singleton, initialized before GameWidget
- [ ] All audio preloaded before gameplay starts
- [ ] AudioPool for every SFX category (hit, ui, tile, combat)
- [ ] BgMusicManager owns all BGM — no scattered AudioPlayers
- [ ] Volume settings persisted and restored
- [ ] Crossfade implemented for BGM transitions
- [ ] AudioCache cleared on scene transitions
- [ ] Max 16 concurrent audio channels on mobile
- [ ] App lifecycle pause/resume handled (pause BGM, dispose players)
- [ ] No audio loading during gameplay

---

## Prompt Hints

When playing SFX:
- Use `AudioPool` via the `AudioService` — never create `AudioPlayer` directly
- Pool size: 4 for UI/tile sounds, 6 for combat sounds

When managing BGM:
- Use `BgMusicManager.crossfade()` for scene transitions
- Battle BGM: play on battle start, crossfade to exploration on victory

When setting up audio:
- Asset path convention: `audio/bgm/`, `audio/sfx/`, `audio/ui/`
- Preload all assets in `main()` before `runApp()`

When optimizing:
- Limit concurrent SFX: cap at 8 simultaneous sounds
- Use OGG format (smaller than MP3, no licensing)
- Profile with AudioPlayer state logging

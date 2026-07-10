import 'package:flame/components.dart';
import 'package:flame/effects.dart';
import 'package:flutter/material.dart';

import 'package:wordbound/core/constants/game_constants.dart';
import 'package:wordbound/features/battle/presentation/bloc/board_bloc.dart';
import 'package:wordbound/features/word_engine/domain/models/letter.dart';
import 'tile_component.dart';

class BoardComponent extends PositionComponent {
  final BoardBloc _bloc;
  final Map<int, TileComponent> _tiles = {};
  late BoardState _lastState;

  BoardComponent({required BoardBloc bloc}) : _bloc = bloc;

  @override
  Future<void> onLoad() async {
    _buildGrid(_bloc.state.gridLetters);
    _lastState = _bloc.state;
  }

  void syncWithState(BoardState state) {
    if (state.isAnimating && !_lastState.isAnimating) {
      _animateNewTiles(state);
    }

    for (final entry in _tiles.entries) {
      entry.value.isHidden = state.selectedIndices.contains(entry.key);
    }

    _lastState = state;
  }

  void _buildGrid(List<Letter> letters) {
    for (var i = 0; i < 16; i++) {
      final tile = _createTile(i, letters[i]);
      add(tile);
      _tiles[i] = tile;
    }
  }

  TileComponent _createTile(int index, Letter letter) {
    return TileComponent(
      gridIndex: index,
      letter: letter,
      onTap: () => _bloc.add(TileTapped(index)),
    )..position = _gridPosition(index);
  }

  void _animateNewTiles(BoardState state) {
    final removed = _lastState.selectedIndices;
    if (removed.isEmpty) return;

    for (final idx in removed) {
      final oldTile = _tiles.remove(idx);
      if (oldTile != null) remove(oldTile);

      final tile = _createTile(idx, state.gridLetters[idx]);
      final targetPos = tile.position.clone();
      tile.position = targetPos - Vector2(0, GridConfig.tileSize + GridConfig.tileGap);
      tile.scale = Vector2.zero();

      tile.addAll([
        MoveEffect.to(
          targetPos,
          EffectController(
            duration: AnimationDurations.tileFall,
            curve: Curves.easeOut,
          ),
        ),
        ScaleEffect.to(
          Vector2(1, 1),
          EffectController(
            duration: AnimationDurations.tileBounce,
            curve: Curves.easeOutBack,
          ),
        ),
      ]);

      add(tile);
      _tiles[idx] = tile;
    }

    Future.delayed(
      Duration(milliseconds: (AnimationDurations.tileFall * 1000 + 50).toInt()),
      () => _bloc.add(const FallAnimationComplete()),
    );
  }

  Vector2 _gridPosition(int index) {
    final col = index % 4;
    final row = index ~/ 4;
    return Vector2(
      col * (GridConfig.tileSize + GridConfig.tileGap),
      row * (GridConfig.tileSize + GridConfig.tileGap),
    );
  }
}

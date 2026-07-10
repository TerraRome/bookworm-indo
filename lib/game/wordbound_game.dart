import 'package:flame/game.dart';

import 'package:wordbound/core/constants/game_constants.dart';
import 'package:wordbound/features/battle/presentation/bloc/board_bloc.dart';
import 'components/board_component.dart';

class WordboundGame extends FlameGame {
  final BoardBloc boardBloc;
  late final BoardComponent board;

  WordboundGame({required this.boardBloc});

  @override
  Future<void> onLoad() async {
    board = BoardComponent(bloc: boardBloc);
    board.position = Vector2(
      (size.x - GridConfig.gridWidth) / 2,
      (size.y - GridConfig.gridHeight) / 2,
    );
    add(board);
  }

  @override
  void update(double dt) {
    super.update(dt);
    board.syncWithState(boardBloc.state);
  }
}

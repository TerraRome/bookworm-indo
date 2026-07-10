import 'dart:math' as math;

import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:flame/game.dart';

import 'package:wordbound/core/constants/game_constants.dart';
import 'package:wordbound/features/battle/presentation/bloc/board_bloc.dart';
import 'package:wordbound/features/battle/presentation/widgets/submit_button.dart';
import 'package:wordbound/features/battle/presentation/widgets/word_show.dart';
import 'package:wordbound/game/wordbound_game.dart';

class BattlePage extends StatefulWidget {
  const BattlePage({super.key});

  @override
  State<BattlePage> createState() => _BattlePageState();
}

class _BattlePageState extends State<BattlePage> {
  WordboundGame? _game;

  @override
  void didChangeDependencies() {
    super.didChangeDependencies();
    if (_game == null) {
      GridConfig.tileSize = _calcTileSize(context);
      _game = WordboundGame(boardBloc: context.read<BoardBloc>());
    }
  }

  double _calcTileSize(BuildContext context) {
    final mq = MediaQuery.of(context);
    final safe = mq.padding.top + mq.padding.bottom;
    final usableWidth = mq.size.width - 16;
    final usableHeight = mq.size.height - safe - 60;
    final fromWidth = (usableWidth - 3 * GridConfig.tileGap) / 4;
    final fromHeight = (usableHeight * 0.48 - 3 * GridConfig.tileGap) / 4;
    return math.min(fromWidth, fromHeight).clamp(28, 85);
  }

  @override
  Widget build(BuildContext context) {
    final bloc = context.watch<BoardBloc>();
    final state = bloc.state;
    final ts = GridConfig.tileSize;
    final gH = GridConfig.gridHeight;

    return Scaffold(
      backgroundColor: const Color(0xFF0F0F23),
      body: SafeArea(
        child: Column(
          children: [
            Expanded(
              child: Center(
                child: SingleChildScrollView(
                  padding: EdgeInsets.symmetric(horizontal: ts * 0.25),
                  child: WordShow(
                    letters: state.selectedLetters,
                    onLetterTap: (i) => bloc.add(WordShowTapped(i)),
                    tileSize: ts,
                  ),
                ),
              ),
            ),

            ClipRRect(
              borderRadius: BorderRadius.circular(12),
              child: SizedBox(
                width: GridConfig.gridWidth,
                height: gH,
                child: GameWidget(
                  game: _game!,
                  backgroundBuilder: (context) => Image.asset(
                    'assets/tiles/background_tiles.png',
                    fit: BoxFit.cover,
                  ),
                ),
              ),
            ),

            Padding(
              padding: EdgeInsets.only(top: ts * 0.15, bottom: ts * 0.15),
              child: SubmitButton(
                enabled: state.hasSelection && !state.isSubmitting && state.isValidWord,
                onTap: () => bloc.add(const SubmitWord()),
                tileSize: ts,
              ),
            ),
          ],
        ),
      ),
    );
  }
}

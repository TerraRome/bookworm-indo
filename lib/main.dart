import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';

import 'package:wordbound/core/theme/app_theme.dart';
import 'package:wordbound/features/battle/presentation/bloc/board_bloc.dart';
import 'package:wordbound/features/battle/presentation/pages/battle_page.dart';
import 'package:wordbound/features/word_engine/domain/interfaces/word_engine.dart';
import 'package:wordbound/features/word_engine/domain/models/letter.dart';
import 'package:wordbound/features/word_engine/engine/word_engine_factory.dart';
import 'package:wordbound/game/tile_atlas.dart';

void main() async {
  WidgetsFlutterBinding.ensureInitialized();

  final engine = WordEngineFactory.createIndonesian();
  await engine.initialize();
  await TileAtlas.load();

  final initialLetters = engine.generateLetters(16);

  runApp(WordboundApp(engine: engine, initialLetters: initialLetters));
}

class WordboundApp extends StatelessWidget {
  final BoardBloc boardBloc;

  WordboundApp({
    super.key,
    required WordEngine engine,
    required List<Letter> initialLetters,
  }) : boardBloc = BoardBloc(
    engine: engine,
    initialLetters: initialLetters,
  );

  @override
  Widget build(BuildContext context) {
    return BlocProvider.value(
      value: boardBloc,
      child: MaterialApp(
        title: 'Wordbound',
        theme: AppTheme.dark,
        debugShowCheckedModeBanner: false,
        home: const BattlePage(),
      ),
    );
  }
}

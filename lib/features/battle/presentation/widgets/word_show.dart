import 'package:flutter/material.dart';

import 'package:wordbound/core/constants/game_constants.dart';
import 'package:wordbound/features/word_engine/domain/models/letter.dart';

class WordShow extends StatelessWidget {
  final List<Letter> letters;
  final void Function(int index) onLetterTap;
  final double tileSize;

  const WordShow({
    super.key,
    required this.letters,
    required this.onLetterTap,
    required this.tileSize,
  });

  @override
  Widget build(BuildContext context) {
    if (letters.isEmpty) {
      return const SizedBox();
    }

    final letterSize = GridConfig.wordShowSize(tileSize);
    final fontSize = GridConfig.wordShowFontSize(tileSize);

    return Wrap(
      spacing: tileSize * 0.1,
      runSpacing: tileSize * 0.1,
      alignment: WrapAlignment.center,
      children: List.generate(letters.length, (i) {
        final letter = letters[i];

        return GestureDetector(
          onTap: () => onLetterTap(i),
          child: ClipRRect(
            borderRadius: BorderRadius.circular(8),
            child: SizedBox(
              width: letterSize,
              height: letterSize,
              child: Stack(
                children: [
                  Positioned.fill(
                    child: Image.asset(
                      'assets/tiles/stone_tiles_1.png',
                      fit: BoxFit.cover,
                    ),
                  ),
                  Center(
                    child: Text(
                      letter.character,
                      style: TextStyle(
                        fontSize: fontSize,
                        fontWeight: FontWeight.bold,
                        color: Colors.white,
                      ),
                    ),
                  ),
                ],
              ),
            ),
          ),
        );
      }),
    );
  }
}

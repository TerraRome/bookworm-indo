import 'package:flutter/material.dart';

import 'package:wordbound/core/constants/game_constants.dart';

class SubmitButton extends StatelessWidget {
  final bool enabled;
  final VoidCallback onTap;
  final double tileSize;

  const SubmitButton({
    super.key,
    required this.enabled,
    required this.onTap,
    required this.tileSize,
  });

  @override
  Widget build(BuildContext context) {
    final fontSize = GridConfig.buttonFontSize(tileSize);
    final hp = tileSize * 0.7;
    final vp = tileSize * 0.2;

    return ElevatedButton(
      onPressed: enabled ? onTap : null,
      style: ElevatedButton.styleFrom(
        backgroundColor: enabled ? const Color(0xFF7C4DFF) : Colors.grey.shade600,
        foregroundColor: Colors.white,
        padding: EdgeInsets.symmetric(horizontal: hp, vertical: vp),
        shape: RoundedRectangleBorder(
          borderRadius: BorderRadius.circular(tileSize * 0.35),
        ),
        elevation: 4,
      ),
      child: Text(
        'ATTACK',
        style: TextStyle(
          fontSize: fontSize,
          fontWeight: FontWeight.bold,
          letterSpacing: 2,
        ),
      ),
    );
  }
}

import 'package:flutter/material.dart';

class AppTheme {
  static ThemeData get dark {
    return ThemeData(
      brightness: Brightness.dark,
      colorScheme: ColorScheme.dark(
        primary: const Color(0xFF7C4DFF),
        secondary: const Color(0xFFFFCA28),
        surface: const Color(0xFF16213E),
        onPrimary: Colors.white,
        onSecondary: Colors.black87,
        onSurface: Colors.white,
      ),
      scaffoldBackgroundColor: const Color(0xFF0F0F23),
      fontFamily: 'MagicFont',
    );
  }

  static BoxDecoration gridTileDecoration(Color bgColor, {bool selected = false}) {
    return BoxDecoration(
      color: bgColor,
      borderRadius: BorderRadius.circular(10),
      border: selected
          ? Border.all(color: Colors.white, width: 2)
          : Border.all(color: Colors.white24, width: 1),
      boxShadow: [
        BoxShadow(
          color: bgColor.withValues(alpha: 0.4),
          blurRadius: 8,
          offset: const Offset(0, 2),
        ),
      ],
    );
  }

  static BoxDecoration wordShowDecoration(Color bgColor) {
    return BoxDecoration(
      color: bgColor,
      borderRadius: BorderRadius.circular(8),
      border: Border.all(color: Colors.white38, width: 1),
    );
  }

  static ButtonStyle attackButton = ElevatedButton.styleFrom(
    backgroundColor: const Color(0xFF7C4DFF),
    foregroundColor: Colors.white,
    padding: const EdgeInsets.symmetric(horizontal: 48, vertical: 14),
    shape: RoundedRectangleBorder(
      borderRadius: BorderRadius.circular(24),
    ),
    elevation: 4,
  );
}

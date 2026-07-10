import 'dart:ui' as ui;

class GridConfig {
  static int rows = 4;
  static int cols = 4;
  static int tileCount = 16;
  static double tileSize = 64;
  static double tileGap = 8;
  static double cornerRadius = 10;

  static double get gridWidth => cols * (tileSize + tileGap) - tileGap;
  static double get gridHeight => rows * (tileSize + tileGap) - tileGap;

  static double letterFontSize(double ts) => ts * 0.44;
  static double wordShowSize(double ts) => ts * 0.75;
  static double wordShowFontSize(double ts) => ts * 0.40;
  static double buttonFontSize(double ts) => ts * 0.28;
}

class AnimationDurations {
  static const double tileFall = 0.35;
  static const double tileFade = 0.2;
  static const double tileBounce = 0.3;
}

class RarityColors {
  static const common = ui.Color(0xFF78909C);
  static const uncommon = ui.Color(0xFF66BB6A);
  static const rare = ui.Color(0xFF42A5F5);
  static const epic = ui.Color(0xFFAB47BC);
  static const legendary = ui.Color(0xFFFFCA28);

  static ui.Color fromName(String rarityName) {
    switch (rarityName) {
      case 'common':
        return common;
      case 'uncommon':
        return uncommon;
      case 'rare':
        return rare;
      case 'epic':
        return epic;
      case 'legendary':
        return legendary;
      default:
        return common;
    }
  }
}

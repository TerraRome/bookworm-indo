import 'package:freezed_annotation/freezed_annotation.dart';

part 'tile_bonus.freezed.dart';
part 'tile_bonus.g.dart';

enum TileBonusType { letter2x, word2x, letter3x }

@freezed
class TileBonus with _$TileBonus {
  const factory TileBonus({
    required TileBonusType type,
    required double multiplier,
  }) = _TileBonus;

  factory TileBonus.fromJson(Map<String, dynamic> json) =>
      _$TileBonusFromJson(json);
}

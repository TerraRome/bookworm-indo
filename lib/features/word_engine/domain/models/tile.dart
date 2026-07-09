import 'package:freezed_annotation/freezed_annotation.dart';
import 'letter.dart';
import 'tile_bonus.dart';

part 'tile.freezed.dart';
part 'tile.g.dart';

@freezed
class Tile with _$Tile {
  const factory Tile({
    required int id,
    required int row,
    required int col,
    required Letter letter,
    @Default(null) TileBonus? bonus,
  }) = _Tile;

  factory Tile.fromJson(Map<String, dynamic> json) => _$TileFromJson(json);
}

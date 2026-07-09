import 'package:freezed_annotation/freezed_annotation.dart';
import 'tile.dart';

part 'formed_word.freezed.dart';
part 'formed_word.g.dart';

@freezed
class FormedWord with _$FormedWord {
  const factory FormedWord({
    required List<Tile> tiles,
  }) = _FormedWord;

  const FormedWord._();

  String get word => tiles.map((t) => t.letter.character).join();

  factory FormedWord.fromJson(Map<String, dynamic> json) =>
      _$FormedWordFromJson(json);
}

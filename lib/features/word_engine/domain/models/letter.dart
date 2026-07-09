import 'package:freezed_annotation/freezed_annotation.dart';
import 'letter_rarity.dart';

part 'letter.freezed.dart';
part 'letter.g.dart';

@freezed
class Letter with _$Letter {
  const factory Letter({
    required String character,
    required LetterRarity rarity,
  }) = _Letter;

  factory Letter.fromJson(Map<String, dynamic> json) =>
      _$LetterFromJson(json);
}

// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'letter.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

_$LetterImpl _$$LetterImplFromJson(Map<String, dynamic> json) => _$LetterImpl(
  character: json['character'] as String,
  rarity: $enumDecode(_$LetterRarityEnumMap, json['rarity']),
);

Map<String, dynamic> _$$LetterImplToJson(_$LetterImpl instance) =>
    <String, dynamic>{
      'character': instance.character,
      'rarity': _$LetterRarityEnumMap[instance.rarity]!,
    };

const _$LetterRarityEnumMap = {
  LetterRarity.common: 'common',
  LetterRarity.uncommon: 'uncommon',
  LetterRarity.rare: 'rare',
  LetterRarity.epic: 'epic',
  LetterRarity.legendary: 'legendary',
};

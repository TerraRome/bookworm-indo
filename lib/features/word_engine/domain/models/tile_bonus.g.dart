// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'tile_bonus.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

_$TileBonusImpl _$$TileBonusImplFromJson(Map<String, dynamic> json) =>
    _$TileBonusImpl(
      type: $enumDecode(_$TileBonusTypeEnumMap, json['type']),
      multiplier: (json['multiplier'] as num).toDouble(),
    );

Map<String, dynamic> _$$TileBonusImplToJson(_$TileBonusImpl instance) =>
    <String, dynamic>{
      'type': _$TileBonusTypeEnumMap[instance.type]!,
      'multiplier': instance.multiplier,
    };

const _$TileBonusTypeEnumMap = {
  TileBonusType.letter2x: 'letter2x',
  TileBonusType.word2x: 'word2x',
  TileBonusType.letter3x: 'letter3x',
};

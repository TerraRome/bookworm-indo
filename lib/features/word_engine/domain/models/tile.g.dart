// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'tile.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

_$TileImpl _$$TileImplFromJson(Map<String, dynamic> json) => _$TileImpl(
  id: (json['id'] as num).toInt(),
  row: (json['row'] as num).toInt(),
  col: (json['col'] as num).toInt(),
  letter: Letter.fromJson(json['letter'] as Map<String, dynamic>),
  bonus: json['bonus'] == null
      ? null
      : TileBonus.fromJson(json['bonus'] as Map<String, dynamic>),
);

Map<String, dynamic> _$$TileImplToJson(_$TileImpl instance) =>
    <String, dynamic>{
      'id': instance.id,
      'row': instance.row,
      'col': instance.col,
      'letter': instance.letter,
      'bonus': instance.bonus,
    };

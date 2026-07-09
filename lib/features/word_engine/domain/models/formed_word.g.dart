// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'formed_word.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

_$FormedWordImpl _$$FormedWordImplFromJson(Map<String, dynamic> json) =>
    _$FormedWordImpl(
      tiles: (json['tiles'] as List<dynamic>)
          .map((e) => Tile.fromJson(e as Map<String, dynamic>))
          .toList(),
    );

Map<String, dynamic> _$$FormedWordImplToJson(_$FormedWordImpl instance) =>
    <String, dynamic>{'tiles': instance.tiles};

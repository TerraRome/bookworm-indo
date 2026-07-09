// coverage:ignore-file
// GENERATED CODE - DO NOT MODIFY BY HAND
// ignore_for_file: type=lint
// ignore_for_file: unused_element, deprecated_member_use, deprecated_member_use_from_same_package, use_function_type_syntax_for_parameters, unnecessary_const, avoid_init_to_null, invalid_override_different_default_values_named, prefer_expression_function_bodies, annotate_overrides, invalid_annotation_target, unnecessary_question_mark

part of 'tile_bonus.dart';

// **************************************************************************
// FreezedGenerator
// **************************************************************************

T _$identity<T>(T value) => value;

final _privateConstructorUsedError = UnsupportedError(
  'It seems like you constructed your class using `MyClass._()`. This constructor is only meant to be used by freezed and you are not supposed to need it nor use it.\nPlease check the documentation here for more information: https://github.com/rrousselGit/freezed#adding-getters-and-methods-to-our-models',
);

TileBonus _$TileBonusFromJson(Map<String, dynamic> json) {
  return _TileBonus.fromJson(json);
}

/// @nodoc
mixin _$TileBonus {
  TileBonusType get type => throw _privateConstructorUsedError;
  double get multiplier => throw _privateConstructorUsedError;

  /// Serializes this TileBonus to a JSON map.
  Map<String, dynamic> toJson() => throw _privateConstructorUsedError;

  /// Create a copy of TileBonus
  /// with the given fields replaced by the non-null parameter values.
  @JsonKey(includeFromJson: false, includeToJson: false)
  $TileBonusCopyWith<TileBonus> get copyWith =>
      throw _privateConstructorUsedError;
}

/// @nodoc
abstract class $TileBonusCopyWith<$Res> {
  factory $TileBonusCopyWith(TileBonus value, $Res Function(TileBonus) then) =
      _$TileBonusCopyWithImpl<$Res, TileBonus>;
  @useResult
  $Res call({TileBonusType type, double multiplier});
}

/// @nodoc
class _$TileBonusCopyWithImpl<$Res, $Val extends TileBonus>
    implements $TileBonusCopyWith<$Res> {
  _$TileBonusCopyWithImpl(this._value, this._then);

  // ignore: unused_field
  final $Val _value;
  // ignore: unused_field
  final $Res Function($Val) _then;

  /// Create a copy of TileBonus
  /// with the given fields replaced by the non-null parameter values.
  @pragma('vm:prefer-inline')
  @override
  $Res call({Object? type = null, Object? multiplier = null}) {
    return _then(
      _value.copyWith(
            type: null == type
                ? _value.type
                : type // ignore: cast_nullable_to_non_nullable
                      as TileBonusType,
            multiplier: null == multiplier
                ? _value.multiplier
                : multiplier // ignore: cast_nullable_to_non_nullable
                      as double,
          )
          as $Val,
    );
  }
}

/// @nodoc
abstract class _$$TileBonusImplCopyWith<$Res>
    implements $TileBonusCopyWith<$Res> {
  factory _$$TileBonusImplCopyWith(
    _$TileBonusImpl value,
    $Res Function(_$TileBonusImpl) then,
  ) = __$$TileBonusImplCopyWithImpl<$Res>;
  @override
  @useResult
  $Res call({TileBonusType type, double multiplier});
}

/// @nodoc
class __$$TileBonusImplCopyWithImpl<$Res>
    extends _$TileBonusCopyWithImpl<$Res, _$TileBonusImpl>
    implements _$$TileBonusImplCopyWith<$Res> {
  __$$TileBonusImplCopyWithImpl(
    _$TileBonusImpl _value,
    $Res Function(_$TileBonusImpl) _then,
  ) : super(_value, _then);

  /// Create a copy of TileBonus
  /// with the given fields replaced by the non-null parameter values.
  @pragma('vm:prefer-inline')
  @override
  $Res call({Object? type = null, Object? multiplier = null}) {
    return _then(
      _$TileBonusImpl(
        type: null == type
            ? _value.type
            : type // ignore: cast_nullable_to_non_nullable
                  as TileBonusType,
        multiplier: null == multiplier
            ? _value.multiplier
            : multiplier // ignore: cast_nullable_to_non_nullable
                  as double,
      ),
    );
  }
}

/// @nodoc
@JsonSerializable()
class _$TileBonusImpl implements _TileBonus {
  const _$TileBonusImpl({required this.type, required this.multiplier});

  factory _$TileBonusImpl.fromJson(Map<String, dynamic> json) =>
      _$$TileBonusImplFromJson(json);

  @override
  final TileBonusType type;
  @override
  final double multiplier;

  @override
  String toString() {
    return 'TileBonus(type: $type, multiplier: $multiplier)';
  }

  @override
  bool operator ==(Object other) {
    return identical(this, other) ||
        (other.runtimeType == runtimeType &&
            other is _$TileBonusImpl &&
            (identical(other.type, type) || other.type == type) &&
            (identical(other.multiplier, multiplier) ||
                other.multiplier == multiplier));
  }

  @JsonKey(includeFromJson: false, includeToJson: false)
  @override
  int get hashCode => Object.hash(runtimeType, type, multiplier);

  /// Create a copy of TileBonus
  /// with the given fields replaced by the non-null parameter values.
  @JsonKey(includeFromJson: false, includeToJson: false)
  @override
  @pragma('vm:prefer-inline')
  _$$TileBonusImplCopyWith<_$TileBonusImpl> get copyWith =>
      __$$TileBonusImplCopyWithImpl<_$TileBonusImpl>(this, _$identity);

  @override
  Map<String, dynamic> toJson() {
    return _$$TileBonusImplToJson(this);
  }
}

abstract class _TileBonus implements TileBonus {
  const factory _TileBonus({
    required final TileBonusType type,
    required final double multiplier,
  }) = _$TileBonusImpl;

  factory _TileBonus.fromJson(Map<String, dynamic> json) =
      _$TileBonusImpl.fromJson;

  @override
  TileBonusType get type;
  @override
  double get multiplier;

  /// Create a copy of TileBonus
  /// with the given fields replaced by the non-null parameter values.
  @override
  @JsonKey(includeFromJson: false, includeToJson: false)
  _$$TileBonusImplCopyWith<_$TileBonusImpl> get copyWith =>
      throw _privateConstructorUsedError;
}

// coverage:ignore-file
// GENERATED CODE - DO NOT MODIFY BY HAND
// ignore_for_file: type=lint
// ignore_for_file: unused_element, deprecated_member_use, deprecated_member_use_from_same_package, use_function_type_syntax_for_parameters, unnecessary_const, avoid_init_to_null, invalid_override_different_default_values_named, prefer_expression_function_bodies, annotate_overrides, invalid_annotation_target, unnecessary_question_mark

part of 'formed_word.dart';

// **************************************************************************
// FreezedGenerator
// **************************************************************************

T _$identity<T>(T value) => value;

final _privateConstructorUsedError = UnsupportedError(
  'It seems like you constructed your class using `MyClass._()`. This constructor is only meant to be used by freezed and you are not supposed to need it nor use it.\nPlease check the documentation here for more information: https://github.com/rrousselGit/freezed#adding-getters-and-methods-to-our-models',
);

FormedWord _$FormedWordFromJson(Map<String, dynamic> json) {
  return _FormedWord.fromJson(json);
}

/// @nodoc
mixin _$FormedWord {
  List<Tile> get tiles => throw _privateConstructorUsedError;

  /// Serializes this FormedWord to a JSON map.
  Map<String, dynamic> toJson() => throw _privateConstructorUsedError;

  /// Create a copy of FormedWord
  /// with the given fields replaced by the non-null parameter values.
  @JsonKey(includeFromJson: false, includeToJson: false)
  $FormedWordCopyWith<FormedWord> get copyWith =>
      throw _privateConstructorUsedError;
}

/// @nodoc
abstract class $FormedWordCopyWith<$Res> {
  factory $FormedWordCopyWith(
    FormedWord value,
    $Res Function(FormedWord) then,
  ) = _$FormedWordCopyWithImpl<$Res, FormedWord>;
  @useResult
  $Res call({List<Tile> tiles});
}

/// @nodoc
class _$FormedWordCopyWithImpl<$Res, $Val extends FormedWord>
    implements $FormedWordCopyWith<$Res> {
  _$FormedWordCopyWithImpl(this._value, this._then);

  // ignore: unused_field
  final $Val _value;
  // ignore: unused_field
  final $Res Function($Val) _then;

  /// Create a copy of FormedWord
  /// with the given fields replaced by the non-null parameter values.
  @pragma('vm:prefer-inline')
  @override
  $Res call({Object? tiles = null}) {
    return _then(
      _value.copyWith(
            tiles: null == tiles
                ? _value.tiles
                : tiles // ignore: cast_nullable_to_non_nullable
                      as List<Tile>,
          )
          as $Val,
    );
  }
}

/// @nodoc
abstract class _$$FormedWordImplCopyWith<$Res>
    implements $FormedWordCopyWith<$Res> {
  factory _$$FormedWordImplCopyWith(
    _$FormedWordImpl value,
    $Res Function(_$FormedWordImpl) then,
  ) = __$$FormedWordImplCopyWithImpl<$Res>;
  @override
  @useResult
  $Res call({List<Tile> tiles});
}

/// @nodoc
class __$$FormedWordImplCopyWithImpl<$Res>
    extends _$FormedWordCopyWithImpl<$Res, _$FormedWordImpl>
    implements _$$FormedWordImplCopyWith<$Res> {
  __$$FormedWordImplCopyWithImpl(
    _$FormedWordImpl _value,
    $Res Function(_$FormedWordImpl) _then,
  ) : super(_value, _then);

  /// Create a copy of FormedWord
  /// with the given fields replaced by the non-null parameter values.
  @pragma('vm:prefer-inline')
  @override
  $Res call({Object? tiles = null}) {
    return _then(
      _$FormedWordImpl(
        tiles: null == tiles
            ? _value._tiles
            : tiles // ignore: cast_nullable_to_non_nullable
                  as List<Tile>,
      ),
    );
  }
}

/// @nodoc
@JsonSerializable()
class _$FormedWordImpl extends _FormedWord {
  const _$FormedWordImpl({required final List<Tile> tiles})
    : _tiles = tiles,
      super._();

  factory _$FormedWordImpl.fromJson(Map<String, dynamic> json) =>
      _$$FormedWordImplFromJson(json);

  final List<Tile> _tiles;
  @override
  List<Tile> get tiles {
    if (_tiles is EqualUnmodifiableListView) return _tiles;
    // ignore: implicit_dynamic_type
    return EqualUnmodifiableListView(_tiles);
  }

  @override
  String toString() {
    return 'FormedWord(tiles: $tiles)';
  }

  @override
  bool operator ==(Object other) {
    return identical(this, other) ||
        (other.runtimeType == runtimeType &&
            other is _$FormedWordImpl &&
            const DeepCollectionEquality().equals(other._tiles, _tiles));
  }

  @JsonKey(includeFromJson: false, includeToJson: false)
  @override
  int get hashCode =>
      Object.hash(runtimeType, const DeepCollectionEquality().hash(_tiles));

  /// Create a copy of FormedWord
  /// with the given fields replaced by the non-null parameter values.
  @JsonKey(includeFromJson: false, includeToJson: false)
  @override
  @pragma('vm:prefer-inline')
  _$$FormedWordImplCopyWith<_$FormedWordImpl> get copyWith =>
      __$$FormedWordImplCopyWithImpl<_$FormedWordImpl>(this, _$identity);

  @override
  Map<String, dynamic> toJson() {
    return _$$FormedWordImplToJson(this);
  }
}

abstract class _FormedWord extends FormedWord {
  const factory _FormedWord({required final List<Tile> tiles}) =
      _$FormedWordImpl;
  const _FormedWord._() : super._();

  factory _FormedWord.fromJson(Map<String, dynamic> json) =
      _$FormedWordImpl.fromJson;

  @override
  List<Tile> get tiles;

  /// Create a copy of FormedWord
  /// with the given fields replaced by the non-null parameter values.
  @override
  @JsonKey(includeFromJson: false, includeToJson: false)
  _$$FormedWordImplCopyWith<_$FormedWordImpl> get copyWith =>
      throw _privateConstructorUsedError;
}

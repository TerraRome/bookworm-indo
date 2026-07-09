// coverage:ignore-file
// GENERATED CODE - DO NOT MODIFY BY HAND
// ignore_for_file: type=lint
// ignore_for_file: unused_element, deprecated_member_use, deprecated_member_use_from_same_package, use_function_type_syntax_for_parameters, unnecessary_const, avoid_init_to_null, invalid_override_different_default_values_named, prefer_expression_function_bodies, annotate_overrides, invalid_annotation_target, unnecessary_question_mark

part of 'letter.dart';

// **************************************************************************
// FreezedGenerator
// **************************************************************************

T _$identity<T>(T value) => value;

final _privateConstructorUsedError = UnsupportedError(
  'It seems like you constructed your class using `MyClass._()`. This constructor is only meant to be used by freezed and you are not supposed to need it nor use it.\nPlease check the documentation here for more information: https://github.com/rrousselGit/freezed#adding-getters-and-methods-to-our-models',
);

Letter _$LetterFromJson(Map<String, dynamic> json) {
  return _Letter.fromJson(json);
}

/// @nodoc
mixin _$Letter {
  String get character => throw _privateConstructorUsedError;
  LetterRarity get rarity => throw _privateConstructorUsedError;

  /// Serializes this Letter to a JSON map.
  Map<String, dynamic> toJson() => throw _privateConstructorUsedError;

  /// Create a copy of Letter
  /// with the given fields replaced by the non-null parameter values.
  @JsonKey(includeFromJson: false, includeToJson: false)
  $LetterCopyWith<Letter> get copyWith => throw _privateConstructorUsedError;
}

/// @nodoc
abstract class $LetterCopyWith<$Res> {
  factory $LetterCopyWith(Letter value, $Res Function(Letter) then) =
      _$LetterCopyWithImpl<$Res, Letter>;
  @useResult
  $Res call({String character, LetterRarity rarity});
}

/// @nodoc
class _$LetterCopyWithImpl<$Res, $Val extends Letter>
    implements $LetterCopyWith<$Res> {
  _$LetterCopyWithImpl(this._value, this._then);

  // ignore: unused_field
  final $Val _value;
  // ignore: unused_field
  final $Res Function($Val) _then;

  /// Create a copy of Letter
  /// with the given fields replaced by the non-null parameter values.
  @pragma('vm:prefer-inline')
  @override
  $Res call({Object? character = null, Object? rarity = null}) {
    return _then(
      _value.copyWith(
            character: null == character
                ? _value.character
                : character // ignore: cast_nullable_to_non_nullable
                      as String,
            rarity: null == rarity
                ? _value.rarity
                : rarity // ignore: cast_nullable_to_non_nullable
                      as LetterRarity,
          )
          as $Val,
    );
  }
}

/// @nodoc
abstract class _$$LetterImplCopyWith<$Res> implements $LetterCopyWith<$Res> {
  factory _$$LetterImplCopyWith(
    _$LetterImpl value,
    $Res Function(_$LetterImpl) then,
  ) = __$$LetterImplCopyWithImpl<$Res>;
  @override
  @useResult
  $Res call({String character, LetterRarity rarity});
}

/// @nodoc
class __$$LetterImplCopyWithImpl<$Res>
    extends _$LetterCopyWithImpl<$Res, _$LetterImpl>
    implements _$$LetterImplCopyWith<$Res> {
  __$$LetterImplCopyWithImpl(
    _$LetterImpl _value,
    $Res Function(_$LetterImpl) _then,
  ) : super(_value, _then);

  /// Create a copy of Letter
  /// with the given fields replaced by the non-null parameter values.
  @pragma('vm:prefer-inline')
  @override
  $Res call({Object? character = null, Object? rarity = null}) {
    return _then(
      _$LetterImpl(
        character: null == character
            ? _value.character
            : character // ignore: cast_nullable_to_non_nullable
                  as String,
        rarity: null == rarity
            ? _value.rarity
            : rarity // ignore: cast_nullable_to_non_nullable
                  as LetterRarity,
      ),
    );
  }
}

/// @nodoc
@JsonSerializable()
class _$LetterImpl implements _Letter {
  const _$LetterImpl({required this.character, required this.rarity});

  factory _$LetterImpl.fromJson(Map<String, dynamic> json) =>
      _$$LetterImplFromJson(json);

  @override
  final String character;
  @override
  final LetterRarity rarity;

  @override
  String toString() {
    return 'Letter(character: $character, rarity: $rarity)';
  }

  @override
  bool operator ==(Object other) {
    return identical(this, other) ||
        (other.runtimeType == runtimeType &&
            other is _$LetterImpl &&
            (identical(other.character, character) ||
                other.character == character) &&
            (identical(other.rarity, rarity) || other.rarity == rarity));
  }

  @JsonKey(includeFromJson: false, includeToJson: false)
  @override
  int get hashCode => Object.hash(runtimeType, character, rarity);

  /// Create a copy of Letter
  /// with the given fields replaced by the non-null parameter values.
  @JsonKey(includeFromJson: false, includeToJson: false)
  @override
  @pragma('vm:prefer-inline')
  _$$LetterImplCopyWith<_$LetterImpl> get copyWith =>
      __$$LetterImplCopyWithImpl<_$LetterImpl>(this, _$identity);

  @override
  Map<String, dynamic> toJson() {
    return _$$LetterImplToJson(this);
  }
}

abstract class _Letter implements Letter {
  const factory _Letter({
    required final String character,
    required final LetterRarity rarity,
  }) = _$LetterImpl;

  factory _Letter.fromJson(Map<String, dynamic> json) = _$LetterImpl.fromJson;

  @override
  String get character;
  @override
  LetterRarity get rarity;

  /// Create a copy of Letter
  /// with the given fields replaced by the non-null parameter values.
  @override
  @JsonKey(includeFromJson: false, includeToJson: false)
  _$$LetterImplCopyWith<_$LetterImpl> get copyWith =>
      throw _privateConstructorUsedError;
}

// coverage:ignore-file
// GENERATED CODE - DO NOT MODIFY BY HAND
// ignore_for_file: type=lint
// ignore_for_file: unused_element, deprecated_member_use, deprecated_member_use_from_same_package, use_function_type_syntax_for_parameters, unnecessary_const, avoid_init_to_null, invalid_override_different_default_values_named, prefer_expression_function_bodies, annotate_overrides, invalid_annotation_target, unnecessary_question_mark

part of 'word_result.dart';

// **************************************************************************
// FreezedGenerator
// **************************************************************************

T _$identity<T>(T value) => value;

final _privateConstructorUsedError = UnsupportedError(
  'It seems like you constructed your class using `MyClass._()`. This constructor is only meant to be used by freezed and you are not supposed to need it nor use it.\nPlease check the documentation here for more information: https://github.com/rrousselGit/freezed#adding-getters-and-methods-to-our-models',
);

/// @nodoc
mixin _$WordResult {
  WordValidationResult get validation => throw _privateConstructorUsedError;
  DamageBreakdown? get damage => throw _privateConstructorUsedError;
  int get score => throw _privateConstructorUsedError;
  int get newCombo => throw _privateConstructorUsedError;

  /// Create a copy of WordResult
  /// with the given fields replaced by the non-null parameter values.
  @JsonKey(includeFromJson: false, includeToJson: false)
  $WordResultCopyWith<WordResult> get copyWith =>
      throw _privateConstructorUsedError;
}

/// @nodoc
abstract class $WordResultCopyWith<$Res> {
  factory $WordResultCopyWith(
    WordResult value,
    $Res Function(WordResult) then,
  ) = _$WordResultCopyWithImpl<$Res, WordResult>;
  @useResult
  $Res call({
    WordValidationResult validation,
    DamageBreakdown? damage,
    int score,
    int newCombo,
  });

  $WordValidationResultCopyWith<$Res> get validation;
  $DamageBreakdownCopyWith<$Res>? get damage;
}

/// @nodoc
class _$WordResultCopyWithImpl<$Res, $Val extends WordResult>
    implements $WordResultCopyWith<$Res> {
  _$WordResultCopyWithImpl(this._value, this._then);

  // ignore: unused_field
  final $Val _value;
  // ignore: unused_field
  final $Res Function($Val) _then;

  /// Create a copy of WordResult
  /// with the given fields replaced by the non-null parameter values.
  @pragma('vm:prefer-inline')
  @override
  $Res call({
    Object? validation = null,
    Object? damage = freezed,
    Object? score = null,
    Object? newCombo = null,
  }) {
    return _then(
      _value.copyWith(
            validation: null == validation
                ? _value.validation
                : validation // ignore: cast_nullable_to_non_nullable
                      as WordValidationResult,
            damage: freezed == damage
                ? _value.damage
                : damage // ignore: cast_nullable_to_non_nullable
                      as DamageBreakdown?,
            score: null == score
                ? _value.score
                : score // ignore: cast_nullable_to_non_nullable
                      as int,
            newCombo: null == newCombo
                ? _value.newCombo
                : newCombo // ignore: cast_nullable_to_non_nullable
                      as int,
          )
          as $Val,
    );
  }

  /// Create a copy of WordResult
  /// with the given fields replaced by the non-null parameter values.
  @override
  @pragma('vm:prefer-inline')
  $WordValidationResultCopyWith<$Res> get validation {
    return $WordValidationResultCopyWith<$Res>(_value.validation, (value) {
      return _then(_value.copyWith(validation: value) as $Val);
    });
  }

  /// Create a copy of WordResult
  /// with the given fields replaced by the non-null parameter values.
  @override
  @pragma('vm:prefer-inline')
  $DamageBreakdownCopyWith<$Res>? get damage {
    if (_value.damage == null) {
      return null;
    }

    return $DamageBreakdownCopyWith<$Res>(_value.damage!, (value) {
      return _then(_value.copyWith(damage: value) as $Val);
    });
  }
}

/// @nodoc
abstract class _$$WordResultImplCopyWith<$Res>
    implements $WordResultCopyWith<$Res> {
  factory _$$WordResultImplCopyWith(
    _$WordResultImpl value,
    $Res Function(_$WordResultImpl) then,
  ) = __$$WordResultImplCopyWithImpl<$Res>;
  @override
  @useResult
  $Res call({
    WordValidationResult validation,
    DamageBreakdown? damage,
    int score,
    int newCombo,
  });

  @override
  $WordValidationResultCopyWith<$Res> get validation;
  @override
  $DamageBreakdownCopyWith<$Res>? get damage;
}

/// @nodoc
class __$$WordResultImplCopyWithImpl<$Res>
    extends _$WordResultCopyWithImpl<$Res, _$WordResultImpl>
    implements _$$WordResultImplCopyWith<$Res> {
  __$$WordResultImplCopyWithImpl(
    _$WordResultImpl _value,
    $Res Function(_$WordResultImpl) _then,
  ) : super(_value, _then);

  /// Create a copy of WordResult
  /// with the given fields replaced by the non-null parameter values.
  @pragma('vm:prefer-inline')
  @override
  $Res call({
    Object? validation = null,
    Object? damage = freezed,
    Object? score = null,
    Object? newCombo = null,
  }) {
    return _then(
      _$WordResultImpl(
        validation: null == validation
            ? _value.validation
            : validation // ignore: cast_nullable_to_non_nullable
                  as WordValidationResult,
        damage: freezed == damage
            ? _value.damage
            : damage // ignore: cast_nullable_to_non_nullable
                  as DamageBreakdown?,
        score: null == score
            ? _value.score
            : score // ignore: cast_nullable_to_non_nullable
                  as int,
        newCombo: null == newCombo
            ? _value.newCombo
            : newCombo // ignore: cast_nullable_to_non_nullable
                  as int,
      ),
    );
  }
}

/// @nodoc

class _$WordResultImpl implements _WordResult {
  const _$WordResultImpl({
    required this.validation,
    this.damage = null,
    this.score = 0,
    this.newCombo = 0,
  });

  @override
  final WordValidationResult validation;
  @override
  @JsonKey()
  final DamageBreakdown? damage;
  @override
  @JsonKey()
  final int score;
  @override
  @JsonKey()
  final int newCombo;

  @override
  String toString() {
    return 'WordResult(validation: $validation, damage: $damage, score: $score, newCombo: $newCombo)';
  }

  @override
  bool operator ==(Object other) {
    return identical(this, other) ||
        (other.runtimeType == runtimeType &&
            other is _$WordResultImpl &&
            (identical(other.validation, validation) ||
                other.validation == validation) &&
            (identical(other.damage, damage) || other.damage == damage) &&
            (identical(other.score, score) || other.score == score) &&
            (identical(other.newCombo, newCombo) ||
                other.newCombo == newCombo));
  }

  @override
  int get hashCode =>
      Object.hash(runtimeType, validation, damage, score, newCombo);

  /// Create a copy of WordResult
  /// with the given fields replaced by the non-null parameter values.
  @JsonKey(includeFromJson: false, includeToJson: false)
  @override
  @pragma('vm:prefer-inline')
  _$$WordResultImplCopyWith<_$WordResultImpl> get copyWith =>
      __$$WordResultImplCopyWithImpl<_$WordResultImpl>(this, _$identity);
}

abstract class _WordResult implements WordResult {
  const factory _WordResult({
    required final WordValidationResult validation,
    final DamageBreakdown? damage,
    final int score,
    final int newCombo,
  }) = _$WordResultImpl;

  @override
  WordValidationResult get validation;
  @override
  DamageBreakdown? get damage;
  @override
  int get score;
  @override
  int get newCombo;

  /// Create a copy of WordResult
  /// with the given fields replaced by the non-null parameter values.
  @override
  @JsonKey(includeFromJson: false, includeToJson: false)
  _$$WordResultImplCopyWith<_$WordResultImpl> get copyWith =>
      throw _privateConstructorUsedError;
}

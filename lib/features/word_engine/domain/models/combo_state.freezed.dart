// coverage:ignore-file
// GENERATED CODE - DO NOT MODIFY BY HAND
// ignore_for_file: type=lint
// ignore_for_file: unused_element, deprecated_member_use, deprecated_member_use_from_same_package, use_function_type_syntax_for_parameters, unnecessary_const, avoid_init_to_null, invalid_override_different_default_values_named, prefer_expression_function_bodies, annotate_overrides, invalid_annotation_target, unnecessary_question_mark

part of 'combo_state.dart';

// **************************************************************************
// FreezedGenerator
// **************************************************************************

T _$identity<T>(T value) => value;

final _privateConstructorUsedError = UnsupportedError(
  'It seems like you constructed your class using `MyClass._()`. This constructor is only meant to be used by freezed and you are not supposed to need it nor use it.\nPlease check the documentation here for more information: https://github.com/rrousselGit/freezed#adding-getters-and-methods-to-our-models',
);

/// @nodoc
mixin _$ComboState {
  int get streak => throw _privateConstructorUsedError;
  int get maxStreak => throw _privateConstructorUsedError;

  /// Create a copy of ComboState
  /// with the given fields replaced by the non-null parameter values.
  @JsonKey(includeFromJson: false, includeToJson: false)
  $ComboStateCopyWith<ComboState> get copyWith =>
      throw _privateConstructorUsedError;
}

/// @nodoc
abstract class $ComboStateCopyWith<$Res> {
  factory $ComboStateCopyWith(
    ComboState value,
    $Res Function(ComboState) then,
  ) = _$ComboStateCopyWithImpl<$Res, ComboState>;
  @useResult
  $Res call({int streak, int maxStreak});
}

/// @nodoc
class _$ComboStateCopyWithImpl<$Res, $Val extends ComboState>
    implements $ComboStateCopyWith<$Res> {
  _$ComboStateCopyWithImpl(this._value, this._then);

  // ignore: unused_field
  final $Val _value;
  // ignore: unused_field
  final $Res Function($Val) _then;

  /// Create a copy of ComboState
  /// with the given fields replaced by the non-null parameter values.
  @pragma('vm:prefer-inline')
  @override
  $Res call({Object? streak = null, Object? maxStreak = null}) {
    return _then(
      _value.copyWith(
            streak: null == streak
                ? _value.streak
                : streak // ignore: cast_nullable_to_non_nullable
                      as int,
            maxStreak: null == maxStreak
                ? _value.maxStreak
                : maxStreak // ignore: cast_nullable_to_non_nullable
                      as int,
          )
          as $Val,
    );
  }
}

/// @nodoc
abstract class _$$ComboStateImplCopyWith<$Res>
    implements $ComboStateCopyWith<$Res> {
  factory _$$ComboStateImplCopyWith(
    _$ComboStateImpl value,
    $Res Function(_$ComboStateImpl) then,
  ) = __$$ComboStateImplCopyWithImpl<$Res>;
  @override
  @useResult
  $Res call({int streak, int maxStreak});
}

/// @nodoc
class __$$ComboStateImplCopyWithImpl<$Res>
    extends _$ComboStateCopyWithImpl<$Res, _$ComboStateImpl>
    implements _$$ComboStateImplCopyWith<$Res> {
  __$$ComboStateImplCopyWithImpl(
    _$ComboStateImpl _value,
    $Res Function(_$ComboStateImpl) _then,
  ) : super(_value, _then);

  /// Create a copy of ComboState
  /// with the given fields replaced by the non-null parameter values.
  @pragma('vm:prefer-inline')
  @override
  $Res call({Object? streak = null, Object? maxStreak = null}) {
    return _then(
      _$ComboStateImpl(
        streak: null == streak
            ? _value.streak
            : streak // ignore: cast_nullable_to_non_nullable
                  as int,
        maxStreak: null == maxStreak
            ? _value.maxStreak
            : maxStreak // ignore: cast_nullable_to_non_nullable
                  as int,
      ),
    );
  }
}

/// @nodoc

class _$ComboStateImpl extends _ComboState {
  const _$ComboStateImpl({this.streak = 0, this.maxStreak = 0}) : super._();

  @override
  @JsonKey()
  final int streak;
  @override
  @JsonKey()
  final int maxStreak;

  @override
  String toString() {
    return 'ComboState(streak: $streak, maxStreak: $maxStreak)';
  }

  @override
  bool operator ==(Object other) {
    return identical(this, other) ||
        (other.runtimeType == runtimeType &&
            other is _$ComboStateImpl &&
            (identical(other.streak, streak) || other.streak == streak) &&
            (identical(other.maxStreak, maxStreak) ||
                other.maxStreak == maxStreak));
  }

  @override
  int get hashCode => Object.hash(runtimeType, streak, maxStreak);

  /// Create a copy of ComboState
  /// with the given fields replaced by the non-null parameter values.
  @JsonKey(includeFromJson: false, includeToJson: false)
  @override
  @pragma('vm:prefer-inline')
  _$$ComboStateImplCopyWith<_$ComboStateImpl> get copyWith =>
      __$$ComboStateImplCopyWithImpl<_$ComboStateImpl>(this, _$identity);
}

abstract class _ComboState extends ComboState {
  const factory _ComboState({final int streak, final int maxStreak}) =
      _$ComboStateImpl;
  const _ComboState._() : super._();

  @override
  int get streak;
  @override
  int get maxStreak;

  /// Create a copy of ComboState
  /// with the given fields replaced by the non-null parameter values.
  @override
  @JsonKey(includeFromJson: false, includeToJson: false)
  _$$ComboStateImplCopyWith<_$ComboStateImpl> get copyWith =>
      throw _privateConstructorUsedError;
}

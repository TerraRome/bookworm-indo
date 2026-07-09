// coverage:ignore-file
// GENERATED CODE - DO NOT MODIFY BY HAND
// ignore_for_file: type=lint
// ignore_for_file: unused_element, deprecated_member_use, deprecated_member_use_from_same_package, use_function_type_syntax_for_parameters, unnecessary_const, avoid_init_to_null, invalid_override_different_default_values_named, prefer_expression_function_bodies, annotate_overrides, invalid_annotation_target, unnecessary_question_mark

part of 'word_validation_result.dart';

// **************************************************************************
// FreezedGenerator
// **************************************************************************

T _$identity<T>(T value) => value;

final _privateConstructorUsedError = UnsupportedError(
  'It seems like you constructed your class using `MyClass._()`. This constructor is only meant to be used by freezed and you are not supposed to need it nor use it.\nPlease check the documentation here for more information: https://github.com/rrousselGit/freezed#adding-getters-and-methods-to-our-models',
);

/// @nodoc
mixin _$WordValidationResult {
  @optionalTypeArgs
  TResult when<TResult extends Object?>({
    required TResult Function() valid,
    required TResult Function() notInDictionary,
    required TResult Function() duplicate,
    required TResult Function() tooShort,
  }) => throw _privateConstructorUsedError;
  @optionalTypeArgs
  TResult? whenOrNull<TResult extends Object?>({
    TResult? Function()? valid,
    TResult? Function()? notInDictionary,
    TResult? Function()? duplicate,
    TResult? Function()? tooShort,
  }) => throw _privateConstructorUsedError;
  @optionalTypeArgs
  TResult maybeWhen<TResult extends Object?>({
    TResult Function()? valid,
    TResult Function()? notInDictionary,
    TResult Function()? duplicate,
    TResult Function()? tooShort,
    required TResult orElse(),
  }) => throw _privateConstructorUsedError;
  @optionalTypeArgs
  TResult map<TResult extends Object?>({
    required TResult Function(Valid value) valid,
    required TResult Function(NotInDictionary value) notInDictionary,
    required TResult Function(Duplicate value) duplicate,
    required TResult Function(TooShort value) tooShort,
  }) => throw _privateConstructorUsedError;
  @optionalTypeArgs
  TResult? mapOrNull<TResult extends Object?>({
    TResult? Function(Valid value)? valid,
    TResult? Function(NotInDictionary value)? notInDictionary,
    TResult? Function(Duplicate value)? duplicate,
    TResult? Function(TooShort value)? tooShort,
  }) => throw _privateConstructorUsedError;
  @optionalTypeArgs
  TResult maybeMap<TResult extends Object?>({
    TResult Function(Valid value)? valid,
    TResult Function(NotInDictionary value)? notInDictionary,
    TResult Function(Duplicate value)? duplicate,
    TResult Function(TooShort value)? tooShort,
    required TResult orElse(),
  }) => throw _privateConstructorUsedError;
}

/// @nodoc
abstract class $WordValidationResultCopyWith<$Res> {
  factory $WordValidationResultCopyWith(
    WordValidationResult value,
    $Res Function(WordValidationResult) then,
  ) = _$WordValidationResultCopyWithImpl<$Res, WordValidationResult>;
}

/// @nodoc
class _$WordValidationResultCopyWithImpl<
  $Res,
  $Val extends WordValidationResult
>
    implements $WordValidationResultCopyWith<$Res> {
  _$WordValidationResultCopyWithImpl(this._value, this._then);

  // ignore: unused_field
  final $Val _value;
  // ignore: unused_field
  final $Res Function($Val) _then;

  /// Create a copy of WordValidationResult
  /// with the given fields replaced by the non-null parameter values.
}

/// @nodoc
abstract class _$$ValidImplCopyWith<$Res> {
  factory _$$ValidImplCopyWith(
    _$ValidImpl value,
    $Res Function(_$ValidImpl) then,
  ) = __$$ValidImplCopyWithImpl<$Res>;
}

/// @nodoc
class __$$ValidImplCopyWithImpl<$Res>
    extends _$WordValidationResultCopyWithImpl<$Res, _$ValidImpl>
    implements _$$ValidImplCopyWith<$Res> {
  __$$ValidImplCopyWithImpl(
    _$ValidImpl _value,
    $Res Function(_$ValidImpl) _then,
  ) : super(_value, _then);

  /// Create a copy of WordValidationResult
  /// with the given fields replaced by the non-null parameter values.
}

/// @nodoc

class _$ValidImpl implements Valid {
  const _$ValidImpl();

  @override
  String toString() {
    return 'WordValidationResult.valid()';
  }

  @override
  bool operator ==(Object other) {
    return identical(this, other) ||
        (other.runtimeType == runtimeType && other is _$ValidImpl);
  }

  @override
  int get hashCode => runtimeType.hashCode;

  @override
  @optionalTypeArgs
  TResult when<TResult extends Object?>({
    required TResult Function() valid,
    required TResult Function() notInDictionary,
    required TResult Function() duplicate,
    required TResult Function() tooShort,
  }) {
    return valid();
  }

  @override
  @optionalTypeArgs
  TResult? whenOrNull<TResult extends Object?>({
    TResult? Function()? valid,
    TResult? Function()? notInDictionary,
    TResult? Function()? duplicate,
    TResult? Function()? tooShort,
  }) {
    return valid?.call();
  }

  @override
  @optionalTypeArgs
  TResult maybeWhen<TResult extends Object?>({
    TResult Function()? valid,
    TResult Function()? notInDictionary,
    TResult Function()? duplicate,
    TResult Function()? tooShort,
    required TResult orElse(),
  }) {
    if (valid != null) {
      return valid();
    }
    return orElse();
  }

  @override
  @optionalTypeArgs
  TResult map<TResult extends Object?>({
    required TResult Function(Valid value) valid,
    required TResult Function(NotInDictionary value) notInDictionary,
    required TResult Function(Duplicate value) duplicate,
    required TResult Function(TooShort value) tooShort,
  }) {
    return valid(this);
  }

  @override
  @optionalTypeArgs
  TResult? mapOrNull<TResult extends Object?>({
    TResult? Function(Valid value)? valid,
    TResult? Function(NotInDictionary value)? notInDictionary,
    TResult? Function(Duplicate value)? duplicate,
    TResult? Function(TooShort value)? tooShort,
  }) {
    return valid?.call(this);
  }

  @override
  @optionalTypeArgs
  TResult maybeMap<TResult extends Object?>({
    TResult Function(Valid value)? valid,
    TResult Function(NotInDictionary value)? notInDictionary,
    TResult Function(Duplicate value)? duplicate,
    TResult Function(TooShort value)? tooShort,
    required TResult orElse(),
  }) {
    if (valid != null) {
      return valid(this);
    }
    return orElse();
  }
}

abstract class Valid implements WordValidationResult {
  const factory Valid() = _$ValidImpl;
}

/// @nodoc
abstract class _$$NotInDictionaryImplCopyWith<$Res> {
  factory _$$NotInDictionaryImplCopyWith(
    _$NotInDictionaryImpl value,
    $Res Function(_$NotInDictionaryImpl) then,
  ) = __$$NotInDictionaryImplCopyWithImpl<$Res>;
}

/// @nodoc
class __$$NotInDictionaryImplCopyWithImpl<$Res>
    extends _$WordValidationResultCopyWithImpl<$Res, _$NotInDictionaryImpl>
    implements _$$NotInDictionaryImplCopyWith<$Res> {
  __$$NotInDictionaryImplCopyWithImpl(
    _$NotInDictionaryImpl _value,
    $Res Function(_$NotInDictionaryImpl) _then,
  ) : super(_value, _then);

  /// Create a copy of WordValidationResult
  /// with the given fields replaced by the non-null parameter values.
}

/// @nodoc

class _$NotInDictionaryImpl implements NotInDictionary {
  const _$NotInDictionaryImpl();

  @override
  String toString() {
    return 'WordValidationResult.notInDictionary()';
  }

  @override
  bool operator ==(Object other) {
    return identical(this, other) ||
        (other.runtimeType == runtimeType && other is _$NotInDictionaryImpl);
  }

  @override
  int get hashCode => runtimeType.hashCode;

  @override
  @optionalTypeArgs
  TResult when<TResult extends Object?>({
    required TResult Function() valid,
    required TResult Function() notInDictionary,
    required TResult Function() duplicate,
    required TResult Function() tooShort,
  }) {
    return notInDictionary();
  }

  @override
  @optionalTypeArgs
  TResult? whenOrNull<TResult extends Object?>({
    TResult? Function()? valid,
    TResult? Function()? notInDictionary,
    TResult? Function()? duplicate,
    TResult? Function()? tooShort,
  }) {
    return notInDictionary?.call();
  }

  @override
  @optionalTypeArgs
  TResult maybeWhen<TResult extends Object?>({
    TResult Function()? valid,
    TResult Function()? notInDictionary,
    TResult Function()? duplicate,
    TResult Function()? tooShort,
    required TResult orElse(),
  }) {
    if (notInDictionary != null) {
      return notInDictionary();
    }
    return orElse();
  }

  @override
  @optionalTypeArgs
  TResult map<TResult extends Object?>({
    required TResult Function(Valid value) valid,
    required TResult Function(NotInDictionary value) notInDictionary,
    required TResult Function(Duplicate value) duplicate,
    required TResult Function(TooShort value) tooShort,
  }) {
    return notInDictionary(this);
  }

  @override
  @optionalTypeArgs
  TResult? mapOrNull<TResult extends Object?>({
    TResult? Function(Valid value)? valid,
    TResult? Function(NotInDictionary value)? notInDictionary,
    TResult? Function(Duplicate value)? duplicate,
    TResult? Function(TooShort value)? tooShort,
  }) {
    return notInDictionary?.call(this);
  }

  @override
  @optionalTypeArgs
  TResult maybeMap<TResult extends Object?>({
    TResult Function(Valid value)? valid,
    TResult Function(NotInDictionary value)? notInDictionary,
    TResult Function(Duplicate value)? duplicate,
    TResult Function(TooShort value)? tooShort,
    required TResult orElse(),
  }) {
    if (notInDictionary != null) {
      return notInDictionary(this);
    }
    return orElse();
  }
}

abstract class NotInDictionary implements WordValidationResult {
  const factory NotInDictionary() = _$NotInDictionaryImpl;
}

/// @nodoc
abstract class _$$DuplicateImplCopyWith<$Res> {
  factory _$$DuplicateImplCopyWith(
    _$DuplicateImpl value,
    $Res Function(_$DuplicateImpl) then,
  ) = __$$DuplicateImplCopyWithImpl<$Res>;
}

/// @nodoc
class __$$DuplicateImplCopyWithImpl<$Res>
    extends _$WordValidationResultCopyWithImpl<$Res, _$DuplicateImpl>
    implements _$$DuplicateImplCopyWith<$Res> {
  __$$DuplicateImplCopyWithImpl(
    _$DuplicateImpl _value,
    $Res Function(_$DuplicateImpl) _then,
  ) : super(_value, _then);

  /// Create a copy of WordValidationResult
  /// with the given fields replaced by the non-null parameter values.
}

/// @nodoc

class _$DuplicateImpl implements Duplicate {
  const _$DuplicateImpl();

  @override
  String toString() {
    return 'WordValidationResult.duplicate()';
  }

  @override
  bool operator ==(Object other) {
    return identical(this, other) ||
        (other.runtimeType == runtimeType && other is _$DuplicateImpl);
  }

  @override
  int get hashCode => runtimeType.hashCode;

  @override
  @optionalTypeArgs
  TResult when<TResult extends Object?>({
    required TResult Function() valid,
    required TResult Function() notInDictionary,
    required TResult Function() duplicate,
    required TResult Function() tooShort,
  }) {
    return duplicate();
  }

  @override
  @optionalTypeArgs
  TResult? whenOrNull<TResult extends Object?>({
    TResult? Function()? valid,
    TResult? Function()? notInDictionary,
    TResult? Function()? duplicate,
    TResult? Function()? tooShort,
  }) {
    return duplicate?.call();
  }

  @override
  @optionalTypeArgs
  TResult maybeWhen<TResult extends Object?>({
    TResult Function()? valid,
    TResult Function()? notInDictionary,
    TResult Function()? duplicate,
    TResult Function()? tooShort,
    required TResult orElse(),
  }) {
    if (duplicate != null) {
      return duplicate();
    }
    return orElse();
  }

  @override
  @optionalTypeArgs
  TResult map<TResult extends Object?>({
    required TResult Function(Valid value) valid,
    required TResult Function(NotInDictionary value) notInDictionary,
    required TResult Function(Duplicate value) duplicate,
    required TResult Function(TooShort value) tooShort,
  }) {
    return duplicate(this);
  }

  @override
  @optionalTypeArgs
  TResult? mapOrNull<TResult extends Object?>({
    TResult? Function(Valid value)? valid,
    TResult? Function(NotInDictionary value)? notInDictionary,
    TResult? Function(Duplicate value)? duplicate,
    TResult? Function(TooShort value)? tooShort,
  }) {
    return duplicate?.call(this);
  }

  @override
  @optionalTypeArgs
  TResult maybeMap<TResult extends Object?>({
    TResult Function(Valid value)? valid,
    TResult Function(NotInDictionary value)? notInDictionary,
    TResult Function(Duplicate value)? duplicate,
    TResult Function(TooShort value)? tooShort,
    required TResult orElse(),
  }) {
    if (duplicate != null) {
      return duplicate(this);
    }
    return orElse();
  }
}

abstract class Duplicate implements WordValidationResult {
  const factory Duplicate() = _$DuplicateImpl;
}

/// @nodoc
abstract class _$$TooShortImplCopyWith<$Res> {
  factory _$$TooShortImplCopyWith(
    _$TooShortImpl value,
    $Res Function(_$TooShortImpl) then,
  ) = __$$TooShortImplCopyWithImpl<$Res>;
}

/// @nodoc
class __$$TooShortImplCopyWithImpl<$Res>
    extends _$WordValidationResultCopyWithImpl<$Res, _$TooShortImpl>
    implements _$$TooShortImplCopyWith<$Res> {
  __$$TooShortImplCopyWithImpl(
    _$TooShortImpl _value,
    $Res Function(_$TooShortImpl) _then,
  ) : super(_value, _then);

  /// Create a copy of WordValidationResult
  /// with the given fields replaced by the non-null parameter values.
}

/// @nodoc

class _$TooShortImpl implements TooShort {
  const _$TooShortImpl();

  @override
  String toString() {
    return 'WordValidationResult.tooShort()';
  }

  @override
  bool operator ==(Object other) {
    return identical(this, other) ||
        (other.runtimeType == runtimeType && other is _$TooShortImpl);
  }

  @override
  int get hashCode => runtimeType.hashCode;

  @override
  @optionalTypeArgs
  TResult when<TResult extends Object?>({
    required TResult Function() valid,
    required TResult Function() notInDictionary,
    required TResult Function() duplicate,
    required TResult Function() tooShort,
  }) {
    return tooShort();
  }

  @override
  @optionalTypeArgs
  TResult? whenOrNull<TResult extends Object?>({
    TResult? Function()? valid,
    TResult? Function()? notInDictionary,
    TResult? Function()? duplicate,
    TResult? Function()? tooShort,
  }) {
    return tooShort?.call();
  }

  @override
  @optionalTypeArgs
  TResult maybeWhen<TResult extends Object?>({
    TResult Function()? valid,
    TResult Function()? notInDictionary,
    TResult Function()? duplicate,
    TResult Function()? tooShort,
    required TResult orElse(),
  }) {
    if (tooShort != null) {
      return tooShort();
    }
    return orElse();
  }

  @override
  @optionalTypeArgs
  TResult map<TResult extends Object?>({
    required TResult Function(Valid value) valid,
    required TResult Function(NotInDictionary value) notInDictionary,
    required TResult Function(Duplicate value) duplicate,
    required TResult Function(TooShort value) tooShort,
  }) {
    return tooShort(this);
  }

  @override
  @optionalTypeArgs
  TResult? mapOrNull<TResult extends Object?>({
    TResult? Function(Valid value)? valid,
    TResult? Function(NotInDictionary value)? notInDictionary,
    TResult? Function(Duplicate value)? duplicate,
    TResult? Function(TooShort value)? tooShort,
  }) {
    return tooShort?.call(this);
  }

  @override
  @optionalTypeArgs
  TResult maybeMap<TResult extends Object?>({
    TResult Function(Valid value)? valid,
    TResult Function(NotInDictionary value)? notInDictionary,
    TResult Function(Duplicate value)? duplicate,
    TResult Function(TooShort value)? tooShort,
    required TResult orElse(),
  }) {
    if (tooShort != null) {
      return tooShort(this);
    }
    return orElse();
  }
}

abstract class TooShort implements WordValidationResult {
  const factory TooShort() = _$TooShortImpl;
}

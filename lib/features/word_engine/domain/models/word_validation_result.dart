import 'package:freezed_annotation/freezed_annotation.dart';

part 'word_validation_result.freezed.dart';

@freezed
sealed class WordValidationResult with _$WordValidationResult {
  const factory WordValidationResult.valid() = Valid;
  const factory WordValidationResult.notInDictionary() = NotInDictionary;
  const factory WordValidationResult.duplicate() = Duplicate;
  const factory WordValidationResult.tooShort() = TooShort;
}


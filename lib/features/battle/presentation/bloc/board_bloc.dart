import 'dart:collection';

import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:equatable/equatable.dart';

import 'package:wordbound/features/word_engine/domain/interfaces/word_engine.dart';
import 'package:wordbound/features/word_engine/domain/models/letter.dart';

sealed class BoardEvent extends Equatable {
  const BoardEvent();

  @override
  List<Object?> get props => [];
}

final class TileTapped extends BoardEvent {
  final int gridIndex;
  const TileTapped(this.gridIndex);

  @override
  List<Object?> get props => [gridIndex];
}

final class WordShowTapped extends BoardEvent {
  final int selectionIndex;
  const WordShowTapped(this.selectionIndex);

  @override
  List<Object?> get props => [selectionIndex];
}

final class SubmitWord extends BoardEvent {
  const SubmitWord();
}

final class FallAnimationComplete extends BoardEvent {
  const FallAnimationComplete();
}

final class BoardState extends Equatable {
  final List<Letter> gridLetters;
  final UnmodifiableListView<int> selectedIndices;
  final bool isValidWord;
  final bool isSubmitting;
  final bool isAnimating;

  BoardState({
    required this.gridLetters,
    required Iterable<int> selectedIndices,
    this.isValidWord = false,
    this.isSubmitting = false,
    this.isAnimating = false,
  }) : selectedIndices = UnmodifiableListView(selectedIndices.toList());

  bool get hasSelection => selectedIndices.isNotEmpty;
  List<Letter> get selectedLetters =>
      selectedIndices.map((i) => gridLetters[i]).toList();

  String get selectedWord =>
      selectedLetters.map((l) => l.character).join();

  static BoardState initial(List<Letter> letters) {
    return BoardState(gridLetters: letters, selectedIndices: []);
  }

  @override
  List<Object?> get props =>
      [gridLetters, selectedIndices, isValidWord, isSubmitting, isAnimating];

  BoardState copyWith({
    List<Letter>? gridLetters,
    Iterable<int>? selectedIndices,
    bool? isValidWord,
    bool? isSubmitting,
    bool? isAnimating,
  }) {
    return BoardState(
      gridLetters: gridLetters ?? this.gridLetters,
      selectedIndices: selectedIndices ?? this.selectedIndices,
      isValidWord: isValidWord ?? this.isValidWord,
      isSubmitting: isSubmitting ?? this.isSubmitting,
      isAnimating: isAnimating ?? this.isAnimating,
    );
  }
}

class BoardBloc extends Bloc<BoardEvent, BoardState> {
  final WordEngine _engine;

  BoardBloc({
    required WordEngine engine,
    required List<Letter> initialLetters,
  }) : _engine = engine,
       super(BoardState.initial(initialLetters)) {
    on<TileTapped>(_onTileTapped);
    on<WordShowTapped>(_onWordShowTapped);
    on<SubmitWord>(_onSubmitWord);
    on<FallAnimationComplete>(_onFallAnimationComplete);
  }

  void _onTileTapped(TileTapped event, Emitter<BoardState> emit) {
    if (state.isSubmitting || state.isAnimating) return;
    if (state.selectedIndices.contains(event.gridIndex)) return;

    final selection = [...state.selectedIndices, event.gridIndex];
    final word = selection.map((i) => state.gridLetters[i].character).join();

    emit(state.copyWith(
      selectedIndices: selection,
      isValidWord: _engine.isWord(word),
    ));
  }

  void _onWordShowTapped(WordShowTapped event, Emitter<BoardState> emit) {
    if (state.isSubmitting || state.isAnimating) return;

    final idx = event.selectionIndex;
    final current = state.selectedIndices.toList();
    current.removeRange(idx, current.length);

    emit(state.copyWith(
      selectedIndices: current,
      isValidWord: current.isNotEmpty ? _engine.isWord(current.map((i) => state.gridLetters[i].character).join()) : false,
    ));
  }

  void _onSubmitWord(SubmitWord event, Emitter<BoardState> emit) async {
    if (!state.hasSelection || state.isSubmitting) return;

    final selected = state.selectedIndices.toList();
    final newLetters = _engine.generateLetters(selected.length);
    final newGrid = List<Letter>.from(state.gridLetters);

    var li = 0;
    for (final idx in selected) {
      newGrid[idx] = newLetters[li++];
    }

    emit(state.copyWith(
      gridLetters: newGrid,
      selectedIndices: const [],
      isSubmitting: true,
      isAnimating: true,
    ));
  }

  void _onFallAnimationComplete(
      FallAnimationComplete event, Emitter<BoardState> emit) {
    emit(state.copyWith(isSubmitting: false, isAnimating: false));
  }
}

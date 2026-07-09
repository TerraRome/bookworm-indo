enum LetterRarity {
  common(damage: 1, critModifier: 0, weight: 50),
  uncommon(damage: 2, critModifier: 1, weight: 25),
  rare(damage: 4, critModifier: 2, weight: 15),
  epic(damage: 7, critModifier: 2, weight: 8),
  legendary(damage: 12, critModifier: 2, weight: 2);

  final int damage;
  final int critModifier;
  final int weight;

  const LetterRarity({
    required this.damage,
    required this.critModifier,
    required this.weight,
  });
}

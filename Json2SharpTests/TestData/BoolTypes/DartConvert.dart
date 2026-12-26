class Root {
  final bool boolValue;
  final Object? nullableBool;
  final bool trueBool;
  final bool falseBool;

  const Root({
    required this.boolValue,
    required this.nullableBool,
    required this.trueBool,
    required this.falseBool,
  });

  factory Root.fromJson(Map<String, dynamic> json) {
    return Root(
      boolValue: json['bool'] as bool,
      nullableBool: json['nullable_bool'],
      trueBool: json['true_bool'] as bool,
      falseBool: json['false_bool'] as bool,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'bool': boolValue,
      'nullable_bool': nullableBool,
      'true_bool': trueBool,
      'false_bool': falseBool,
    };
  }
}

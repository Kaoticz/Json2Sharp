class Root {
  final double float;
  final double doubleValue;
  final double decimal;
  final Object? nullableFloat;
  final double floatNumber;
  final double doubleNumber;
  final double decimalNumber;

  const Root({
    required this.float,
    required this.doubleValue,
    required this.decimal,
    required this.nullableFloat,
    required this.floatNumber,
    required this.doubleNumber,
    required this.decimalNumber,
  });

  factory Root.fromJson(Map<String, dynamic> json) {
    return Root(
      float: (json['float'] as num).toDouble(),
      doubleValue: (json['double'] as num).toDouble(),
      decimal: (json['decimal'] as num).toDouble(),
      nullableFloat: json['nullable_float'],
      floatNumber: (json['float_number'] as num).toDouble(),
      doubleNumber: (json['double_number'] as num).toDouble(),
      decimalNumber: (json['decimal_number'] as num).toDouble(),
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'float': float,
      'double': doubleValue,
      'decimal': decimal,
      'nullable_float': nullableFloat,
      'float_number': floatNumber,
      'double_number': doubleNumber,
      'decimal_number': decimalNumber,
    };
  }
}

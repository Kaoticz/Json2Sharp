class Root {
  final int intValue;
  final int long;
  final Object? nullableInt;
  final int intNumber;
  final int uintNumber;
  final int longNumber;
  final double ulongNumber;
  final double bigInt;

  const Root({
    required this.intValue,
    required this.long,
    required this.nullableInt,
    required this.intNumber,
    required this.uintNumber,
    required this.longNumber,
    required this.ulongNumber,
    required this.bigInt,
  });

  factory Root.fromJson(Map<String, dynamic> json) {
    return Root(
      intValue: json['int'] as int,
      long: json['long'] as int,
      nullableInt: json['nullable_int'],
      intNumber: json['int_number'] as int,
      uintNumber: json['uint_number'] as int,
      longNumber: json['long_number'] as int,
      ulongNumber: (json['ulong_number'] as num).toDouble(),
      bigInt: (json['big_int'] as num).toDouble(),
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'int': intValue,
      'long': long,
      'nullable_int': nullableInt,
      'int_number': intNumber,
      'uint_number': uintNumber,
      'long_number': longNumber,
      'ulong_number': ulongNumber,
      'big_int': bigInt,
    };
  }
}

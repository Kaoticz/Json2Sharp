import 'package:json_annotation/json_annotation.dart';

part 'root.g.dart';

@JsonSerializable()
class Root {
  @JsonKey(name: 'float')
  final double float;

  @JsonKey(name: 'double')
  final double doubleValue;

  @JsonKey(name: 'decimal')
  final double decimal;

  @JsonKey(name: 'nullable_float')
  final Object? nullableFloat;

  @JsonKey(name: 'float_number')
  final double floatNumber;

  @JsonKey(name: 'double_number')
  final double doubleNumber;

  @JsonKey(name: 'decimal_number')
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

  factory Root.fromJson(Map<String, dynamic> json) => _$RootFromJson(json);

  Map<String, dynamic> toJson() => _$RootToJson(this);
}

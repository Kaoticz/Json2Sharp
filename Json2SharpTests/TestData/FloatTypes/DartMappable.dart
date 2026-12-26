import 'package:dart_mappable/dart_mappable.dart';

part 'root.mapper.dart';

@MappableClass()
class Root with RootMappable {
  @MappableField(key: 'float')
  final double float;

  @MappableField(key: 'double')
  final double doubleValue;

  @MappableField(key: 'decimal')
  final double decimal;

  @MappableField(key: 'nullable_float')
  final Object? nullableFloat;

  @MappableField(key: 'float_number')
  final double floatNumber;

  @MappableField(key: 'double_number')
  final double doubleNumber;

  @MappableField(key: 'decimal_number')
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
}

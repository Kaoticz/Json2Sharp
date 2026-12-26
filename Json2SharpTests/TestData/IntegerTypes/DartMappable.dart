import 'package:dart_mappable/dart_mappable.dart';

part 'root.mapper.dart';

@MappableClass()
class Root with RootMappable {
  @MappableField(key: 'int')
  final int intValue;

  @MappableField(key: 'long')
  final int long;

  @MappableField(key: 'nullable_int')
  final Object? nullableInt;

  @MappableField(key: 'int_number')
  final int intNumber;

  @MappableField(key: 'uint_number')
  final int uintNumber;

  @MappableField(key: 'long_number')
  final int longNumber;

  @MappableField(key: 'ulong_number')
  final double ulongNumber;

  @MappableField(key: 'big_int')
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
}

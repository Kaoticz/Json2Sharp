import 'package:dart_mappable/dart_mappable.dart';

part 'root.mapper.dart';

@MappableClass()
class Root with RootMappable {
  @MappableField(key: 'bool')
  final bool boolValue;

  @MappableField(key: 'nullable_bool')
  final Object? nullableBool;

  @MappableField(key: 'true_bool')
  final bool trueBool;

  @MappableField(key: 'false_bool')
  final bool falseBool;

  const Root({
    required this.boolValue,
    required this.nullableBool,
    required this.trueBool,
    required this.falseBool,
  });
}

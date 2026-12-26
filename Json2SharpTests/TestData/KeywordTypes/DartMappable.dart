import 'package:dart_mappable/dart_mappable.dart';

part 'root.mapper.dart';

@MappableClass()
class Root with RootMappable {
  @MappableField(key: 'class')
  final String classValue;

  @MappableField(key: 'for')
  final String forValue;

  @MappableField(key: '1_number')
  final String field1Number;

  const Root({
    required this.classValue,
    required this.forValue,
    required this.field1Number,
  });
}

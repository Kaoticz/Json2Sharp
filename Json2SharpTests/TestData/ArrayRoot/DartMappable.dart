import 'package:dart_mappable/dart_mappable.dart';

part 'root.mapper.dart';

@MappableClass()
class Root with RootMappable {
  @MappableField(key: 'id')
  final int id;

  @MappableField(key: 'number')
  final int? number;

  @MappableField(key: 'name')
  final String? name;

  const Root({
    required this.id,
    this.number,
    this.name,
  });
}

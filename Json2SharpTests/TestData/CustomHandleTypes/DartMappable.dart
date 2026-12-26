import 'package:dart_mappable/dart_mappable.dart';

part 'custom_handle_types.mapper.dart';

@MappableClass()
class custom_handle_types with custom_handle_typesMappable {
  @MappableField(key: 'id')
  final String id;

  @MappableField(key: 'date')
  final DateTime date;

  @MappableField(key: 'duration')
  final String duration;

  @MappableField(key: 'null_thing')
  final Object? nullThing;

  @MappableField(key: 'empty_thing')
  final Object? emptyThing;

  @MappableField(key: 'thing')
  final List<thing> thing2;

  const custom_handle_types({
    required this.id,
    required this.date,
    required this.duration,
    required this.nullThing,
    required this.emptyThing,
    required this.thing2,
  });
}

@MappableClass()
class thing with thingMappable {
  @MappableField(key: 'text')
  final String text;

  @MappableField(key: 'number')
  final int number;

  @MappableField(key: 'int_array')
  final List<int> intArray;

  @MappableField(key: 'prop_base:colon')
  final int propBaseColon;

  @MappableField(key: 'prop_custom:colon')
  final prop_custom_colon propCustomColon;

  const thing({
    required this.text,
    required this.number,
    required this.intArray,
    required this.propBaseColon,
    required this.propCustomColon,
  });
}

@MappableClass()
class prop_custom_colon with prop_custom_colonMappable {
  @MappableField(key: 'blep')
  final String blep;

  const prop_custom_colon({
    required this.blep,
  });
}

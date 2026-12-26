import 'package:dart_mappable/dart_mappable.dart';

part 'root.mapper.dart';

@MappableClass()
class Root with RootMappable {
  @MappableField(key: 'null_thing')
  final Object? nullThing;

  @MappableField(key: 'empty_thing')
  final Object? emptyThing;

  @MappableField(key: 'thing')
  final Thing thing;

  @MappableField(key: 'simple_object')
  final SimpleObject simpleObject;

  @MappableField(key: 'nested_object')
  final NestedObject nestedObject;

  const Root({
    required this.nullThing,
    required this.emptyThing,
    required this.thing,
    required this.simpleObject,
    required this.nestedObject,
  });
}

@MappableClass()
class Thing with ThingMappable {
  @MappableField(key: 'text')
  final String text;

  @MappableField(key: 'number')
  final int number;

  @MappableField(key: 'int_array')
  final List<int> intArray;

  @MappableField(key: 'prop_base:colon')
  final int propBaseColon;

  @MappableField(key: 'prop_custom:colon')
  final PropCustomColon propCustomColon;

  const Thing({
    required this.text,
    required this.number,
    required this.intArray,
    required this.propBaseColon,
    required this.propCustomColon,
  });
}

@MappableClass()
class PropCustomColon with PropCustomColonMappable {
  @MappableField(key: 'blep')
  final String blep;

  const PropCustomColon({
    required this.blep,
  });
}

@MappableClass()
class SimpleObject with SimpleObjectMappable {
  @MappableField(key: 'text')
  final String text;

  const SimpleObject({
    required this.text,
  });
}

@MappableClass()
class NestedObject with NestedObjectMappable {
  @MappableField(key: 'id')
  final int id;

  @MappableField(key: 'data')
  final Data data;

  const NestedObject({
    required this.id,
    required this.data,
  });
}

@MappableClass()
class Data with DataMappable {
  @MappableField(key: 'text')
  final String text;

  const Data({
    required this.text,
  });
}

import 'package:dart_mappable/dart_mappable.dart';

part 'root.mapper.dart';

@MappableClass()
class Root with RootMappable {
  @MappableField(key: 'empty_array')
  final List<Object?> emptyArray;

  @MappableField(key: 'int_array')
  final List<int> intArray;

  @MappableField(key: 'nullable_int_array')
  final List<int?> nullableIntArray;

  @MappableField(key: 'float_array')
  final List<double> floatArray;

  @MappableField(key: 'nullable_float_array')
  final List<double?> nullableFloatArray;

  @MappableField(key: 'string_array')
  final List<String> stringArray;

  @MappableField(key: 'nullable_string_array')
  final List<String?> nullableStringArray;

  @MappableField(key: 'mixed_array')
  final List<Object?> mixedArray;

  @MappableField(key: 'nullable_mixed_array')
  final List<Object?> nullableMixedArray;

  @MappableField(key: 'thing_array')
  final List<ThingArrayItem> thingArray;

  @MappableField(key: 'nullable_thing_array')
  final List<NullableThingArrayItem?> nullableThingArray;

  @MappableField(key: 'null_array')
  final List<Object?> nullArray;

  @MappableField(key: 'objects_array')
  final List<ObjectsArrayItem> objectsArray;

  @MappableField(key: 'nullable_objects_array')
  final List<NullableObjectsArrayItem?> nullableObjectsArray;

  const Root({
    required this.emptyArray,
    required this.intArray,
    required this.nullableIntArray,
    required this.floatArray,
    required this.nullableFloatArray,
    required this.stringArray,
    required this.nullableStringArray,
    required this.mixedArray,
    required this.nullableMixedArray,
    required this.thingArray,
    required this.nullableThingArray,
    required this.nullArray,
    required this.objectsArray,
    required this.nullableObjectsArray,
  });
}

@MappableClass()
class ThingArrayItem with ThingArrayItemMappable {
  @MappableField(key: 'text')
  final String text;

  const ThingArrayItem({
    required this.text,
  });
}

@MappableClass()
class NullableThingArrayItem with NullableThingArrayItemMappable {
  @MappableField(key: 'text')
  final String text;

  const NullableThingArrayItem({
    required this.text,
  });
}

@MappableClass()
class ObjectsArrayItem with ObjectsArrayItemMappable {
  @MappableField(key: 'text')
  final String? text;

  @MappableField(key: 'id')
  final int? id;

  const ObjectsArrayItem({
    this.text,
    this.id,
  });
}

@MappableClass()
class NullableObjectsArrayItem with NullableObjectsArrayItemMappable {
  @MappableField(key: 'text')
  final String? text;

  @MappableField(key: 'id')
  final int? id;

  const NullableObjectsArrayItem({
    this.text,
    this.id,
  });
}

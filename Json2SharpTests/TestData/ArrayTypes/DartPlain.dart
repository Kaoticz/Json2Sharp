class Root {
  final List<Object?> emptyArray;
  final List<int> intArray;
  final List<int?> nullableIntArray;
  final List<double> floatArray;
  final List<double?> nullableFloatArray;
  final List<String> stringArray;
  final List<String?> nullableStringArray;
  final List<Object?> mixedArray;
  final List<Object?> nullableMixedArray;
  final List<ThingArrayItem> thingArray;
  final List<NullableThingArrayItem?> nullableThingArray;
  final List<Object?> nullArray;
  final List<ObjectsArrayItem> objectsArray;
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

class ThingArrayItem {
  final String text;

  const ThingArrayItem({
    required this.text,
  });
}

class NullableThingArrayItem {
  final String text;

  const NullableThingArrayItem({
    required this.text,
  });
}

class ObjectsArrayItem {
  final String? text;
  final int? id;

  const ObjectsArrayItem({
    this.text,
    this.id,
  });
}

class NullableObjectsArrayItem {
  final String? text;
  final int? id;

  const NullableObjectsArrayItem({
    this.text,
    this.id,
  });
}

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

  factory Root.fromJson(Map<String, dynamic> json) {
    return Root(
      emptyArray: json['empty_array'] as List<dynamic>,
      intArray: (json['int_array'] as List<dynamic>).map((item) => item as int).toList(),
      nullableIntArray: (json['nullable_int_array'] as List<dynamic>).map((item) => item as int?).toList(),
      floatArray: (json['float_array'] as List<dynamic>).map((item) => (item as num).toDouble()).toList(),
      nullableFloatArray: (json['nullable_float_array'] as List<dynamic>).map((item) => (item as num?)?.toDouble()).toList(),
      stringArray: (json['string_array'] as List<dynamic>).map((item) => item as String).toList(),
      nullableStringArray: (json['nullable_string_array'] as List<dynamic>).map((item) => item as String?).toList(),
      mixedArray: json['mixed_array'] as List<dynamic>,
      nullableMixedArray: json['nullable_mixed_array'] as List<dynamic>,
      thingArray: (json['thing_array'] as List<dynamic>).map((item) => ThingArrayItem.fromJson(item as Map<String, dynamic>)).toList(),
      nullableThingArray: (json['nullable_thing_array'] as List<dynamic>).map((item) => item == null ? null : NullableThingArrayItem.fromJson(item as Map<String, dynamic>)).toList(),
      nullArray: json['null_array'] as List<dynamic>,
      objectsArray: (json['objects_array'] as List<dynamic>).map((item) => ObjectsArrayItem.fromJson(item as Map<String, dynamic>)).toList(),
      nullableObjectsArray: (json['nullable_objects_array'] as List<dynamic>).map((item) => item == null ? null : NullableObjectsArrayItem.fromJson(item as Map<String, dynamic>)).toList(),
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'empty_array': emptyArray,
      'int_array': intArray,
      'nullable_int_array': nullableIntArray,
      'float_array': floatArray,
      'nullable_float_array': nullableFloatArray,
      'string_array': stringArray,
      'nullable_string_array': nullableStringArray,
      'mixed_array': mixedArray,
      'nullable_mixed_array': nullableMixedArray,
      'thing_array': thingArray.map((item) => item.toJson()).toList(),
      'nullable_thing_array': nullableThingArray.map((item) => item?.toJson()).toList(),
      'null_array': nullArray,
      'objects_array': objectsArray.map((item) => item.toJson()).toList(),
      'nullable_objects_array': nullableObjectsArray.map((item) => item?.toJson()).toList(),
    };
  }
}

class ThingArrayItem {
  final String text;

  const ThingArrayItem({
    required this.text,
  });

  factory ThingArrayItem.fromJson(Map<String, dynamic> json) {
    return ThingArrayItem(
      text: json['text'] as String,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'text': text,
    };
  }
}

class NullableThingArrayItem {
  final String text;

  const NullableThingArrayItem({
    required this.text,
  });

  factory NullableThingArrayItem.fromJson(Map<String, dynamic> json) {
    return NullableThingArrayItem(
      text: json['text'] as String,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'text': text,
    };
  }
}

class ObjectsArrayItem {
  final String? text;
  final int? id;

  const ObjectsArrayItem({
    this.text,
    this.id,
  });

  factory ObjectsArrayItem.fromJson(Map<String, dynamic> json) {
    return ObjectsArrayItem(
      text: json['text'] as String?,
      id: json['id'] as int?,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'text': text,
      'id': id,
    };
  }
}

class NullableObjectsArrayItem {
  final String? text;
  final int? id;

  const NullableObjectsArrayItem({
    this.text,
    this.id,
  });

  factory NullableObjectsArrayItem.fromJson(Map<String, dynamic> json) {
    return NullableObjectsArrayItem(
      text: json['text'] as String?,
      id: json['id'] as int?,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'text': text,
      'id': id,
    };
  }
}

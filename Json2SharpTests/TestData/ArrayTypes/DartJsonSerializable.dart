import 'package:json_annotation/json_annotation.dart';

part 'root.g.dart';

@JsonSerializable(explicitToJson: true)
class Root {
  @JsonKey(name: 'empty_array')
  final List<Object?> emptyArray;

  @JsonKey(name: 'int_array')
  final List<int> intArray;

  @JsonKey(name: 'nullable_int_array')
  final List<int?> nullableIntArray;

  @JsonKey(name: 'float_array')
  final List<double> floatArray;

  @JsonKey(name: 'nullable_float_array')
  final List<double?> nullableFloatArray;

  @JsonKey(name: 'string_array')
  final List<String> stringArray;

  @JsonKey(name: 'nullable_string_array')
  final List<String?> nullableStringArray;

  @JsonKey(name: 'mixed_array')
  final List<Object?> mixedArray;

  @JsonKey(name: 'nullable_mixed_array')
  final List<Object?> nullableMixedArray;

  @JsonKey(name: 'thing_array')
  final List<ThingArrayItem> thingArray;

  @JsonKey(name: 'nullable_thing_array')
  final List<NullableThingArrayItem?> nullableThingArray;

  @JsonKey(name: 'null_array')
  final List<Object?> nullArray;

  @JsonKey(name: 'objects_array')
  final List<ObjectsArrayItem> objectsArray;

  @JsonKey(name: 'nullable_objects_array')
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

  factory Root.fromJson(Map<String, dynamic> json) => _$RootFromJson(json);

  Map<String, dynamic> toJson() => _$RootToJson(this);
}

@JsonSerializable()
class ThingArrayItem {
  @JsonKey(name: 'text')
  final String text;

  const ThingArrayItem({
    required this.text,
  });

  factory ThingArrayItem.fromJson(Map<String, dynamic> json) => _$ThingArrayItemFromJson(json);

  Map<String, dynamic> toJson() => _$ThingArrayItemToJson(this);
}

@JsonSerializable()
class NullableThingArrayItem {
  @JsonKey(name: 'text')
  final String text;

  const NullableThingArrayItem({
    required this.text,
  });

  factory NullableThingArrayItem.fromJson(Map<String, dynamic> json) => _$NullableThingArrayItemFromJson(json);

  Map<String, dynamic> toJson() => _$NullableThingArrayItemToJson(this);
}

@JsonSerializable()
class ObjectsArrayItem {
  @JsonKey(name: 'text')
  final String? text;

  @JsonKey(name: 'id')
  final int? id;

  const ObjectsArrayItem({
    this.text,
    this.id,
  });

  factory ObjectsArrayItem.fromJson(Map<String, dynamic> json) => _$ObjectsArrayItemFromJson(json);

  Map<String, dynamic> toJson() => _$ObjectsArrayItemToJson(this);
}

@JsonSerializable()
class NullableObjectsArrayItem {
  @JsonKey(name: 'text')
  final String? text;

  @JsonKey(name: 'id')
  final int? id;

  const NullableObjectsArrayItem({
    this.text,
    this.id,
  });

  factory NullableObjectsArrayItem.fromJson(Map<String, dynamic> json) => _$NullableObjectsArrayItemFromJson(json);

  Map<String, dynamic> toJson() => _$NullableObjectsArrayItemToJson(this);
}

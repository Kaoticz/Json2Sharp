import 'package:freezed_annotation/freezed_annotation.dart';

part 'root.freezed.dart';
part 'root.g.dart';

@freezed
@JsonSerializable(explicitToJson: true)
class const Root({
  @JsonKey(name: 'empty_array') required final List<Object?> emptyArray,
  @JsonKey(name: 'int_array') required final List<int> intArray,
  @JsonKey(name: 'nullable_int_array') required final List<int?> nullableIntArray,
  @JsonKey(name: 'float_array') required final List<double> floatArray,
  @JsonKey(name: 'nullable_float_array') required final List<double?> nullableFloatArray,
  @JsonKey(name: 'string_array') required final List<String> stringArray,
  @JsonKey(name: 'nullable_string_array') required final List<String?> nullableStringArray,
  @JsonKey(name: 'mixed_array') required final List<Object?> mixedArray,
  @JsonKey(name: 'nullable_mixed_array') required final List<Object?> nullableMixedArray,
  @JsonKey(name: 'thing_array') required final List<ThingArrayItem> thingArray,
  @JsonKey(name: 'nullable_thing_array') required final List<NullableThingArrayItem?> nullableThingArray,
  @JsonKey(name: 'null_array') required final List<Object?> nullArray,
  @JsonKey(name: 'objects_array') required final List<ObjectsArrayItem> objectsArray,
  @JsonKey(name: 'nullable_objects_array') required final List<NullableObjectsArrayItem?> nullableObjectsArray,
}) with _$Root {
  factory Root.fromJson(Map<String, dynamic> json) => _$RootFromJson(json);

  Map<String, dynamic> toJson() => _$RootToJson(this);
}

@freezed
@JsonSerializable()
class const ThingArrayItem({
  @JsonKey(name: 'text') required final String text,
}) with _$ThingArrayItem {
  factory ThingArrayItem.fromJson(Map<String, dynamic> json) => _$ThingArrayItemFromJson(json);

  Map<String, dynamic> toJson() => _$ThingArrayItemToJson(this);
}

@freezed
@JsonSerializable()
class const NullableThingArrayItem({
  @JsonKey(name: 'text') required final String text,
}) with _$NullableThingArrayItem {
  factory NullableThingArrayItem.fromJson(Map<String, dynamic> json) => _$NullableThingArrayItemFromJson(json);

  Map<String, dynamic> toJson() => _$NullableThingArrayItemToJson(this);
}

@freezed
@JsonSerializable()
class const ObjectsArrayItem({
  @JsonKey(name: 'text') final String? text,
  @JsonKey(name: 'id') final int? id,
}) with _$ObjectsArrayItem {
  factory ObjectsArrayItem.fromJson(Map<String, dynamic> json) => _$ObjectsArrayItemFromJson(json);

  Map<String, dynamic> toJson() => _$ObjectsArrayItemToJson(this);
}

@freezed
@JsonSerializable()
class const NullableObjectsArrayItem({
  @JsonKey(name: 'text') final String? text,
  @JsonKey(name: 'id') final int? id,
}) with _$NullableObjectsArrayItem {
  factory NullableObjectsArrayItem.fromJson(Map<String, dynamic> json) => _$NullableObjectsArrayItemFromJson(json);

  Map<String, dynamic> toJson() => _$NullableObjectsArrayItemToJson(this);
}

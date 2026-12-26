import 'package:freezed_annotation/freezed_annotation.dart';

part 'root.freezed.dart';
part 'root.g.dart';

@freezed
@JsonSerializable(explicitToJson: true)
class const Root({
  @JsonKey(name: 'null_thing') required final Object? nullThing,
  @JsonKey(name: 'empty_thing') required final Object? emptyThing,
  @JsonKey(name: 'thing') required final Thing thing,
  @JsonKey(name: 'simple_object') required final SimpleObject simpleObject,
  @JsonKey(name: 'nested_object') required final NestedObject nestedObject,
}) with _$Root {
  factory Root.fromJson(Map<String, dynamic> json) => _$RootFromJson(json);

  Map<String, dynamic> toJson() => _$RootToJson(this);
}

@freezed
@JsonSerializable(explicitToJson: true)
class const Thing({
  @JsonKey(name: 'text') required final String text,
  @JsonKey(name: 'number') required final int number,
  @JsonKey(name: 'int_array') required final List<int> intArray,
  @JsonKey(name: 'prop_base:colon') required final int propBaseColon,
  @JsonKey(name: 'prop_custom:colon') required final PropCustomColon propCustomColon,
}) with _$Thing {
  factory Thing.fromJson(Map<String, dynamic> json) => _$ThingFromJson(json);

  Map<String, dynamic> toJson() => _$ThingToJson(this);
}

@freezed
@JsonSerializable()
class const PropCustomColon({
  @JsonKey(name: 'blep') required final String blep,
}) with _$PropCustomColon {
  factory PropCustomColon.fromJson(Map<String, dynamic> json) => _$PropCustomColonFromJson(json);

  Map<String, dynamic> toJson() => _$PropCustomColonToJson(this);
}

@freezed
@JsonSerializable()
class const SimpleObject({
  @JsonKey(name: 'text') required final String text,
}) with _$SimpleObject {
  factory SimpleObject.fromJson(Map<String, dynamic> json) => _$SimpleObjectFromJson(json);

  Map<String, dynamic> toJson() => _$SimpleObjectToJson(this);
}

@freezed
@JsonSerializable(explicitToJson: true)
class const NestedObject({
  @JsonKey(name: 'id') required final int id,
  @JsonKey(name: 'data') required final Data data,
}) with _$NestedObject {
  factory NestedObject.fromJson(Map<String, dynamic> json) => _$NestedObjectFromJson(json);

  Map<String, dynamic> toJson() => _$NestedObjectToJson(this);
}

@freezed
@JsonSerializable()
class const Data({
  @JsonKey(name: 'text') required final String text,
}) with _$Data {
  factory Data.fromJson(Map<String, dynamic> json) => _$DataFromJson(json);

  Map<String, dynamic> toJson() => _$DataToJson(this);
}

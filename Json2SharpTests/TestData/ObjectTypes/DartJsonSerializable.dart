import 'package:json_annotation/json_annotation.dart';

part 'root.g.dart';

@JsonSerializable(explicitToJson: true)
class Root {
  @JsonKey(name: 'null_thing')
  final Object? nullThing;

  @JsonKey(name: 'empty_thing')
  final Object? emptyThing;

  @JsonKey(name: 'thing')
  final Thing thing;

  @JsonKey(name: 'simple_object')
  final SimpleObject simpleObject;

  @JsonKey(name: 'nested_object')
  final NestedObject nestedObject;

  const Root({
    required this.nullThing,
    required this.emptyThing,
    required this.thing,
    required this.simpleObject,
    required this.nestedObject,
  });

  factory Root.fromJson(Map<String, dynamic> json) => _$RootFromJson(json);

  Map<String, dynamic> toJson() => _$RootToJson(this);
}

@JsonSerializable(explicitToJson: true)
class Thing {
  @JsonKey(name: 'text')
  final String text;

  @JsonKey(name: 'number')
  final int number;

  @JsonKey(name: 'int_array')
  final List<int> intArray;

  @JsonKey(name: 'prop_base:colon')
  final int propBaseColon;

  @JsonKey(name: 'prop_custom:colon')
  final PropCustomColon propCustomColon;

  const Thing({
    required this.text,
    required this.number,
    required this.intArray,
    required this.propBaseColon,
    required this.propCustomColon,
  });

  factory Thing.fromJson(Map<String, dynamic> json) => _$ThingFromJson(json);

  Map<String, dynamic> toJson() => _$ThingToJson(this);
}

@JsonSerializable()
class PropCustomColon {
  @JsonKey(name: 'blep')
  final String blep;

  const PropCustomColon({
    required this.blep,
  });

  factory PropCustomColon.fromJson(Map<String, dynamic> json) => _$PropCustomColonFromJson(json);

  Map<String, dynamic> toJson() => _$PropCustomColonToJson(this);
}

@JsonSerializable()
class SimpleObject {
  @JsonKey(name: 'text')
  final String text;

  const SimpleObject({
    required this.text,
  });

  factory SimpleObject.fromJson(Map<String, dynamic> json) => _$SimpleObjectFromJson(json);

  Map<String, dynamic> toJson() => _$SimpleObjectToJson(this);
}

@JsonSerializable(explicitToJson: true)
class NestedObject {
  @JsonKey(name: 'id')
  final int id;

  @JsonKey(name: 'data')
  final Data data;

  const NestedObject({
    required this.id,
    required this.data,
  });

  factory NestedObject.fromJson(Map<String, dynamic> json) => _$NestedObjectFromJson(json);

  Map<String, dynamic> toJson() => _$NestedObjectToJson(this);
}

@JsonSerializable()
class Data {
  @JsonKey(name: 'text')
  final String text;

  const Data({
    required this.text,
  });

  factory Data.fromJson(Map<String, dynamic> json) => _$DataFromJson(json);

  Map<String, dynamic> toJson() => _$DataToJson(this);
}

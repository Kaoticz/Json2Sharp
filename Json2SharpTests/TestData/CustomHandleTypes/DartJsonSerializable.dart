import 'package:json_annotation/json_annotation.dart';

part 'custom_handle_types.g.dart';

@JsonSerializable(explicitToJson: true)
class custom_handle_types {
  @JsonKey(name: 'id')
  final String id;

  @JsonKey(name: 'date')
  final DateTime date;

  @JsonKey(name: 'duration')
  final String duration;

  @JsonKey(name: 'null_thing')
  final Object? nullThing;

  @JsonKey(name: 'empty_thing')
  final Object? emptyThing;

  @JsonKey(name: 'thing')
  final List<thing> thing2;

  const custom_handle_types({
    required this.id,
    required this.date,
    required this.duration,
    required this.nullThing,
    required this.emptyThing,
    required this.thing2,
  });

  factory custom_handle_types.fromJson(Map<String, dynamic> json) => _$custom_handle_typesFromJson(json);

  Map<String, dynamic> toJson() => _$custom_handle_typesToJson(this);
}

@JsonSerializable(explicitToJson: true)
class thing {
  @JsonKey(name: 'text')
  final String text;

  @JsonKey(name: 'number')
  final int number;

  @JsonKey(name: 'int_array')
  final List<int> intArray;

  @JsonKey(name: 'prop_base:colon')
  final int propBaseColon;

  @JsonKey(name: 'prop_custom:colon')
  final prop_custom_colon propCustomColon;

  const thing({
    required this.text,
    required this.number,
    required this.intArray,
    required this.propBaseColon,
    required this.propCustomColon,
  });

  factory thing.fromJson(Map<String, dynamic> json) => _$thingFromJson(json);

  Map<String, dynamic> toJson() => _$thingToJson(this);
}

@JsonSerializable()
class prop_custom_colon {
  @JsonKey(name: 'blep')
  final String blep;

  const prop_custom_colon({
    required this.blep,
  });

  factory prop_custom_colon.fromJson(Map<String, dynamic> json) => _$prop_custom_colonFromJson(json);

  Map<String, dynamic> toJson() => _$prop_custom_colonToJson(this);
}

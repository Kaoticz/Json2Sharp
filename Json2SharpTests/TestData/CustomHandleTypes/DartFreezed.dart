import 'package:freezed_annotation/freezed_annotation.dart';

part 'custom_handle_types.freezed.dart';
part 'custom_handle_types.g.dart';

@freezed
@JsonSerializable(explicitToJson: true)
class const custom_handle_types({
  @JsonKey(name: 'id') required final String id,
  @JsonKey(name: 'date') required final DateTime date,
  @JsonKey(name: 'duration') required final String duration,
  @JsonKey(name: 'null_thing') required final Object? nullThing,
  @JsonKey(name: 'empty_thing') required final Object? emptyThing,
  @JsonKey(name: 'thing') required final List<thing> thing2,
}) with _$custom_handle_types {
  factory custom_handle_types.fromJson(Map<String, dynamic> json) => _$custom_handle_typesFromJson(json);

  Map<String, dynamic> toJson() => _$custom_handle_typesToJson(this);
}

@freezed
@JsonSerializable(explicitToJson: true)
class const thing({
  @JsonKey(name: 'text') required final String text,
  @JsonKey(name: 'number') required final int number,
  @JsonKey(name: 'int_array') required final List<int> intArray,
  @JsonKey(name: 'prop_base:colon') required final int propBaseColon,
  @JsonKey(name: 'prop_custom:colon') required final prop_custom_colon propCustomColon,
}) with _$thing {
  factory thing.fromJson(Map<String, dynamic> json) => _$thingFromJson(json);

  Map<String, dynamic> toJson() => _$thingToJson(this);
}

@freezed
@JsonSerializable()
class const prop_custom_colon({
  @JsonKey(name: 'blep') required final String blep,
}) with _$prop_custom_colon {
  factory prop_custom_colon.fromJson(Map<String, dynamic> json) => _$prop_custom_colonFromJson(json);

  Map<String, dynamic> toJson() => _$prop_custom_colonToJson(this);
}

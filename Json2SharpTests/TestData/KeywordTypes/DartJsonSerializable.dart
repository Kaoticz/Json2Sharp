import 'package:json_annotation/json_annotation.dart';

part 'root.g.dart';

@JsonSerializable()
class Root {
  @JsonKey(name: 'class')
  final String classValue;

  @JsonKey(name: 'for')
  final String forValue;

  @JsonKey(name: '1_number')
  final String field1Number;

  const Root({
    required this.classValue,
    required this.forValue,
    required this.field1Number,
  });

  factory Root.fromJson(Map<String, dynamic> json) => _$RootFromJson(json);

  Map<String, dynamic> toJson() => _$RootToJson(this);
}

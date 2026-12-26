import 'package:json_annotation/json_annotation.dart';

part 'root.g.dart';

@JsonSerializable()
class Root {
  @JsonKey(name: 'bool')
  final bool boolValue;

  @JsonKey(name: 'nullable_bool')
  final Object? nullableBool;

  @JsonKey(name: 'true_bool')
  final bool trueBool;

  @JsonKey(name: 'false_bool')
  final bool falseBool;

  const Root({
    required this.boolValue,
    required this.nullableBool,
    required this.trueBool,
    required this.falseBool,
  });

  factory Root.fromJson(Map<String, dynamic> json) => _$RootFromJson(json);

  Map<String, dynamic> toJson() => _$RootToJson(this);
}

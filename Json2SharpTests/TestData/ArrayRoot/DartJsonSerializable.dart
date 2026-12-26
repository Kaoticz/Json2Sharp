import 'package:json_annotation/json_annotation.dart';

part 'root.g.dart';

@JsonSerializable()
class Root {
  @JsonKey(name: 'id')
  final int id;

  @JsonKey(name: 'number')
  final int? number;

  @JsonKey(name: 'name')
  final String? name;

  const Root({
    required this.id,
    this.number,
    this.name,
  });

  factory Root.fromJson(Map<String, dynamic> json) => _$RootFromJson(json);

  Map<String, dynamic> toJson() => _$RootToJson(this);
}

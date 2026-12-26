import 'package:freezed_annotation/freezed_annotation.dart';

part 'root.freezed.dart';
part 'root.g.dart';

@freezed
@JsonSerializable()
class const Root({
  @JsonKey(name: 'class') required final String classValue,
  @JsonKey(name: 'for') required final String forValue,
  @JsonKey(name: '1_number') required final String field1Number,
}) with _$Root {
  factory Root.fromJson(Map<String, dynamic> json) => _$RootFromJson(json);

  Map<String, dynamic> toJson() => _$RootToJson(this);
}

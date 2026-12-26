import 'package:freezed_annotation/freezed_annotation.dart';

part 'root.freezed.dart';
part 'root.g.dart';

@freezed
@JsonSerializable()
class const Root({
  @JsonKey(name: 'id') required final int id,
  @JsonKey(name: 'number') final int? number,
  @JsonKey(name: 'name') final String? name,
}) with _$Root {
  factory Root.fromJson(Map<String, dynamic> json) => _$RootFromJson(json);

  Map<String, dynamic> toJson() => _$RootToJson(this);
}

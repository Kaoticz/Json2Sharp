import 'package:freezed_annotation/freezed_annotation.dart';

part 'root.freezed.dart';
part 'root.g.dart';

@freezed
@JsonSerializable()
class const Root({
  @JsonKey(name: 'bool') required final bool boolValue,
  @JsonKey(name: 'nullable_bool') required final Object? nullableBool,
  @JsonKey(name: 'true_bool') required final bool trueBool,
  @JsonKey(name: 'false_bool') required final bool falseBool,
}) with _$Root {
  factory Root.fromJson(Map<String, dynamic> json) => _$RootFromJson(json);

  Map<String, dynamic> toJson() => _$RootToJson(this);
}

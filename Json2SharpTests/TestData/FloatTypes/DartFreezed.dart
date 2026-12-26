import 'package:freezed_annotation/freezed_annotation.dart';

part 'root.freezed.dart';
part 'root.g.dart';

@freezed
@JsonSerializable()
class const Root({
  @JsonKey(name: 'float') required final double float,
  @JsonKey(name: 'double') required final double doubleValue,
  @JsonKey(name: 'decimal') required final double decimal,
  @JsonKey(name: 'nullable_float') required final Object? nullableFloat,
  @JsonKey(name: 'float_number') required final double floatNumber,
  @JsonKey(name: 'double_number') required final double doubleNumber,
  @JsonKey(name: 'decimal_number') required final double decimalNumber,
}) with _$Root {
  factory Root.fromJson(Map<String, dynamic> json) => _$RootFromJson(json);

  Map<String, dynamic> toJson() => _$RootToJson(this);
}

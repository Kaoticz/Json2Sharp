import 'package:freezed_annotation/freezed_annotation.dart';

part 'root.freezed.dart';
part 'root.g.dart';

@freezed
@JsonSerializable()
class const Root({
  @JsonKey(name: 'int') required final int intValue,
  @JsonKey(name: 'long') required final int long,
  @JsonKey(name: 'nullable_int') required final Object? nullableInt,
  @JsonKey(name: 'int_number') required final int intNumber,
  @JsonKey(name: 'uint_number') required final int uintNumber,
  @JsonKey(name: 'long_number') required final int longNumber,
  @JsonKey(name: 'ulong_number') required final double ulongNumber,
  @JsonKey(name: 'big_int') required final double bigInt,
}) with _$Root {
  factory Root.fromJson(Map<String, dynamic> json) => _$RootFromJson(json);

  Map<String, dynamic> toJson() => _$RootToJson(this);
}

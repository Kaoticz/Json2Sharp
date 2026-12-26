import 'package:json_annotation/json_annotation.dart';

part 'root.g.dart';

@JsonSerializable()
class Root {
  @JsonKey(name: 'int')
  final int intValue;

  @JsonKey(name: 'long')
  final int long;

  @JsonKey(name: 'nullable_int')
  final Object? nullableInt;

  @JsonKey(name: 'int_number')
  final int intNumber;

  @JsonKey(name: 'uint_number')
  final int uintNumber;

  @JsonKey(name: 'long_number')
  final int longNumber;

  @JsonKey(name: 'ulong_number')
  final double ulongNumber;

  @JsonKey(name: 'big_int')
  final double bigInt;

  const Root({
    required this.intValue,
    required this.long,
    required this.nullableInt,
    required this.intNumber,
    required this.uintNumber,
    required this.longNumber,
    required this.ulongNumber,
    required this.bigInt,
  });

  factory Root.fromJson(Map<String, dynamic> json) => _$RootFromJson(json);

  Map<String, dynamic> toJson() => _$RootToJson(this);
}

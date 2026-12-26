import 'package:freezed_annotation/freezed_annotation.dart';

part 'root.freezed.dart';
part 'root.g.dart';

@freezed
@JsonSerializable(explicitToJson: true)
class const Root({
  @JsonKey(name: 'by_date') required final Map<String, ByDateItem> byDate,
  @JsonKey(name: 'by_instant') required final Map<String, double> byInstant,
  @JsonKey(name: 'by_guid') required final Map<String, DateTime> byGuid,
  @JsonKey(name: 'by_number') required final Map<String, String> byNumber,
  @JsonKey(name: 'nullable_values') required final Map<String, String?> nullableValues,
  @JsonKey(name: 'of_arrays') required final Map<String, List<OfArraysItem>> ofArrays,
  @JsonKey(name: 'in_array') required final List<Map<String, InArrayItem>?> inArray,
  @JsonKey(name: 'nested') required final Map<String, Map<String, Map<String, List<List<double>>>>> nested,
  @JsonKey(name: 'one_name') required final OneName oneName,
  @JsonKey(name: 'mixed') required final Mixed mixed,
}) with _$Root {
  factory Root.fromJson(Map<String, dynamic> json) => _$RootFromJson(json);

  Map<String, dynamic> toJson() => _$RootToJson(this);
}

@freezed
@JsonSerializable()
class const ByDateItem({
  @JsonKey(name: 'amount') required final int amount,
  @JsonKey(name: 'note') required final String? note,
  @JsonKey(name: 'tags') final List<String>? tags,
}) with _$ByDateItem {
  factory ByDateItem.fromJson(Map<String, dynamic> json) => _$ByDateItemFromJson(json);

  Map<String, dynamic> toJson() => _$ByDateItemToJson(this);
}

@freezed
@JsonSerializable()
class const OfArraysItem({
  @JsonKey(name: 'x') required final int x,
}) with _$OfArraysItem {
  factory OfArraysItem.fromJson(Map<String, dynamic> json) => _$OfArraysItemFromJson(json);

  Map<String, dynamic> toJson() => _$OfArraysItemToJson(this);
}

@freezed
@JsonSerializable()
class const InArrayItem({
  @JsonKey(name: 'y') required final int y,
}) with _$InArrayItem {
  factory InArrayItem.fromJson(Map<String, dynamic> json) => _$InArrayItemFromJson(json);

  Map<String, dynamic> toJson() => _$InArrayItemToJson(this);
}

@freezed
@JsonSerializable()
class const OneName({
  @JsonKey(name: '1') required final int field1,
  @JsonKey(name: 'a2') required final int a2,
}) with _$OneName {
  factory OneName.fromJson(Map<String, dynamic> json) => _$OneNameFromJson(json);

  Map<String, dynamic> toJson() => _$OneNameToJson(this);
}

@freezed
@JsonSerializable()
class const Mixed({
  @JsonKey(name: '1') required final int field1,
  @JsonKey(name: '2') required final String field2,
}) with _$Mixed {
  factory Mixed.fromJson(Map<String, dynamic> json) => _$MixedFromJson(json);

  Map<String, dynamic> toJson() => _$MixedToJson(this);
}

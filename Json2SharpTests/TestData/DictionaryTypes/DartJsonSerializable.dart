import 'package:json_annotation/json_annotation.dart';

part 'root.g.dart';

@JsonSerializable(explicitToJson: true)
class Root {
  @JsonKey(name: 'by_date')
  final Map<String, ByDateItem> byDate;

  @JsonKey(name: 'by_instant')
  final Map<String, double> byInstant;

  @JsonKey(name: 'by_guid')
  final Map<String, DateTime> byGuid;

  @JsonKey(name: 'by_number')
  final Map<String, String> byNumber;

  @JsonKey(name: 'nullable_values')
  final Map<String, String?> nullableValues;

  @JsonKey(name: 'of_arrays')
  final Map<String, List<OfArraysItem>> ofArrays;

  @JsonKey(name: 'in_array')
  final List<Map<String, InArrayItem>?> inArray;

  @JsonKey(name: 'nested')
  final Map<String, Map<String, Map<String, List<List<double>>>>> nested;

  @JsonKey(name: 'one_name')
  final OneName oneName;

  @JsonKey(name: 'mixed')
  final Mixed mixed;

  const Root({
    required this.byDate,
    required this.byInstant,
    required this.byGuid,
    required this.byNumber,
    required this.nullableValues,
    required this.ofArrays,
    required this.inArray,
    required this.nested,
    required this.oneName,
    required this.mixed,
  });

  factory Root.fromJson(Map<String, dynamic> json) => _$RootFromJson(json);

  Map<String, dynamic> toJson() => _$RootToJson(this);
}

@JsonSerializable()
class ByDateItem {
  @JsonKey(name: 'amount')
  final int amount;

  @JsonKey(name: 'note')
  final String? note;

  @JsonKey(name: 'tags')
  final List<String>? tags;

  const ByDateItem({
    required this.amount,
    required this.note,
    this.tags,
  });

  factory ByDateItem.fromJson(Map<String, dynamic> json) => _$ByDateItemFromJson(json);

  Map<String, dynamic> toJson() => _$ByDateItemToJson(this);
}

@JsonSerializable()
class OfArraysItem {
  @JsonKey(name: 'x')
  final int x;

  const OfArraysItem({
    required this.x,
  });

  factory OfArraysItem.fromJson(Map<String, dynamic> json) => _$OfArraysItemFromJson(json);

  Map<String, dynamic> toJson() => _$OfArraysItemToJson(this);
}

@JsonSerializable()
class InArrayItem {
  @JsonKey(name: 'y')
  final int y;

  const InArrayItem({
    required this.y,
  });

  factory InArrayItem.fromJson(Map<String, dynamic> json) => _$InArrayItemFromJson(json);

  Map<String, dynamic> toJson() => _$InArrayItemToJson(this);
}

@JsonSerializable()
class OneName {
  @JsonKey(name: '1')
  final int field1;

  @JsonKey(name: 'a2')
  final int a2;

  const OneName({
    required this.field1,
    required this.a2,
  });

  factory OneName.fromJson(Map<String, dynamic> json) => _$OneNameFromJson(json);

  Map<String, dynamic> toJson() => _$OneNameToJson(this);
}

@JsonSerializable()
class Mixed {
  @JsonKey(name: '1')
  final int field1;

  @JsonKey(name: '2')
  final String field2;

  const Mixed({
    required this.field1,
    required this.field2,
  });

  factory Mixed.fromJson(Map<String, dynamic> json) => _$MixedFromJson(json);

  Map<String, dynamic> toJson() => _$MixedToJson(this);
}

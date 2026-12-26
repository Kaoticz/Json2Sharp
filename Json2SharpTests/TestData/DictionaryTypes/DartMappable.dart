import 'package:dart_mappable/dart_mappable.dart';

part 'root.mapper.dart';

@MappableClass()
class Root with RootMappable {
  @MappableField(key: 'by_date')
  final Map<String, ByDateItem> byDate;

  @MappableField(key: 'by_instant')
  final Map<String, double> byInstant;

  @MappableField(key: 'by_guid')
  final Map<String, DateTime> byGuid;

  @MappableField(key: 'by_number')
  final Map<String, String> byNumber;

  @MappableField(key: 'nullable_values')
  final Map<String, String?> nullableValues;

  @MappableField(key: 'of_arrays')
  final Map<String, List<OfArraysItem>> ofArrays;

  @MappableField(key: 'in_array')
  final List<Map<String, InArrayItem>?> inArray;

  @MappableField(key: 'nested')
  final Map<String, Map<String, Map<String, List<List<double>>>>> nested;

  @MappableField(key: 'one_name')
  final OneName oneName;

  @MappableField(key: 'mixed')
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
}

@MappableClass()
class ByDateItem with ByDateItemMappable {
  @MappableField(key: 'amount')
  final int amount;

  @MappableField(key: 'note')
  final String? note;

  @MappableField(key: 'tags')
  final List<String>? tags;

  const ByDateItem({
    required this.amount,
    required this.note,
    this.tags,
  });
}

@MappableClass()
class OfArraysItem with OfArraysItemMappable {
  @MappableField(key: 'x')
  final int x;

  const OfArraysItem({
    required this.x,
  });
}

@MappableClass()
class InArrayItem with InArrayItemMappable {
  @MappableField(key: 'y')
  final int y;

  const InArrayItem({
    required this.y,
  });
}

@MappableClass()
class OneName with OneNameMappable {
  @MappableField(key: '1')
  final int field1;

  @MappableField(key: 'a2')
  final int a2;

  const OneName({
    required this.field1,
    required this.a2,
  });
}

@MappableClass()
class Mixed with MixedMappable {
  @MappableField(key: '1')
  final int field1;

  @MappableField(key: '2')
  final String field2;

  const Mixed({
    required this.field1,
    required this.field2,
  });
}

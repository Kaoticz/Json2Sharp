class Root {
  final Map<String, ByDateItem> byDate;
  final Map<String, double> byInstant;
  final Map<String, DateTime> byGuid;
  final Map<String, String> byNumber;
  final Map<String, String?> nullableValues;
  final Map<String, List<OfArraysItem>> ofArrays;
  final List<Map<String, InArrayItem>?> inArray;
  final Map<String, Map<String, Map<String, List<List<double>>>>> nested;
  final OneName oneName;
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

  factory Root.fromJson(Map<String, dynamic> json) {
    return Root(
      byDate: (json['by_date'] as Map<String, dynamic>).map((key, value) => MapEntry(key, ByDateItem.fromJson(value as Map<String, dynamic>))),
      byInstant: (json['by_instant'] as Map<String, dynamic>).map((key, value) => MapEntry(key, (value as num).toDouble())),
      byGuid: (json['by_guid'] as Map<String, dynamic>).map((key, value) => MapEntry(key, DateTime.parse(value as String))),
      byNumber: (json['by_number'] as Map<String, dynamic>).map((key, value) => MapEntry(key, value as String)),
      nullableValues: (json['nullable_values'] as Map<String, dynamic>).map((key, value) => MapEntry(key, value as String?)),
      ofArrays: (json['of_arrays'] as Map<String, dynamic>).map((key, value) => MapEntry(key, (value as List<dynamic>).map((item2) => OfArraysItem.fromJson(item2 as Map<String, dynamic>)).toList())),
      inArray: (json['in_array'] as List<dynamic>).map((item) => (item as Map<String, dynamic>?)?.map((key2, value2) => MapEntry(key2, InArrayItem.fromJson(value2 as Map<String, dynamic>)))).toList(),
      nested: (json['nested'] as Map<String, dynamic>).map((key, value) => MapEntry(key, (value as Map<String, dynamic>).map((key2, value2) => MapEntry(key2, (value2 as Map<String, dynamic>).map((key3, value3) => MapEntry(key3, (value3 as List<dynamic>).map((item4) => (item4 as List<dynamic>).map((item5) => (item5 as num).toDouble()).toList()).toList())))))),
      oneName: OneName.fromJson(json['one_name'] as Map<String, dynamic>),
      mixed: Mixed.fromJson(json['mixed'] as Map<String, dynamic>),
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'by_date': byDate.map((key, value) => MapEntry(key, value.toJson())),
      'by_instant': byInstant,
      'by_guid': byGuid.map((key, value) => MapEntry(key, value.toIso8601String())),
      'by_number': byNumber,
      'nullable_values': nullableValues,
      'of_arrays': ofArrays.map((key, value) => MapEntry(key, value.map((item2) => item2.toJson()).toList())),
      'in_array': inArray.map((item) => item?.map((key2, value2) => MapEntry(key2, value2.toJson()))).toList(),
      'nested': nested,
      'one_name': oneName.toJson(),
      'mixed': mixed.toJson(),
    };
  }
}

class ByDateItem {
  final int amount;
  final String? note;
  final List<String>? tags;

  const ByDateItem({
    required this.amount,
    required this.note,
    this.tags,
  });

  factory ByDateItem.fromJson(Map<String, dynamic> json) {
    return ByDateItem(
      amount: json['amount'] as int,
      note: json['note'] as String?,
      tags: (json['tags'] as List<dynamic>?)?.map((item) => item as String).toList(),
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'amount': amount,
      'note': note,
      'tags': tags,
    };
  }
}

class OfArraysItem {
  final int x;

  const OfArraysItem({
    required this.x,
  });

  factory OfArraysItem.fromJson(Map<String, dynamic> json) {
    return OfArraysItem(
      x: json['x'] as int,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'x': x,
    };
  }
}

class InArrayItem {
  final int y;

  const InArrayItem({
    required this.y,
  });

  factory InArrayItem.fromJson(Map<String, dynamic> json) {
    return InArrayItem(
      y: json['y'] as int,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'y': y,
    };
  }
}

class OneName {
  final int field1;
  final int a2;

  const OneName({
    required this.field1,
    required this.a2,
  });

  factory OneName.fromJson(Map<String, dynamic> json) {
    return OneName(
      field1: json['1'] as int,
      a2: json['a2'] as int,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      '1': field1,
      'a2': a2,
    };
  }
}

class Mixed {
  final int field1;
  final String field2;

  const Mixed({
    required this.field1,
    required this.field2,
  });

  factory Mixed.fromJson(Map<String, dynamic> json) {
    return Mixed(
      field1: json['1'] as int,
      field2: json['2'] as String,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      '1': field1,
      '2': field2,
    };
  }
}

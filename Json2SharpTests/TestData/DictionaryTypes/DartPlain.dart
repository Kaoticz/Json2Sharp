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
}

class OfArraysItem {
  final int x;

  const OfArraysItem({
    required this.x,
  });
}

class InArrayItem {
  final int y;

  const InArrayItem({
    required this.y,
  });
}

class OneName {
  final int field1;
  final int a2;

  const OneName({
    required this.field1,
    required this.a2,
  });
}

class Mixed {
  final int field1;
  final String field2;

  const Mixed({
    required this.field1,
    required this.field2,
  });
}

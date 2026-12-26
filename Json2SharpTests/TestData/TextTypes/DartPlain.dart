class Root {
  final String text;
  final String emptyText;
  final Object? nullableText;
  final String timespan;
  final List<String> timespans;
  final List<String?> nullableTimespans;
  final DateTime dateTimeOffset;
  final List<DateTime> dateTimeOffsetArray;
  final List<DateTime?> dateTimeOffsetNullableArray;
  final String id;
  final List<String> ids;
  final List<String?> nullableIds;

  const Root({
    required this.text,
    required this.emptyText,
    required this.nullableText,
    required this.timespan,
    required this.timespans,
    required this.nullableTimespans,
    required this.dateTimeOffset,
    required this.dateTimeOffsetArray,
    required this.dateTimeOffsetNullableArray,
    required this.id,
    required this.ids,
    required this.nullableIds,
  });
}

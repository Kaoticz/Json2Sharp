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

  factory Root.fromJson(Map<String, dynamic> json) {
    return Root(
      text: json['text'] as String,
      emptyText: json['empty_text'] as String,
      nullableText: json['nullable_text'],
      timespan: json['timespan'] as String,
      timespans: (json['timespans'] as List<dynamic>).map((item) => item as String).toList(),
      nullableTimespans: (json['nullable_timespans'] as List<dynamic>).map((item) => item as String?).toList(),
      dateTimeOffset: DateTime.parse(json['date_time_offset'] as String),
      dateTimeOffsetArray: (json['date_time_offset_array'] as List<dynamic>).map((item) => DateTime.parse(item as String)).toList(),
      dateTimeOffsetNullableArray: (json['date_time_offset_nullable_array'] as List<dynamic>).map((item) => item == null ? null : DateTime.parse(item as String)).toList(),
      id: json['id'] as String,
      ids: (json['ids'] as List<dynamic>).map((item) => item as String).toList(),
      nullableIds: (json['nullable_ids'] as List<dynamic>).map((item) => item as String?).toList(),
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'text': text,
      'empty_text': emptyText,
      'nullable_text': nullableText,
      'timespan': timespan,
      'timespans': timespans,
      'nullable_timespans': nullableTimespans,
      'date_time_offset': dateTimeOffset.toIso8601String(),
      'date_time_offset_array': dateTimeOffsetArray.map((item) => item.toIso8601String()).toList(),
      'date_time_offset_nullable_array': dateTimeOffsetNullableArray.map((item) => item?.toIso8601String()).toList(),
      'id': id,
      'ids': ids,
      'nullable_ids': nullableIds,
    };
  }
}

import 'package:dart_mappable/dart_mappable.dart';

part 'root.mapper.dart';

@MappableClass()
class Root with RootMappable {
  @MappableField(key: 'text')
  final String text;

  @MappableField(key: 'empty_text')
  final String emptyText;

  @MappableField(key: 'nullable_text')
  final Object? nullableText;

  @MappableField(key: 'timespan')
  final String timespan;

  @MappableField(key: 'timespans')
  final List<String> timespans;

  @MappableField(key: 'nullable_timespans')
  final List<String?> nullableTimespans;

  @MappableField(key: 'date_time_offset')
  final DateTime dateTimeOffset;

  @MappableField(key: 'date_time_offset_array')
  final List<DateTime> dateTimeOffsetArray;

  @MappableField(key: 'date_time_offset_nullable_array')
  final List<DateTime?> dateTimeOffsetNullableArray;

  @MappableField(key: 'local_date')
  final DateTime localDate;

  @MappableField(key: 'local_dates')
  final List<DateTime?> localDates;

  @MappableField(key: 'local_date_time')
  final DateTime localDateTime;

  @MappableField(key: 'local_date_times')
  final List<DateTime?> localDateTimes;

  @MappableField(key: 'iso_duration')
  final String isoDuration;

  @MappableField(key: 'iso_durations')
  final List<String?> isoDurations;

  @MappableField(key: 'id')
  final String id;

  @MappableField(key: 'ids')
  final List<String> ids;

  @MappableField(key: 'nullable_ids')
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
    required this.localDate,
    required this.localDates,
    required this.localDateTime,
    required this.localDateTimes,
    required this.isoDuration,
    required this.isoDurations,
    required this.id,
    required this.ids,
    required this.nullableIds,
  });
}

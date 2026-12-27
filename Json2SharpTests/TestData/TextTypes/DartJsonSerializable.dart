import 'package:json_annotation/json_annotation.dart';

part 'root.g.dart';

@JsonSerializable()
class Root {
  @JsonKey(name: 'text')
  final String text;

  @JsonKey(name: 'empty_text')
  final String emptyText;

  @JsonKey(name: 'nullable_text')
  final Object? nullableText;

  @JsonKey(name: 'timespan')
  final String timespan;

  @JsonKey(name: 'timespans')
  final List<String> timespans;

  @JsonKey(name: 'nullable_timespans')
  final List<String?> nullableTimespans;

  @JsonKey(name: 'date_time_offset')
  final DateTime dateTimeOffset;

  @JsonKey(name: 'date_time_offset_array')
  final List<DateTime> dateTimeOffsetArray;

  @JsonKey(name: 'date_time_offset_nullable_array')
  final List<DateTime?> dateTimeOffsetNullableArray;

  @JsonKey(name: 'local_date')
  final DateTime localDate;

  @JsonKey(name: 'local_dates')
  final List<DateTime?> localDates;

  @JsonKey(name: 'local_date_time')
  final DateTime localDateTime;

  @JsonKey(name: 'local_date_times')
  final List<DateTime?> localDateTimes;

  @JsonKey(name: 'iso_duration')
  final String isoDuration;

  @JsonKey(name: 'iso_durations')
  final List<String?> isoDurations;

  @JsonKey(name: 'id')
  final String id;

  @JsonKey(name: 'ids')
  final List<String> ids;

  @JsonKey(name: 'nullable_ids')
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

  factory Root.fromJson(Map<String, dynamic> json) => _$RootFromJson(json);

  Map<String, dynamic> toJson() => _$RootToJson(this);
}

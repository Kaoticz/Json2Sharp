import 'package:freezed_annotation/freezed_annotation.dart';

part 'root.freezed.dart';
part 'root.g.dart';

@freezed
@JsonSerializable()
class const Root({
  @JsonKey(name: 'text') required final String text,
  @JsonKey(name: 'empty_text') required final String emptyText,
  @JsonKey(name: 'nullable_text') required final Object? nullableText,
  @JsonKey(name: 'timespan') required final String timespan,
  @JsonKey(name: 'timespans') required final List<String> timespans,
  @JsonKey(name: 'nullable_timespans') required final List<String?> nullableTimespans,
  @JsonKey(name: 'date_time_offset') required final DateTime dateTimeOffset,
  @JsonKey(name: 'date_time_offset_array') required final List<DateTime> dateTimeOffsetArray,
  @JsonKey(name: 'date_time_offset_nullable_array') required final List<DateTime?> dateTimeOffsetNullableArray,
  @JsonKey(name: 'local_date') required final DateTime localDate,
  @JsonKey(name: 'local_dates') required final List<DateTime?> localDates,
  @JsonKey(name: 'local_date_time') required final DateTime localDateTime,
  @JsonKey(name: 'local_date_times') required final List<DateTime?> localDateTimes,
  @JsonKey(name: 'iso_duration') required final String isoDuration,
  @JsonKey(name: 'iso_durations') required final List<String?> isoDurations,
  @JsonKey(name: 'id') required final String id,
  @JsonKey(name: 'ids') required final List<String> ids,
  @JsonKey(name: 'nullable_ids') required final List<String?> nullableIds,
}) with _$Root {
  factory Root.fromJson(Map<String, dynamic> json) => _$RootFromJson(json);

  Map<String, dynamic> toJson() => _$RootToJson(this);
}

package main

import (
	"time"
	"uuid"
)

type Root struct {
	Text                        string       `json:"text"`
	EmptyText                   string       `json:"empty_text"`
	NullableText                any          `json:"nullable_text"`
	Timespan                    string       `json:"timespan"`
	Timespans                   []string     `json:"timespans"`
	NullableTimespans           []*string    `json:"nullable_timespans"`
	DateTimeOffset              time.Time    `json:"date_time_offset"`
	DateTimeOffsetArray         []time.Time  `json:"date_time_offset_array"`
	DateTimeOffsetNullableArray []*time.Time `json:"date_time_offset_nullable_array"`
	LocalDate                   string       `json:"local_date"`
	LocalDates                  []*string    `json:"local_dates"`
	LocalDateTime               string       `json:"local_date_time"`
	LocalDateTimes              []*string    `json:"local_date_times"`
	IsoDuration                 string       `json:"iso_duration"`
	IsoDurations                []*string    `json:"iso_durations"`
	ID                          uuid.UUID    `json:"id"`
	Ids                         []uuid.UUID  `json:"ids"`
	NullableIds                 []*uuid.UUID `json:"nullable_ids"`
}

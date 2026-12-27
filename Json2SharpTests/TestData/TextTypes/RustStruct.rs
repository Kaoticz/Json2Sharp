use chrono::{DateTime, FixedOffset, NaiveDate, NaiveDateTime};
use serde::{Deserialize, Serialize};
use uuid::Uuid;

#[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
pub struct Root {
    pub text: String,
    pub empty_text: String,
    pub nullable_text: Option<serde_json::Value>,
    pub timespan: String,
    pub timespans: Vec<String>,
    pub nullable_timespans: Vec<Option<String>>,
    pub date_time_offset: DateTime<FixedOffset>,
    pub date_time_offset_array: Vec<DateTime<FixedOffset>>,
    pub date_time_offset_nullable_array: Vec<Option<DateTime<FixedOffset>>>,
    pub local_date: NaiveDate,
    pub local_dates: Vec<Option<NaiveDate>>,
    pub local_date_time: NaiveDateTime,
    pub local_date_times: Vec<Option<NaiveDateTime>>,
    pub iso_duration: String,
    pub iso_durations: Vec<Option<String>>,
    pub id: Uuid,
    pub ids: Vec<Uuid>,
    pub nullable_ids: Vec<Option<Uuid>>,
}

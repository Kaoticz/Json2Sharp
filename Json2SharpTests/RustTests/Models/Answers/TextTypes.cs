namespace Json2SharpTests.RustTests.Models.Answers;

internal static class TextTypes
{
    public const string Input = KotlinTests.Models.Answers.TextTypes.Input;

    public const string Output = """
        use chrono::{DateTime, FixedOffset};
        use serde::{Deserialize, Serialize};
        use uuid::Uuid;

        #[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
        pub struct Root {
            pub text: String,
            pub empty_text: String,
            pub timespan: String,
            pub timespans: Vec<String>,
            pub nullable_timespans: Vec<Option<String>>,
            pub date_time_offset: DateTime<FixedOffset>,
            pub date_time_offset_array: Vec<DateTime<FixedOffset>>,
            pub date_time_offset_nullable_array: Vec<Option<DateTime<FixedOffset>>>,
            pub id: Uuid,
            pub ids: Vec<Uuid>,
            pub nullable_ids: Vec<Option<Uuid>>,
        }
        """;
}

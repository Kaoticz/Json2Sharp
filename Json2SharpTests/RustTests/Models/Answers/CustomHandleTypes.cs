namespace Json2SharpTests.RustTests.Models.Answers;

internal static class CustomHandleTypes
{
    public const string Input = KotlinTests.Models.Answers.CustomHandleTypes.Input;

    public const string Output = """
        use chrono::{DateTime, FixedOffset};
        use serde::{Deserialize, Serialize};
        use uuid::Uuid;

        #[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
        pub struct custom_handle_types {
            pub id: Uuid,
            pub date: DateTime<FixedOffset>,
            pub duration: String,
            pub null_thing: Option<serde_json::Value>,
            pub empty_thing: serde_json::Value,
            pub thing: Vec<thing>,
        }

        #[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
        pub struct thing {
            pub text: String,
            pub number: i32,
            pub int_array: Vec<i32>,
            #[serde(rename = "prop_base:colon")]
            pub prop_base_colon: i32,
            #[serde(rename = "prop_custom:colon")]
            pub prop_custom_colon: prop_custom_colon,
        }

        #[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
        pub struct prop_custom_colon {
            pub blep: String,
        }
        """;
}

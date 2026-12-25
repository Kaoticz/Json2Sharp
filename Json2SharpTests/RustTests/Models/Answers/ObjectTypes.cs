namespace Json2SharpTests.RustTests.Models.Answers;

internal static class ObjectTypes
{
    public const string Input = KotlinTests.Models.Answers.ObjectTypes.Input;

    public const string Output = """
        use serde::{Deserialize, Serialize};

        #[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
        pub struct Root {
            pub null_thing: Option<serde_json::Value>,
            pub empty_thing: serde_json::Value,
            pub thing: Thing,
        }

        #[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
        pub struct Thing {
            pub text: String,
            pub number: i32,
            pub int_array: Vec<i32>,
            #[serde(rename = "prop_base:colon")]
            pub prop_base_colon: i32,
            #[serde(rename = "prop_custom:colon")]
            pub prop_custom_colon: PropCustomColon,
        }

        #[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
        pub struct PropCustomColon {
            pub blep: String,
        }
        """;
}

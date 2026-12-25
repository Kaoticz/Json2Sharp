namespace Json2SharpTests.RustTests.Models.Answers;

internal static class ArrayTypes
{
    public const string Input = KotlinTests.Models.Answers.ArrayTypes.Input;

    public const string Output = """
        use serde::{Deserialize, Serialize};

        #[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
        pub struct Root {
            pub empty_array: Vec<serde_json::Value>,
            pub int_array: Vec<i32>,
            pub nullable_int_array: Vec<Option<i32>>,
            pub float_array: Vec<f32>,
            pub nullable_float_array: Vec<Option<f32>>,
            pub string_array: Vec<String>,
            pub nullable_string_array: Vec<Option<String>>,
            pub mixed_array: Vec<serde_json::Value>,
            pub nullable_mixed_array: Vec<Option<serde_json::Value>>,
            pub thing_array: Vec<ThingArray>,
            pub nullable_thing_array: Vec<Option<NullableThingArray>>,
            pub null_array: Vec<Option<serde_json::Value>>,
            pub objects_array: Vec<ObjectsArray>,
            pub nullable_objects_array: Vec<Option<NullableObjectsArray>>,
        }

        #[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
        pub struct ThingArray {
            pub text: String,
        }

        #[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
        pub struct NullableThingArray {
            pub text: String,
        }

        #[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
        pub struct ObjectsArray {
            pub text: Option<String>,
            pub id: Option<i32>,
        }

        #[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
        pub struct NullableObjectsArray {
            pub text: Option<String>,
            pub id: Option<i32>,
        }
        """;
}

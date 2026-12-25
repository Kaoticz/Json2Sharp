namespace Json2SharpTests.RustTests.Models.Answers;

internal static class WeirdNameTypes
{
    public const string Input = KotlinTests.Models.Answers.WeirdNameTypes.Input;

    public const string Output = """
        use serde::{Deserialize, Serialize};

        #[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
        pub struct Root {
            pub snake_case: i32,
            #[serde(rename = "camelCase")]
            pub camel_case: i32,
            #[serde(rename = "PascalCase")]
            pub pascal_case: i32,
            #[serde(rename = "SCREAMINGCASE")]
            pub screamingcase: i32,
            #[serde(rename = "SCREAMING_SNAKE")]
            pub screaming_snake: i32,
            #[serde(rename = "kebab-case")]
            pub kebab_case: i32,
            #[serde(rename = "Pascal_Snake")]
            pub pascal_snake: i32,
            #[serde(rename = "snake_case:colon")]
            pub snake_case_colon: i32,
            #[serde(rename = "camelCase:colon")]
            pub camel_case_colon: i32,
            #[serde(rename = "PascalCase:Colon")]
            pub pascal_case_colon: i32,
            #[serde(rename = "SCREAMINGCASE:COLON")]
            pub screamingcase_colon: i32,
            #[serde(rename = "SCREAMING_SNAKE:COLON")]
            pub screaming_snake_colon: i32,
            #[serde(rename = "kebab-case:colon")]
            pub kebab_case_colon: i32,
            #[serde(rename = "Pascal_Snake:Colon")]
            pub pascal_snake_colon: i32,
            #[serde(rename = "colon:object")]
            pub colon_object: ColonObject,
            #[serde(rename = "snake.dot")]
            pub snake_dot: i32,
            #[serde(rename = "snake@at")]
            pub snake_at: i32,
            #[serde(rename = "snake#hash")]
            pub snake_hash: i32,
            #[serde(rename = "snake$dollar")]
            pub snake_dollar: i32,
            #[serde(rename = "snake%percentage")]
            pub snake_percentage: i32,
            #[serde(rename = "snake&ampersand")]
            pub snake_ampersand: i32,
            #[serde(rename = "snake*asterisk")]
            pub snake_asterisk: i32,
        }

        #[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
        pub struct ColonObject {
            pub normal_prop: i32,
            #[serde(rename = "nested:colon")]
            pub nested_colon: i32,
        }
        """;
}

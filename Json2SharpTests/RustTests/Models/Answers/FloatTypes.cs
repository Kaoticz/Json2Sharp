namespace Json2SharpTests.RustTests.Models.Answers;

internal static class FloatTypes
{
    public const string Input = KotlinTests.Models.Answers.FloatTypes.Input;

    public const string Output = """
        use serde::{Deserialize, Serialize};

        #[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
        pub struct Root {
            pub float_number: f32,
            pub double_number: f64,
            pub decimal_number: f64,
        }
        """;
}

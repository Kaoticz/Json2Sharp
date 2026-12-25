namespace Json2SharpTests.RustTests.Models.Answers;

internal static class IntegerTypes
{
    public const string Input = KotlinTests.Models.Answers.IntegerTypes.Input;

    public const string Output = """
        use serde::{Deserialize, Serialize};

        #[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
        pub struct Root {
            pub int_number: i32,
            pub uint_number: u32,
            pub long_number: i64,
            pub ulong_number: u64,
            pub big_int: u128,
        }
        """;
}

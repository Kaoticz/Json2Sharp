namespace Json2SharpTests.RustTests.Models.Answers;

internal static class BoolTypes
{
    public const string Input = KotlinTests.Models.Answers.BoolTypes.Input;

    public const string Output = """
        use serde::{Deserialize, Serialize};

        #[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
        pub struct Root {
            pub true_bool: bool,
            pub false_bool: bool,
        }
        """;
}

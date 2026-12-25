namespace Json2SharpTests.RustTests.Models.Answers;

internal static class ArrayRoot
{
    public const string Input = KotlinTests.Models.Answers.ArrayRoot.Input;

    public const string Output = """
        use serde::{Deserialize, Serialize};

        #[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
        pub struct Root {
            pub id: i32,
        }
        """;
}

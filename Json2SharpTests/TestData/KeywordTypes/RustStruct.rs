use serde::{Deserialize, Serialize};

#[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
pub struct Root {
    pub class: String,
    pub r#for: String,
    #[serde(rename = "1_number")]
    pub _1_number: String,
}

use serde::{Deserialize, Serialize};

#[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
pub struct Root {
    pub bool: bool,
    pub nullable_bool: Option<serde_json::Value>,
    pub true_bool: bool,
    pub false_bool: bool,
}

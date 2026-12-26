use serde::{Deserialize, Serialize};

#[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
pub struct Root {
    pub float: f64,
    pub double: f64,
    pub decimal: f64,
    pub nullable_float: Option<serde_json::Value>,
    pub float_number: f64,
    pub double_number: f64,
    pub decimal_number: f64,
}

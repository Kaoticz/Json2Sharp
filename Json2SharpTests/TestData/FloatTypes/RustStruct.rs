use serde::{Deserialize, Serialize};

#[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
pub struct Root {
    pub float: f32,
    pub double: f32,
    pub decimal: f32,
    pub nullable_float: Option<serde_json::Value>,
    pub float_number: f32,
    pub double_number: f64,
    pub decimal_number: f64,
}

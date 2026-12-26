use serde::{Deserialize, Serialize};

#[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
pub struct Root {
    pub int: i32,
    pub long: u32,
    pub nullable_int: Option<serde_json::Value>,
    pub int_number: i32,
    pub uint_number: u32,
    pub long_number: i64,
    pub ulong_number: u64,
    pub big_int: u128,
}

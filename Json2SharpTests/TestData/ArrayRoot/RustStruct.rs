use serde::{Deserialize, Serialize};

#[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
pub struct Root {
    pub id: i32,
    pub number: Option<i32>,
    pub name: Option<String>,
}

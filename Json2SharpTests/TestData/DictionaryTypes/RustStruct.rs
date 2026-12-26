use chrono::{DateTime, FixedOffset};
use serde::{Deserialize, Serialize};
use std::collections::HashMap;
use uuid::Uuid;

#[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
pub struct Root {
    pub by_date: HashMap<String, ByDateItem>,
    pub by_instant: HashMap<String, f64>,
    pub by_guid: HashMap<String, DateTime<FixedOffset>>,
    pub by_number: HashMap<String, Uuid>,
    pub nullable_values: HashMap<String, Option<String>>,
    pub of_arrays: HashMap<String, Vec<OfArraysItem>>,
    pub in_array: Vec<Option<HashMap<String, InArrayItem>>>,
    pub nested: HashMap<String, HashMap<String, HashMap<String, Vec<Vec<u128>>>>>,
    pub one_name: OneName,
    pub mixed: Mixed,
}

#[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
pub struct ByDateItem {
    pub amount: i32,
    pub note: Option<String>,
    pub tags: Option<Vec<String>>,
}

#[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
pub struct OfArraysItem {
    pub x: i32,
}

#[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
pub struct InArrayItem {
    pub y: i32,
}

#[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
pub struct OneName {
    #[serde(rename = "1")]
    pub _1: i32,
    pub a2: i32,
}

#[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
pub struct Mixed {
    #[serde(rename = "1")]
    pub _1: i32,
    #[serde(rename = "2")]
    pub _2: String,
}

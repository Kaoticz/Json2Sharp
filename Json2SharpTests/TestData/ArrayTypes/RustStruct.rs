use serde::{Deserialize, Serialize};

#[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
pub struct Root {
    pub empty_array: Vec<serde_json::Value>,
    pub int_array: Vec<i32>,
    pub nullable_int_array: Vec<Option<i32>>,
    pub float_array: Vec<f64>,
    pub nullable_float_array: Vec<Option<f64>>,
    pub string_array: Vec<String>,
    pub nullable_string_array: Vec<Option<String>>,
    pub mixed_array: Vec<serde_json::Value>,
    pub nullable_mixed_array: Vec<Option<serde_json::Value>>,
    pub thing_array: Vec<ThingArrayItem>,
    pub nullable_thing_array: Vec<Option<NullableThingArrayItem>>,
    pub null_array: Vec<Option<serde_json::Value>>,
    pub objects_array: Vec<ObjectsArrayItem>,
    pub nullable_objects_array: Vec<Option<NullableObjectsArrayItem>>,
}

#[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
pub struct ThingArrayItem {
    pub text: String,
}

#[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
pub struct NullableThingArrayItem {
    pub text: String,
}

#[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
pub struct ObjectsArrayItem {
    pub text: Option<String>,
    pub id: Option<i32>,
}

#[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
pub struct NullableObjectsArrayItem {
    pub text: Option<String>,
    pub id: Option<i32>,
}

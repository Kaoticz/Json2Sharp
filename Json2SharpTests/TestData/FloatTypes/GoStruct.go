package main

type Root struct {
	Float         float64 `json:"float"`
	Double        float64 `json:"double"`
	Decimal       float64 `json:"decimal"`
	NullableFloat any     `json:"nullable_float"`
	FloatNumber   float64 `json:"float_number"`
	DoubleNumber  float64 `json:"double_number"`
	DecimalNumber float64 `json:"decimal_number"`
}

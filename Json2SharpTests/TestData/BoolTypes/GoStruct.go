package main

type Root struct {
	Bool         bool `json:"bool"`
	NullableBool any  `json:"nullable_bool"`
	TrueBool     bool `json:"true_bool"`
	FalseBool    bool `json:"false_bool"`
}

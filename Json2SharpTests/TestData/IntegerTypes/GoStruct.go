package main

type Root struct {
	Int         int     `json:"int"`
	Long        int     `json:"long"`
	NullableInt any     `json:"nullable_int"`
	IntNumber   int     `json:"int_number"`
	UintNumber  int     `json:"uint_number"`
	LongNumber  int     `json:"long_number"`
	UlongNumber uint64  `json:"ulong_number"`
	BigInt      float64 `json:"big_int"`
}

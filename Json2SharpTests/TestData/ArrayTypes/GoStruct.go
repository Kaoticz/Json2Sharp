package main

type Root struct {
	EmptyArray           []any                       `json:"empty_array"`
	IntArray             []int                       `json:"int_array"`
	NullableIntArray     []*int                      `json:"nullable_int_array"`
	FloatArray           []float64                   `json:"float_array"`
	NullableFloatArray   []*float64                  `json:"nullable_float_array"`
	StringArray          []string                    `json:"string_array"`
	NullableStringArray  []*string                   `json:"nullable_string_array"`
	MixedArray           []any                       `json:"mixed_array"`
	NullableMixedArray   []any                       `json:"nullable_mixed_array"`
	ThingArray           []ThingArrayItem            `json:"thing_array"`
	NullableThingArray   []*NullableThingArrayItem   `json:"nullable_thing_array"`
	NullArray            []any                       `json:"null_array"`
	ObjectsArray         []ObjectsArrayItem          `json:"objects_array"`
	NullableObjectsArray []*NullableObjectsArrayItem `json:"nullable_objects_array"`
}

type ThingArrayItem struct {
	Text string `json:"text"`
}

type NullableThingArrayItem struct {
	Text string `json:"text"`
}

type ObjectsArrayItem struct {
	Text *string `json:"text,omitzero"`
	ID   *int    `json:"id,omitzero"`
}

type NullableObjectsArrayItem struct {
	Text *string `json:"text,omitzero"`
	ID   *int    `json:"id,omitzero"`
}

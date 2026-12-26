package main

type Root struct {
	NullThing    any          `json:"null_thing"`
	EmptyThing   any          `json:"empty_thing"`
	Thing        Thing        `json:"thing"`
	SimpleObject SimpleObject `json:"simple_object"`
	NestedObject NestedObject `json:"nested_object"`
}

type Thing struct {
	Text            string          `json:"text"`
	Number          int             `json:"number"`
	IntArray        []int           `json:"int_array"`
	PropBaseColon   int             `json:"prop_base:colon"`
	PropCustomColon PropCustomColon `json:"prop_custom:colon"`
}

type PropCustomColon struct {
	Blep string `json:"blep"`
}

type SimpleObject struct {
	Text string `json:"text"`
}

type NestedObject struct {
	ID   int  `json:"id"`
	Data Data `json:"data"`
}

type Data struct {
	Text string `json:"text"`
}

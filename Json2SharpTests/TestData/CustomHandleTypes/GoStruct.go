package main

import (
	"time"
	"uuid"
)

type custom_handle_types struct {
	ID         uuid.UUID `json:"id"`
	Date       time.Time `json:"date"`
	Duration   string    `json:"duration"`
	NullThing  any       `json:"null_thing"`
	EmptyThing any       `json:"empty_thing"`
	Thing      []thing   `json:"thing"`
}

type thing struct {
	Text            string            `json:"text"`
	Number          int               `json:"number"`
	IntArray        []int             `json:"int_array"`
	PropBaseColon   int               `json:"prop_base:colon"`
	PropCustomColon prop_custom_colon `json:"prop_custom:colon"`
}

type prop_custom_colon struct {
	Blep string `json:"blep"`
}

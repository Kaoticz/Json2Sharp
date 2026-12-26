package main

import (
	"time"
	"uuid"
)

type Root struct {
	ByDate         map[string]ByDateItem                        `json:"by_date"`
	ByInstant      map[string]float64                           `json:"by_instant"`
	ByGUID         map[string]time.Time                         `json:"by_guid"`
	ByNumber       map[string]uuid.UUID                         `json:"by_number"`
	NullableValues map[string]*string                           `json:"nullable_values"`
	OfArrays       map[string][]OfArraysItem                    `json:"of_arrays"`
	InArray        []map[string]InArrayItem                     `json:"in_array"`
	Nested         map[string]map[string]map[string][][]float64 `json:"nested"`
	OneName        OneName                                      `json:"one_name"`
	Mixed          Mixed                                        `json:"mixed"`
}

type ByDateItem struct {
	Amount int      `json:"amount"`
	Note   *string  `json:"note"`
	Tags   []string `json:"tags,omitzero"`
}

type OfArraysItem struct {
	X int `json:"x"`
}

type InArrayItem struct {
	Y int `json:"y"`
}

type OneName struct {
	X1 int `json:"1"`
	A2 int `json:"a2"`
}

type Mixed struct {
	X1 int    `json:"1"`
	X2 string `json:"2"`
}

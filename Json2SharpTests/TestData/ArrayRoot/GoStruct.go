package main

type Root struct {
	ID     int     `json:"id"`
	Number *int    `json:"number,omitzero"`
	Name   *string `json:"name,omitzero"`
}

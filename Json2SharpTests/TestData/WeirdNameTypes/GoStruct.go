package main

type Root struct {
	SnakeCase           int         `json:"snake_case"`
	CamelCase           int         `json:"camelCase"`
	PascalCase          int         `json:"PascalCase"`
	Screamingcase       int         `json:"SCREAMINGCASE"`
	ScreamingSnake      int         `json:"SCREAMING_SNAKE"`
	KebabCase           int         `json:"kebab-case"`
	PascalSnake         int         `json:"Pascal_Snake"`
	SnakeCaseColon      int         `json:"snake_case:colon"`
	CamelCaseColon      int         `json:"camelCase:colon"`
	PascalCaseColon     int         `json:"PascalCase:Colon"`
	ScreamingcaseColon  int         `json:"SCREAMINGCASE:COLON"`
	ScreamingSnakeColon int         `json:"SCREAMING_SNAKE:COLON"`
	KebabCaseColon      int         `json:"kebab-case:colon"`
	PascalSnakeColon    int         `json:"Pascal_Snake:Colon"`
	ColonObject         ColonObject `json:"colon:object"`
	SnakeDot            int         `json:"snake.dot"`
	SnakeAt             int         `json:"snake@at"`
	SnakeHash           int         `json:"snake#hash"`
	SnakeDollar         int         `json:"snake$dollar"`
	SnakePercentage     int         `json:"snake%percentage"`
	SnakeAmpersand      int         `json:"snake&ampersand"`
	SnakeAsterisk       int         `json:"snake*asterisk"`
	X1WeirdName         string      `json:"1-weird-name"`
	Class               string      `json:"class"`
	For                 string      `json:"for"`
}

type ColonObject struct {
	NormalProp  int `json:"normal_prop"`
	NestedColon int `json:"nested:colon"`
}

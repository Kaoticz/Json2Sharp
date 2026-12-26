from typing import Any, Self


class ColonObject:
    def __init__(
        self,
        normal_prop: int,
        nested_colon: int
    ) -> None:
        self.normal_prop: int = normal_prop
        self.nested_colon: int = nested_colon

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'normal_prop': json_dict['normal_prop'],
            'nested_colon': json_dict['nested:colon'],
        }

        return cls(**data)


class Root:
    def __init__(
        self,
        snake_case: int,
        camel_case: int,
        pascal_case: int,
        screamingcase: int,
        screaming_snake: int,
        kebab_case: int,
        pascal_snake: int,
        snake_case_colon: int,
        camel_case_colon: int,
        pascal_case_colon: int,
        screamingcase_colon: int,
        screaming_snake_colon: int,
        kebab_case_colon: int,
        pascal_snake_colon: int,
        colon_object: ColonObject,
        snake_dot: int,
        snake_at: int,
        snake_hash: int,
        snake_dollar: int,
        snake_percentage: int,
        snake_ampersand: int,
        snake_asterisk: int,
        _1_weird_name: str,
        class_: str,
        for_: str
    ) -> None:
        self.snake_case: int = snake_case
        self.camel_case: int = camel_case
        self.pascal_case: int = pascal_case
        self.screamingcase: int = screamingcase
        self.screaming_snake: int = screaming_snake
        self.kebab_case: int = kebab_case
        self.pascal_snake: int = pascal_snake
        self.snake_case_colon: int = snake_case_colon
        self.camel_case_colon: int = camel_case_colon
        self.pascal_case_colon: int = pascal_case_colon
        self.screamingcase_colon: int = screamingcase_colon
        self.screaming_snake_colon: int = screaming_snake_colon
        self.kebab_case_colon: int = kebab_case_colon
        self.pascal_snake_colon: int = pascal_snake_colon
        self.colon_object: ColonObject = colon_object
        self.snake_dot: int = snake_dot
        self.snake_at: int = snake_at
        self.snake_hash: int = snake_hash
        self.snake_dollar: int = snake_dollar
        self.snake_percentage: int = snake_percentage
        self.snake_ampersand: int = snake_ampersand
        self.snake_asterisk: int = snake_asterisk
        self._1_weird_name: str = _1_weird_name
        self.class_: str = class_
        self.for_: str = for_

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'snake_case': json_dict['snake_case'],
            'camel_case': json_dict['camelCase'],
            'pascal_case': json_dict['PascalCase'],
            'screamingcase': json_dict['SCREAMINGCASE'],
            'screaming_snake': json_dict['SCREAMING_SNAKE'],
            'kebab_case': json_dict['kebab-case'],
            'pascal_snake': json_dict['Pascal_Snake'],
            'snake_case_colon': json_dict['snake_case:colon'],
            'camel_case_colon': json_dict['camelCase:colon'],
            'pascal_case_colon': json_dict['PascalCase:Colon'],
            'screamingcase_colon': json_dict['SCREAMINGCASE:COLON'],
            'screaming_snake_colon': json_dict['SCREAMING_SNAKE:COLON'],
            'kebab_case_colon': json_dict['kebab-case:colon'],
            'pascal_snake_colon': json_dict['Pascal_Snake:Colon'],
            'colon_object': ColonObject.from_json(json_dict['colon:object']),
            'snake_dot': json_dict['snake.dot'],
            'snake_at': json_dict['snake@at'],
            'snake_hash': json_dict['snake#hash'],
            'snake_dollar': json_dict['snake$dollar'],
            'snake_percentage': json_dict['snake%percentage'],
            'snake_ampersand': json_dict['snake&ampersand'],
            'snake_asterisk': json_dict['snake*asterisk'],
            '_1_weird_name': json_dict['1-weird-name'],
            'class_': json_dict['class'],
            'for_': json_dict['for'],
        }

        return cls(**data)

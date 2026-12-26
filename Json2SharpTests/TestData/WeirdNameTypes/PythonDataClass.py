from dataclasses import dataclass
from typing import Any, Self


@dataclass
class ColonObject:
    normal_prop: int
    nested_colon: int

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'normal_prop': json_dict['normal_prop'],
            'nested_colon': json_dict['nested:colon'],
        }

        return cls(**data)


@dataclass
class Root:
    snake_case: int
    camel_case: int
    pascal_case: int
    screamingcase: int
    screaming_snake: int
    kebab_case: int
    pascal_snake: int
    snake_case_colon: int
    camel_case_colon: int
    pascal_case_colon: int
    screamingcase_colon: int
    screaming_snake_colon: int
    kebab_case_colon: int
    pascal_snake_colon: int
    colon_object: ColonObject
    snake_dot: int
    snake_at: int
    snake_hash: int
    snake_dollar: int
    snake_percentage: int
    snake_ampersand: int
    snake_asterisk: int
    _1_weird_name: str
    class_: str
    for_: str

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

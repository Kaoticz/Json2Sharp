from dataclasses import dataclass
from typing import Any, Self


@dataclass
class Data:
    text: str

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'text': json_dict['text'],
        }

        return cls(**data)


@dataclass
class NestedObject:
    id: int
    data: Data

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'id': json_dict['id'],
            'data': Data.from_json(json_dict['data']),
        }

        return cls(**data)


@dataclass
class SimpleObject:
    text: str

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'text': json_dict['text'],
        }

        return cls(**data)


@dataclass
class PropCustomColon:
    blep: str

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'blep': json_dict['blep'],
        }

        return cls(**data)


@dataclass
class Thing:
    text: str
    number: int
    int_array: list[int]
    prop_base_colon: int
    prop_custom_colon: PropCustomColon

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'text': json_dict['text'],
            'number': json_dict['number'],
            'int_array': json_dict['int_array'],
            'prop_base_colon': json_dict['prop_base:colon'],
            'prop_custom_colon': PropCustomColon.from_json(json_dict['prop_custom:colon']),
        }

        return cls(**data)


@dataclass
class Root:
    null_thing: object | None
    empty_thing: object
    thing: Thing
    simple_object: SimpleObject
    nested_object: NestedObject

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'null_thing': json_dict['null_thing'],
            'empty_thing': json_dict['empty_thing'],
            'thing': Thing.from_json(json_dict['thing']),
            'simple_object': SimpleObject.from_json(json_dict['simple_object']),
            'nested_object': NestedObject.from_json(json_dict['nested_object']),
        }

        return cls(**data)

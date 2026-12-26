from dataclasses import dataclass
from typing import Any, Self
from datetime import datetime
from uuid import UUID


@dataclass
class prop_custom_colon:
    blep: str

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'blep': json_dict['blep'],
        }

        return cls(**data)


@dataclass
class thing:
    text: str
    number: int
    int_array: list[int]
    prop_base_colon: int
    prop_custom_colon: prop_custom_colon

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'text': json_dict['text'],
            'number': json_dict['number'],
            'int_array': json_dict['int_array'],
            'prop_base_colon': json_dict['prop_base:colon'],
            'prop_custom_colon': prop_custom_colon.from_json(json_dict['prop_custom:colon']),
        }

        return cls(**data)


@dataclass
class custom_handle_types:
    id: UUID
    date: datetime
    duration: str
    null_thing: object | None
    empty_thing: object
    thing: list[thing]

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'id': UUID(json_dict['id']),
            'date': datetime.fromisoformat(json_dict['date']),
            'duration': json_dict['duration'],
            'null_thing': json_dict['null_thing'],
            'empty_thing': json_dict['empty_thing'],
            'thing': [thing.from_json(item) for item in json_dict['thing']],
        }

        return cls(**data)

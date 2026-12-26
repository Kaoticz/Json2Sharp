from typing import Any, Self
from datetime import datetime
from uuid import UUID


class prop_custom_colon:
    def __init__(
        self,
        blep: str
    ) -> None:
        self.blep: str = blep

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'blep': json_dict['blep'],
        }

        return cls(**data)


class thing:
    def __init__(
        self,
        text: str,
        number: int,
        int_array: list[int],
        prop_base_colon: int,
        prop_custom_colon: prop_custom_colon
    ) -> None:
        self.text: str = text
        self.number: int = number
        self.int_array: list[int] = int_array
        self.prop_base_colon: int = prop_base_colon
        self.prop_custom_colon: prop_custom_colon = prop_custom_colon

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


class custom_handle_types:
    def __init__(
        self,
        id: UUID,
        date: datetime,
        duration: str,
        null_thing: object | None,
        empty_thing: object,
        thing: list[thing]
    ) -> None:
        self.id: UUID = id
        self.date: datetime = date
        self.duration: str = duration
        self.null_thing: object | None = null_thing
        self.empty_thing: object = empty_thing
        self.thing: list[thing] = thing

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

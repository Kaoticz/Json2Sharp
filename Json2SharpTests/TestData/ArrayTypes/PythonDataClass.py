from dataclasses import dataclass
from typing import Any, Self


@dataclass
class NullableObjectsArrayItem:
    text: str | None
    id: int | None

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'text': json_dict.get('text'),
            'id': json_dict.get('id'),
        }

        return cls(**data)


@dataclass
class ObjectsArrayItem:
    text: str | None
    id: int | None

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'text': json_dict.get('text'),
            'id': json_dict.get('id'),
        }

        return cls(**data)


@dataclass
class NullableThingArrayItem:
    text: str

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'text': json_dict['text'],
        }

        return cls(**data)


@dataclass
class ThingArrayItem:
    text: str

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'text': json_dict['text'],
        }

        return cls(**data)


@dataclass
class Root:
    empty_array: list[object]
    int_array: list[int]
    nullable_int_array: list[int | None]
    float_array: list[float]
    nullable_float_array: list[float | None]
    string_array: list[str]
    nullable_string_array: list[str | None]
    mixed_array: list[object]
    nullable_mixed_array: list[object | None]
    thing_array: list[ThingArrayItem]
    nullable_thing_array: list[NullableThingArrayItem | None]
    null_array: list[object | None]
    objects_array: list[ObjectsArrayItem]
    nullable_objects_array: list[NullableObjectsArrayItem | None]

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'empty_array': json_dict['empty_array'],
            'int_array': json_dict['int_array'],
            'nullable_int_array': json_dict['nullable_int_array'],
            'float_array': json_dict['float_array'],
            'nullable_float_array': json_dict['nullable_float_array'],
            'string_array': json_dict['string_array'],
            'nullable_string_array': json_dict['nullable_string_array'],
            'mixed_array': json_dict['mixed_array'],
            'nullable_mixed_array': json_dict['nullable_mixed_array'],
            'thing_array': [ThingArrayItem.from_json(item) for item in json_dict['thing_array']],
            'nullable_thing_array': [NullableThingArrayItem.from_json(item) if item is not None else None for item in json_dict['nullable_thing_array']],
            'null_array': json_dict['null_array'],
            'objects_array': [ObjectsArrayItem.from_json(item) for item in json_dict['objects_array']],
            'nullable_objects_array': [NullableObjectsArrayItem.from_json(item) if item is not None else None for item in json_dict['nullable_objects_array']],
        }

        return cls(**data)

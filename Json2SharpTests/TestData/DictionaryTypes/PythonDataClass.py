from dataclasses import dataclass
from typing import Any, Self
from datetime import datetime
from uuid import UUID


@dataclass
class Mixed:
    _1: int
    _2: str

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            '_1': json_dict['1'],
            '_2': json_dict['2'],
        }

        return cls(**data)


@dataclass
class OneName:
    _1: int
    a2: int

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            '_1': json_dict['1'],
            'a2': json_dict['a2'],
        }

        return cls(**data)


@dataclass
class InArrayItem:
    y: int

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'y': json_dict['y'],
        }

        return cls(**data)


@dataclass
class OfArraysItem:
    x: int

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'x': json_dict['x'],
        }

        return cls(**data)


@dataclass
class ByDateItem:
    amount: int
    note: str | None
    tags: list[str] | None

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'amount': json_dict['amount'],
            'note': json_dict['note'],
            'tags': json_dict.get('tags'),
        }

        return cls(**data)


@dataclass
class Root:
    by_date: dict[str, ByDateItem]
    by_instant: dict[str, float]
    by_guid: dict[str, datetime]
    by_number: dict[str, UUID]
    nullable_values: dict[str, str | None]
    of_arrays: dict[str, list[OfArraysItem]]
    in_array: list[dict[str, InArrayItem] | None]
    nested: dict[str, dict[str, dict[str, list[list[int]]]]]
    one_name: OneName
    mixed: Mixed

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'by_date': json_dict['by_date'],
            'by_instant': json_dict['by_instant'],
            'by_guid': json_dict['by_guid'],
            'by_number': json_dict['by_number'],
            'nullable_values': json_dict['nullable_values'],
            'of_arrays': json_dict['of_arrays'],
            'in_array': json_dict['in_array'],
            'nested': json_dict['nested'],
            'one_name': json_dict['one_name'],
            'mixed': json_dict['mixed'],
        }

        return cls(**data)

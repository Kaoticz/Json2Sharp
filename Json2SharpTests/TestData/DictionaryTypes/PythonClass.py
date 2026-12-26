from typing import Any, Self
from datetime import datetime
from uuid import UUID


class Mixed:
    def __init__(
        self,
        _1: int,
        _2: str
    ) -> None:
        self._1: int = _1
        self._2: str = _2

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            '_1': json_dict['1'],
            '_2': json_dict['2'],
        }

        return cls(**data)


class OneName:
    def __init__(
        self,
        _1: int,
        a2: int
    ) -> None:
        self._1: int = _1
        self.a2: int = a2

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            '_1': json_dict['1'],
            'a2': json_dict['a2'],
        }

        return cls(**data)


class InArrayItem:
    def __init__(
        self,
        y: int
    ) -> None:
        self.y: int = y

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'y': json_dict['y'],
        }

        return cls(**data)


class OfArraysItem:
    def __init__(
        self,
        x: int
    ) -> None:
        self.x: int = x

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'x': json_dict['x'],
        }

        return cls(**data)


class ByDateItem:
    def __init__(
        self,
        amount: int,
        note: str | None,
        tags: list[str] | None
    ) -> None:
        self.amount: int = amount
        self.note: str | None = note
        self.tags: list[str] | None = tags

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'amount': json_dict['amount'],
            'note': json_dict['note'],
            'tags': json_dict.get('tags'),
        }

        return cls(**data)


class Root:
    def __init__(
        self,
        by_date: dict[str, ByDateItem],
        by_instant: dict[str, float],
        by_guid: dict[str, datetime],
        by_number: dict[str, UUID],
        nullable_values: dict[str, str | None],
        of_arrays: dict[str, list[OfArraysItem]],
        in_array: list[dict[str, InArrayItem] | None],
        nested: dict[str, dict[str, dict[str, list[list[int]]]]],
        one_name: OneName,
        mixed: Mixed
    ) -> None:
        self.by_date: dict[str, ByDateItem] = by_date
        self.by_instant: dict[str, float] = by_instant
        self.by_guid: dict[str, datetime] = by_guid
        self.by_number: dict[str, UUID] = by_number
        self.nullable_values: dict[str, str | None] = nullable_values
        self.of_arrays: dict[str, list[OfArraysItem]] = of_arrays
        self.in_array: list[dict[str, InArrayItem] | None] = in_array
        self.nested: dict[str, dict[str, dict[str, list[list[int]]]]] = nested
        self.one_name: OneName = one_name
        self.mixed: Mixed = mixed

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'by_date': {key: ByDateItem.from_json(value) for key, value in json_dict['by_date'].items()},
            'by_instant': json_dict['by_instant'],
            'by_guid': {key: datetime.fromisoformat(value) for key, value in json_dict['by_guid'].items()},
            'by_number': {key: UUID(value) for key, value in json_dict['by_number'].items()},
            'nullable_values': json_dict['nullable_values'],
            'of_arrays': {key: [OfArraysItem.from_json(item2) for item2 in value] for key, value in json_dict['of_arrays'].items()},
            'in_array': [{key2: InArrayItem.from_json(value2) for key2, value2 in item.items()} if item is not None else None for item in json_dict['in_array']],
            'nested': json_dict['nested'],
            'one_name': OneName.from_json(json_dict['one_name']),
            'mixed': Mixed.from_json(json_dict['mixed']),
        }

        return cls(**data)

from dataclasses import dataclass
from typing import Any, Self


@dataclass
class Root:
    int: int
    long: int
    nullable_int: object | None
    int_number: int
    uint_number: int
    long_number: int
    ulong_number: int
    big_int: int

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'int': json_dict['int'],
            'long': json_dict['long'],
            'nullable_int': json_dict['nullable_int'],
            'int_number': json_dict['int_number'],
            'uint_number': json_dict['uint_number'],
            'long_number': json_dict['long_number'],
            'ulong_number': json_dict['ulong_number'],
            'big_int': json_dict['big_int'],
        }

        return cls(**data)

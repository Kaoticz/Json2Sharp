from typing import Any, Self


class Root:
    def __init__(
        self,
        int: int,
        long: int,
        nullable_int: object | None,
        int_number: int,
        uint_number: int,
        long_number: int,
        ulong_number: int,
        big_int: int
    ) -> None:
        self.int: int = int
        self.long: int = long
        self.nullable_int: object | None = nullable_int
        self.int_number: int = int_number
        self.uint_number: int = uint_number
        self.long_number: int = long_number
        self.ulong_number: int = ulong_number
        self.big_int: int = big_int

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

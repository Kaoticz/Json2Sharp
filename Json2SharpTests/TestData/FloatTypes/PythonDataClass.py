from dataclasses import dataclass
from typing import Any, Self


@dataclass
class Root:
    float: float
    double: float
    decimal: float
    nullable_float: object | None
    float_number: float
    double_number: float
    decimal_number: float

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'float': json_dict['float'],
            'double': json_dict['double'],
            'decimal': json_dict['decimal'],
            'nullable_float': json_dict['nullable_float'],
            'float_number': json_dict['float_number'],
            'double_number': json_dict['double_number'],
            'decimal_number': json_dict['decimal_number'],
        }

        return cls(**data)

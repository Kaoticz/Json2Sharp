from dataclasses import dataclass
from typing import Any, Self


@dataclass
class Root:
    class_: str
    for_: str
    _1_number: str

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'class_': json_dict['class'],
            'for_': json_dict['for'],
            '_1_number': json_dict['1_number'],
        }

        return cls(**data)

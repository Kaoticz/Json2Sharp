from dataclasses import dataclass
from typing import Any, Self


@dataclass
class Root:
    id: int
    number: int | None
    name: str | None

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'id': json_dict['id'],
            'number': json_dict.get('number'),
            'name': json_dict.get('name'),
        }

        return cls(**data)

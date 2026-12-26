from typing import Any, Self


class Root:
    def __init__(
        self,
        id: int,
        number: int | None,
        name: str | None
    ) -> None:
        self.id: int = id
        self.number: int | None = number
        self.name: str | None = name

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'id': json_dict['id'],
            'number': json_dict.get('number'),
            'name': json_dict.get('name'),
        }

        return cls(**data)

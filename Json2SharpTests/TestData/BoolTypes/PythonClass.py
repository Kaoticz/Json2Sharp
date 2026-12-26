from typing import Any, Self


class Root:
    def __init__(
        self,
        bool: bool,
        nullable_bool: object | None,
        true_bool: bool,
        false_bool: bool
    ) -> None:
        self.bool: bool = bool
        self.nullable_bool: object | None = nullable_bool
        self.true_bool: bool = true_bool
        self.false_bool: bool = false_bool

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'bool': json_dict['bool'],
            'nullable_bool': json_dict['nullable_bool'],
            'true_bool': json_dict['true_bool'],
            'false_bool': json_dict['false_bool'],
        }

        return cls(**data)

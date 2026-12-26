from typing import Any, Self


class Root:
    def __init__(
        self,
        class_: str,
        for_: str,
        _1_number: str
    ) -> None:
        self.class_: str = class_
        self.for_: str = for_
        self._1_number: str = _1_number

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'class_': json_dict['class'],
            'for_': json_dict['for'],
            '_1_number': json_dict['1_number'],
        }

        return cls(**data)

from typing import Any, Self
from datetime import datetime
from uuid import UUID


class Root:
    def __init__(
        self,
        text: str,
        empty_text: str,
        nullable_text: object | None,
        timespan: str,
        timespans: list[str],
        nullable_timespans: list[str | None],
        date_time_offset: datetime,
        date_time_offset_array: list[datetime],
        date_time_offset_nullable_array: list[datetime | None],
        id: UUID,
        ids: list[UUID],
        nullable_ids: list[UUID | None]
    ) -> None:
        self.text: str = text
        self.empty_text: str = empty_text
        self.nullable_text: object | None = nullable_text
        self.timespan: str = timespan
        self.timespans: list[str] = timespans
        self.nullable_timespans: list[str | None] = nullable_timespans
        self.date_time_offset: datetime = date_time_offset
        self.date_time_offset_array: list[datetime] = date_time_offset_array
        self.date_time_offset_nullable_array: list[datetime | None] = date_time_offset_nullable_array
        self.id: UUID = id
        self.ids: list[UUID] = ids
        self.nullable_ids: list[UUID | None] = nullable_ids

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'text': json_dict['text'],
            'empty_text': json_dict['empty_text'],
            'nullable_text': json_dict['nullable_text'],
            'timespan': json_dict['timespan'],
            'timespans': json_dict['timespans'],
            'nullable_timespans': json_dict['nullable_timespans'],
            'date_time_offset': datetime.fromisoformat(json_dict['date_time_offset']),
            'date_time_offset_array': [datetime.fromisoformat(item) for item in json_dict['date_time_offset_array']],
            'date_time_offset_nullable_array': [datetime.fromisoformat(item) if item is not None else None for item in json_dict['date_time_offset_nullable_array']],
            'id': UUID(json_dict['id']),
            'ids': [UUID(item) for item in json_dict['ids']],
            'nullable_ids': [UUID(item) if item is not None else None for item in json_dict['nullable_ids']],
        }

        return cls(**data)

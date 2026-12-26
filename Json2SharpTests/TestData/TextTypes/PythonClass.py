from typing import Any, Self
from datetime import datetime, timedelta
from uuid import UUID


class Root:
    def __init__(
        self,
        text: str,
        empty_text: str,
        nullable_text: object | None,
        timespan: timedelta,
        timespans: list[timedelta],
        nullable_timespans: list[timedelta | None],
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
        self.timespan: timedelta = timespan
        self.timespans: list[timedelta] = timespans
        self.nullable_timespans: list[timedelta | None] = nullable_timespans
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
            'date_time_offset': json_dict['date_time_offset'],
            'date_time_offset_array': json_dict['date_time_offset_array'],
            'date_time_offset_nullable_array': json_dict['date_time_offset_nullable_array'],
            'id': json_dict['id'],
            'ids': json_dict['ids'],
            'nullable_ids': json_dict['nullable_ids'],
        }

        return cls(**data)

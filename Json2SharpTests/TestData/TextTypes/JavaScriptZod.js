import { z } from "zod";

export const Root = z.object({
    text: z.string(),
    empty_text: z.string(),
    nullable_text: z.unknown(),
    timespan: z.string(),
    timespans: z.array(z.string()),
    nullable_timespans: z.array(z.string().nullable()),
    date_time_offset: z.iso.datetime({ offset: true }),
    date_time_offset_array: z.array(z.iso.datetime({ offset: true })),
    date_time_offset_nullable_array: z.array(z.iso.datetime({ offset: true }).nullable()),
    id: z.guid(),
    ids: z.array(z.guid()),
    nullable_ids: z.array(z.guid().nullable()),
});
/** @typedef {z.infer<typeof Root>} Root */

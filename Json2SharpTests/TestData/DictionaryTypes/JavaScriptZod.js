import { z } from "zod";

export const Mixed = z.object({
    "1": z.int(),
    "2": z.string(),
});
/** @typedef {z.infer<typeof Mixed>} Mixed */

export const OneName = z.object({
    "1": z.int(),
    a2: z.int(),
});
/** @typedef {z.infer<typeof OneName>} OneName */

export const InArrayItem = z.object({
    y: z.int(),
});
/** @typedef {z.infer<typeof InArrayItem>} InArrayItem */

export const OfArraysItem = z.object({
    x: z.int(),
});
/** @typedef {z.infer<typeof OfArraysItem>} OfArraysItem */

export const ByDateItem = z.object({
    amount: z.int(),
    note: z.string().nullable(),
    tags: z.array(z.string()).optional(),
});
/** @typedef {z.infer<typeof ByDateItem>} ByDateItem */

export const Root = z.object({
    by_date: z.record(z.string(), ByDateItem),
    by_instant: z.record(z.string(), z.number()),
    by_guid: z.record(z.string(), z.iso.datetime({ offset: true })),
    by_number: z.record(z.string(), z.guid()),
    nullable_values: z.record(z.string(), z.string().nullable()),
    of_arrays: z.record(z.string(), z.array(OfArraysItem)),
    in_array: z.array(z.record(z.string(), InArrayItem).nullable()),
    nested: z.record(z.string(), z.record(z.string(), z.record(z.string(), z.array(z.array(z.number()))))),
    one_name: OneName,
    mixed: Mixed,
});
/** @typedef {z.infer<typeof Root>} Root */

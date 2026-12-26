import { z } from "zod";

export const Mixed = z.object({
    "1": z.int(),
    "2": z.string(),
});
export type Mixed = z.infer<typeof Mixed>;

export const OneName = z.object({
    "1": z.int(),
    a2: z.int(),
});
export type OneName = z.infer<typeof OneName>;

export const InArrayItem = z.object({
    y: z.int(),
});
export type InArrayItem = z.infer<typeof InArrayItem>;

export const OfArraysItem = z.object({
    x: z.int(),
});
export type OfArraysItem = z.infer<typeof OfArraysItem>;

export const ByDateItem = z.object({
    amount: z.int(),
    note: z.string().nullable(),
    tags: z.array(z.string()).optional(),
});
export type ByDateItem = z.infer<typeof ByDateItem>;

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
export type Root = z.infer<typeof Root>;

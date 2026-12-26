import { z } from "zod";

export const Data = z.object({
    text: z.string(),
});
/** @typedef {z.infer<typeof Data>} Data */

export const NestedObject = z.object({
    id: z.int(),
    data: Data,
});
/** @typedef {z.infer<typeof NestedObject>} NestedObject */

export const SimpleObject = z.object({
    text: z.string(),
});
/** @typedef {z.infer<typeof SimpleObject>} SimpleObject */

export const PropCustomColon = z.object({
    blep: z.string(),
});
/** @typedef {z.infer<typeof PropCustomColon>} PropCustomColon */

export const Thing = z.object({
    text: z.string(),
    number: z.int(),
    int_array: z.array(z.int()),
    "prop_base:colon": z.int(),
    "prop_custom:colon": PropCustomColon,
});
/** @typedef {z.infer<typeof Thing>} Thing */

export const Root = z.object({
    null_thing: z.unknown(),
    empty_thing: z.unknown(),
    thing: Thing,
    simple_object: SimpleObject,
    nested_object: NestedObject,
});
/** @typedef {z.infer<typeof Root>} Root */

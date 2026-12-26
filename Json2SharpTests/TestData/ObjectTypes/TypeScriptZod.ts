import { z } from "zod";

export const Data = z.object({
    text: z.string(),
});
export type Data = z.infer<typeof Data>;

export const NestedObject = z.object({
    id: z.int(),
    data: Data,
});
export type NestedObject = z.infer<typeof NestedObject>;

export const SimpleObject = z.object({
    text: z.string(),
});
export type SimpleObject = z.infer<typeof SimpleObject>;

export const PropCustomColon = z.object({
    blep: z.string(),
});
export type PropCustomColon = z.infer<typeof PropCustomColon>;

export const Thing = z.object({
    text: z.string(),
    number: z.int(),
    int_array: z.array(z.int()),
    "prop_base:colon": z.int(),
    "prop_custom:colon": PropCustomColon,
});
export type Thing = z.infer<typeof Thing>;

export const Root = z.object({
    null_thing: z.unknown(),
    empty_thing: z.unknown(),
    thing: Thing,
    simple_object: SimpleObject,
    nested_object: NestedObject,
});
export type Root = z.infer<typeof Root>;

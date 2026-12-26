import { z } from "zod";

export const prop_custom_colon = z.object({
    blep: z.string(),
});
export type prop_custom_colon = z.infer<typeof prop_custom_colon>;

export const thing = z.object({
    text: z.string(),
    number: z.int(),
    int_array: z.array(z.int()),
    "prop_base:colon": z.int(),
    "prop_custom:colon": prop_custom_colon,
});
export type thing = z.infer<typeof thing>;

export const custom_handle_types = z.object({
    id: z.guid(),
    date: z.iso.datetime({ offset: true }),
    duration: z.string(),
    null_thing: z.unknown(),
    empty_thing: z.unknown(),
    thing: z.array(thing),
});
export type custom_handle_types = z.infer<typeof custom_handle_types>;

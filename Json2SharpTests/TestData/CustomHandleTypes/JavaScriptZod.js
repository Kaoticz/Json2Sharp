import { z } from "zod";

export const prop_custom_colon = z.object({
    blep: z.string(),
});
/** @typedef {z.infer<typeof prop_custom_colon>} prop_custom_colon */

export const thing = z.object({
    text: z.string(),
    number: z.int(),
    int_array: z.array(z.int()),
    "prop_base:colon": z.int(),
    "prop_custom:colon": prop_custom_colon,
});
/** @typedef {z.infer<typeof thing>} thing */

export const custom_handle_types = z.object({
    id: z.guid(),
    date: z.iso.datetime({ offset: true }),
    duration: z.string(),
    null_thing: z.unknown(),
    empty_thing: z.unknown(),
    thing: z.array(thing),
});
/** @typedef {z.infer<typeof custom_handle_types>} custom_handle_types */

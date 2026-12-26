import { z } from "zod";

export const NullableObjectsArrayItem = z.object({
    text: z.string().optional(),
    id: z.int().optional(),
});
/** @typedef {z.infer<typeof NullableObjectsArrayItem>} NullableObjectsArrayItem */

export const ObjectsArrayItem = z.object({
    text: z.string().optional(),
    id: z.int().optional(),
});
/** @typedef {z.infer<typeof ObjectsArrayItem>} ObjectsArrayItem */

export const NullableThingArrayItem = z.object({
    text: z.string(),
});
/** @typedef {z.infer<typeof NullableThingArrayItem>} NullableThingArrayItem */

export const ThingArrayItem = z.object({
    text: z.string(),
});
/** @typedef {z.infer<typeof ThingArrayItem>} ThingArrayItem */

export const Root = z.object({
    empty_array: z.array(z.unknown()),
    int_array: z.array(z.int()),
    nullable_int_array: z.array(z.int().nullable()),
    float_array: z.array(z.number()),
    nullable_float_array: z.array(z.number().nullable()),
    string_array: z.array(z.string()),
    nullable_string_array: z.array(z.string().nullable()),
    mixed_array: z.array(z.unknown()),
    nullable_mixed_array: z.array(z.unknown()),
    thing_array: z.array(ThingArrayItem),
    nullable_thing_array: z.array(NullableThingArrayItem.nullable()),
    null_array: z.array(z.unknown()),
    objects_array: z.array(ObjectsArrayItem),
    nullable_objects_array: z.array(NullableObjectsArrayItem.nullable()),
});
/** @typedef {z.infer<typeof Root>} Root */

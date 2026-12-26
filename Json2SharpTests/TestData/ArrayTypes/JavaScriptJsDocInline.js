/**
 * @typedef {{
 *     empty_array: unknown[];
 *     int_array: number[];
 *     nullable_int_array: (number | null)[];
 *     float_array: number[];
 *     nullable_float_array: (number | null)[];
 *     string_array: string[];
 *     nullable_string_array: (string | null)[];
 *     mixed_array: unknown[];
 *     nullable_mixed_array: unknown[];
 *     thing_array: ThingArrayItem[];
 *     nullable_thing_array: (NullableThingArrayItem | null)[];
 *     null_array: unknown[];
 *     objects_array: ObjectsArrayItem[];
 *     nullable_objects_array: (NullableObjectsArrayItem | null)[];
 * }} Root
 */

/**
 * @typedef {{
 *     text: string;
 * }} ThingArrayItem
 */

/**
 * @typedef {{
 *     text: string;
 * }} NullableThingArrayItem
 */

/**
 * @typedef {{
 *     text?: string;
 *     id?: number;
 * }} ObjectsArrayItem
 */

/**
 * @typedef {{
 *     text?: string;
 *     id?: number;
 * }} NullableObjectsArrayItem
 */

export {};

/**
 * @typedef {Object} Root
 * @property {unknown[]} empty_array
 * @property {number[]} int_array
 * @property {(number | null)[]} nullable_int_array
 * @property {number[]} float_array
 * @property {(number | null)[]} nullable_float_array
 * @property {string[]} string_array
 * @property {(string | null)[]} nullable_string_array
 * @property {unknown[]} mixed_array
 * @property {unknown[]} nullable_mixed_array
 * @property {ThingArrayItem[]} thing_array
 * @property {(NullableThingArrayItem | null)[]} nullable_thing_array
 * @property {unknown[]} null_array
 * @property {ObjectsArrayItem[]} objects_array
 * @property {(NullableObjectsArrayItem | null)[]} nullable_objects_array
 */

/**
 * @typedef {Object} ThingArrayItem
 * @property {string} text
 */

/**
 * @typedef {Object} NullableThingArrayItem
 * @property {string} text
 */

/**
 * @typedef {Object} ObjectsArrayItem
 * @property {string} [text]
 * @property {number} [id]
 */

/**
 * @typedef {Object} NullableObjectsArrayItem
 * @property {string} [text]
 * @property {number} [id]
 */

export {};

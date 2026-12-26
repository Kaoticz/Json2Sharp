/**
 * @typedef {Object} custom_handle_types
 * @property {string} id
 * @property {string} date
 * @property {string} duration
 * @property {unknown} null_thing
 * @property {unknown} empty_thing
 * @property {thing[]} thing
 */

/**
 * @typedef {{
 *     text: string;
 *     number: number;
 *     int_array: number[];
 *     "prop_base:colon": number;
 *     "prop_custom:colon": prop_custom_colon;
 * }} thing
 */

/**
 * @typedef {Object} prop_custom_colon
 * @property {string} blep
 */

export {};

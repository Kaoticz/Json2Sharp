/**
 * @typedef {{
 *     id: string;
 *     date: string;
 *     duration: string;
 *     null_thing: unknown;
 *     empty_thing: unknown;
 *     thing: thing[];
 * }} custom_handle_types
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
 * @typedef {{
 *     blep: string;
 * }} prop_custom_colon
 */

export {};

/**
 * @typedef {{
 *     null_thing: unknown;
 *     empty_thing: unknown;
 *     thing: Thing;
 *     simple_object: SimpleObject;
 *     nested_object: NestedObject;
 * }} Root
 */

/**
 * @typedef {{
 *     text: string;
 *     number: number;
 *     int_array: number[];
 *     "prop_base:colon": number;
 *     "prop_custom:colon": PropCustomColon;
 * }} Thing
 */

/**
 * @typedef {{
 *     blep: string;
 * }} PropCustomColon
 */

/**
 * @typedef {{
 *     text: string;
 * }} SimpleObject
 */

/**
 * @typedef {{
 *     id: number;
 *     data: Data;
 * }} NestedObject
 */

/**
 * @typedef {{
 *     text: string;
 * }} Data
 */

export {};

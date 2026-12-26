/**
 * @typedef {Object} Root
 * @property {unknown} null_thing
 * @property {unknown} empty_thing
 * @property {Thing} thing
 * @property {SimpleObject} simple_object
 * @property {NestedObject} nested_object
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
 * @typedef {Object} PropCustomColon
 * @property {string} blep
 */

/**
 * @typedef {Object} SimpleObject
 * @property {string} text
 */

/**
 * @typedef {Object} NestedObject
 * @property {number} id
 * @property {Data} data
 */

/**
 * @typedef {Object} Data
 * @property {string} text
 */

export {};

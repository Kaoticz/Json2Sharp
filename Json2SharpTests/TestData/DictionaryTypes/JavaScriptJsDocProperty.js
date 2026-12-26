/**
 * @typedef {Object} Root
 * @property {Record<string, ByDateItem>} by_date
 * @property {Record<string, number>} by_instant
 * @property {Record<string, string>} by_guid
 * @property {Record<string, string>} by_number
 * @property {Record<string, string | null>} nullable_values
 * @property {Record<string, OfArraysItem[]>} of_arrays
 * @property {(Record<string, InArrayItem> | null)[]} in_array
 * @property {Record<string, Record<string, Record<string, number[][]>>>} nested
 * @property {OneName} one_name
 * @property {Mixed} mixed
 */

/**
 * @typedef {Object} ByDateItem
 * @property {number} amount
 * @property {string | null} note
 * @property {string[]} [tags]
 */

/**
 * @typedef {Object} OfArraysItem
 * @property {number} x
 */

/**
 * @typedef {Object} InArrayItem
 * @property {number} y
 */

/**
 * @typedef {{
 *     "1": number;
 *     a2: number;
 * }} OneName
 */

/**
 * @typedef {{
 *     "1": number;
 *     "2": string;
 * }} Mixed
 */

export {};

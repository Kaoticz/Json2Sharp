/**
 * @typedef {{
 *     by_date: Record<string, ByDateItem>;
 *     by_instant: Record<string, number>;
 *     by_guid: Record<string, string>;
 *     by_number: Record<string, string>;
 *     nullable_values: Record<string, string | null>;
 *     of_arrays: Record<string, OfArraysItem[]>;
 *     in_array: (Record<string, InArrayItem> | null)[];
 *     nested: Record<string, Record<string, Record<string, number[][]>>>;
 *     one_name: OneName;
 *     mixed: Mixed;
 * }} Root
 */

/**
 * @typedef {{
 *     amount: number;
 *     note: string | null;
 *     tags?: string[];
 * }} ByDateItem
 */

/**
 * @typedef {{
 *     x: number;
 * }} OfArraysItem
 */

/**
 * @typedef {{
 *     y: number;
 * }} InArrayItem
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

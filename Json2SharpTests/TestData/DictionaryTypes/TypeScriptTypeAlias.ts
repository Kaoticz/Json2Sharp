export type Root = {
    by_date: Record<string, ByDateItem>;
    by_instant: Record<string, number>;
    by_guid: Record<string, string>;
    by_number: Record<string, string>;
    nullable_values: Record<string, string | null>;
    of_arrays: Record<string, OfArraysItem[]>;
    in_array: (Record<string, InArrayItem> | null)[];
    nested: Record<string, Record<string, Record<string, number[][]>>>;
    one_name: OneName;
    mixed: Mixed;
};

export type ByDateItem = {
    amount: number;
    note: string | null;
    tags?: string[];
};

export type OfArraysItem = {
    x: number;
};

export type InArrayItem = {
    y: number;
};

export type OneName = {
    "1": number;
    a2: number;
};

export type Mixed = {
    "1": number;
    "2": string;
};

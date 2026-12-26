export type Root = {
    null_thing: unknown;
    empty_thing: unknown;
    thing: Thing;
    simple_object: SimpleObject;
    nested_object: NestedObject;
};

export type Thing = {
    text: string;
    number: number;
    int_array: number[];
    "prop_base:colon": number;
    "prop_custom:colon": PropCustomColon;
};

export type PropCustomColon = {
    blep: string;
};

export type SimpleObject = {
    text: string;
};

export type NestedObject = {
    id: number;
    data: Data;
};

export type Data = {
    text: string;
};

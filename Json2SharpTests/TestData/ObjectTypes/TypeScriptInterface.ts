export interface Root {
    null_thing: unknown;
    empty_thing: unknown;
    thing: Thing;
    simple_object: SimpleObject;
    nested_object: NestedObject;
}

export interface Thing {
    text: string;
    number: number;
    int_array: number[];
    "prop_base:colon": number;
    "prop_custom:colon": PropCustomColon;
}

export interface PropCustomColon {
    blep: string;
}

export interface SimpleObject {
    text: string;
}

export interface NestedObject {
    id: number;
    data: Data;
}

export interface Data {
    text: string;
}

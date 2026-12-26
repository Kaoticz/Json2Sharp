export type custom_handle_types = {
    id: string;
    date: string;
    duration: string;
    null_thing: unknown;
    empty_thing: unknown;
    thing: thing[];
};

export type thing = {
    text: string;
    number: number;
    int_array: number[];
    "prop_base:colon": number;
    "prop_custom:colon": prop_custom_colon;
};

export type prop_custom_colon = {
    blep: string;
};

import { z } from "zod";

export const ColonObject = z.object({
    normal_prop: z.int(),
    "nested:colon": z.int(),
});
/** @typedef {z.infer<typeof ColonObject>} ColonObject */

export const Root = z.object({
    snake_case: z.int(),
    camelCase: z.int(),
    PascalCase: z.int(),
    SCREAMINGCASE: z.int(),
    SCREAMING_SNAKE: z.int(),
    "kebab-case": z.int(),
    Pascal_Snake: z.int(),
    "snake_case:colon": z.int(),
    "camelCase:colon": z.int(),
    "PascalCase:Colon": z.int(),
    "SCREAMINGCASE:COLON": z.int(),
    "SCREAMING_SNAKE:COLON": z.int(),
    "kebab-case:colon": z.int(),
    "Pascal_Snake:Colon": z.int(),
    "colon:object": ColonObject,
    "snake.dot": z.int(),
    "snake@at": z.int(),
    "snake#hash": z.int(),
    snake$dollar: z.int(),
    "snake%percentage": z.int(),
    "snake&ampersand": z.int(),
    "snake*asterisk": z.int(),
    "1-weird-name": z.string(),
    class: z.string(),
    for: z.string(),
});
/** @typedef {z.infer<typeof Root>} Root */

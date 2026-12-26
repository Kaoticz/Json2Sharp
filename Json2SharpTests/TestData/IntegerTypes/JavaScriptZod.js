import { z } from "zod";

export const Root = z.object({
    int: z.int(),
    long: z.int(),
    nullable_int: z.unknown(),
    int_number: z.int(),
    uint_number: z.int(),
    long_number: z.int(),
    ulong_number: z.number(),
    big_int: z.number(),
});
/** @typedef {z.infer<typeof Root>} Root */

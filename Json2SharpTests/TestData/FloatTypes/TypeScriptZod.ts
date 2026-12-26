import { z } from "zod";

export const Root = z.object({
    float: z.number(),
    double: z.number(),
    decimal: z.number(),
    nullable_float: z.unknown(),
    float_number: z.number(),
    double_number: z.number(),
    decimal_number: z.number(),
});
export type Root = z.infer<typeof Root>;

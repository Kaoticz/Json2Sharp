import { z } from "zod";

export const Root = z.object({
    bool: z.boolean(),
    nullable_bool: z.unknown(),
    true_bool: z.boolean(),
    false_bool: z.boolean(),
});
/** @typedef {z.infer<typeof Root>} Root */

import { z } from "zod";

export const Root = z.object({
    class: z.string(),
    for: z.string(),
    "1_number": z.string(),
});
/** @typedef {z.infer<typeof Root>} Root */

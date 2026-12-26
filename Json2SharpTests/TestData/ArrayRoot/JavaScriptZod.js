import { z } from "zod";

export const Root = z.object({
    id: z.int(),
    number: z.int().optional(),
    name: z.string().optional(),
});
/** @typedef {z.infer<typeof Root>} Root */

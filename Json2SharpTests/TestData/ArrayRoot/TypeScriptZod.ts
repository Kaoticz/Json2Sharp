import { z } from "zod";

export const Root = z.object({
    id: z.int(),
    number: z.int().optional(),
    name: z.string().optional(),
});
export type Root = z.infer<typeof Root>;

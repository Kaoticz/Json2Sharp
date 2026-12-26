import { z } from "zod";

export const Root = z.object({
    class: z.string(),
    for: z.string(),
    "1_number": z.string(),
});
export type Root = z.infer<typeof Root>;

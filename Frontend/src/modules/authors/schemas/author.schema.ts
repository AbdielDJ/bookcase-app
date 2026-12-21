import { z } from 'zod'

export const authorSchema = z.object({
  name: z.string()
    .trim()
    .min(2, 'El nombre debe tener al menos 2 caracteres')
    .max(100, 'Máximo 100 caracteres'),

  biography: z.string()
    .max(2000, 'Máximo 2000 caracteres')
    .nullish(),

  nationality: z.string()
    .max(100, 'Máximo 100 caracteres')
    .nullish(),

  photoUrl: z.string()
    .max(2048, 'Máximo 2048 caracteres')
    .refine(
      value => value === '' ||
        (z.string().url().safeParse(value).success &&
          /^https?:\/\//i.test(value)),
      'Introduce una URL HTTP o HTTPS válida'
    )
    .nullish(),
})
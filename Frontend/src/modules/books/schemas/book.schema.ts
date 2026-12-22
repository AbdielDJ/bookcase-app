import { z } from 'zod'

export const bookSchema = z.object({
  title: z.string()
    .trim()
    .min(1, 'El título es obligatorio')
    .max(150, 'Máximo 150 caracteres'),

  authorId: z.number({
    required_error: 'Selecciona un autor',
    invalid_type_error: 'Selecciona un autor',
  })
    .int()
    .positive('Selecciona un autor'),

  genre: z.string()
    .max(100, 'Máximo 100 caracteres')
    .nullish(),

  synopsis: z.string()
    .max(3000, 'Máximo 3000 caracteres')
    .nullish(),

  publicationYear: z.union([
    z.number()
      .int()
      .min(1, 'Año inválido')
      .max(2100, 'Año inválido'),
    z.literal('').transform(() => null),
  ]).nullish(),

  pageCount: z.union([
    z.number()
      .int()
      .min(1, 'Debe tener al menos una página')
      .max(2147483647, 'Cantidad inválida'),
    z.literal('').transform(() => null),
  ]).nullish(),

  coverUrl: z.string()
    .max(2048, 'Máximo 2048 caracteres')
    .refine(
      value => value === '' ||
        (z.string().url().safeParse(value).success &&
          /^https?:\/\//i.test(value)),
      'Introduce una URL HTTP o HTTPS válida'
    )
    .nullish(),
})
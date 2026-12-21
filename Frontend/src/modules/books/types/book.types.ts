export interface Book {
  id: number
  title: string
  authorId: number
  authorName?: string
  genre?: string | null
  synopsis?: string | null
  publicationYear?: number | null
  pageCount?: number | null
  coverUrl?: string | null
}

export type BookPayload = Omit<Book, 'id' | 'authorName'>
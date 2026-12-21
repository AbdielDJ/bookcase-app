export interface Author {
  id: number
  name: string
  biography?: string | null
  nationality?: string | null
  photoUrl?: string | null
}

export type AuthorPayload = Omit<Author, 'id'>
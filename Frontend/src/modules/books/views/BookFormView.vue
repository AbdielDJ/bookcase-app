<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { RouterLink, useRoute, useRouter } from 'vue-router'
import { useForm } from 'vee-validate'
import { toTypedSchema } from '@vee-validate/zod'
import BaseField from '@/shared/components/BaseField.vue'
import { getErrorMessage } from '@/core/api/errors'
import { authorsService } from '@/modules/authors/services/authors.service'
import type { Author } from '@/modules/authors/types/author.types'
import { bookSchema } from '../schemas/book.schema'
import { booksService } from '../services/books.service'

const route = useRoute()
const router = useRouter()

const id = computed(() => route.params.id ? Number(route.params.id) : null)
const isEdit = computed(() => id.value !== null)

const authors = ref<Author[]>([])
const loading = ref(true)
const loadFailed = ref(false)
const serverError = ref('')

const { handleSubmit, errors, defineField, isSubmitting, setValues } = useForm({
  validationSchema: toTypedSchema(bookSchema),
  initialValues: {
    title: '',
    authorId: 0,
    genre: '',
    synopsis: '',
    publicationYear: null,
    pageCount: null,
    coverUrl: '',
  },
})

const [title, titleAttrs] = defineField('title')
const [authorId, authorIdAttrs] = defineField('authorId')
const [genre, genreAttrs] = defineField('genre')
const [synopsis, synopsisAttrs] = defineField('synopsis')
const [publicationYear, publicationYearAttrs] = defineField('publicationYear')
const [pageCount, pageCountAttrs] = defineField('pageCount')
const [coverUrl, coverUrlAttrs] = defineField('coverUrl')

onMounted(async () => {
  try {
    authors.value = await authorsService.getAll()

    if (id.value !== null) {
      const book = await booksService.getById(id.value)

      setValues({
        title: book.title,
        authorId: book.authorId,
        genre: book.genre ?? '',
        synopsis: book.synopsis ?? '',
        publicationYear: book.publicationYear ?? null,
        pageCount: book.pageCount ?? null,
        coverUrl: book.coverUrl ?? '',
      })
    }
  } catch (e) {
    loadFailed.value = true
    serverError.value = getErrorMessage(e, 'No se pudieron cargar los datos.')
  } finally {
    loading.value = false
  }
})

const onSubmit = handleSubmit(async (values) => {
  if (loadFailed.value) return

  serverError.value = ''

  const payload = {
    title: values.title,
    authorId: values.authorId,
    genre: values.genre?.trim() || null,
    synopsis: values.synopsis?.trim() || null,
    publicationYear: values.publicationYear ?? null,
    pageCount: values.pageCount ?? null,
    coverUrl: values.coverUrl?.trim() || null,
  }

  try {
    if (id.value !== null) {
      await booksService.update(id.value, payload)
    } else {
      await booksService.create(payload)
    }

    router.push({ name: 'books' })
  } catch (e) {
    serverError.value = getErrorMessage(e, 'No se pudo guardar el libro.')
  }
})
</script>

<template>
  <section>
    <div class="page-head">
      <h1>{{ isEdit ? 'Editar libro' : 'Nuevo libro' }}</h1>
    </div>

    <p v-if="loading">Cargando...</p>

    <div v-else-if="loadFailed">
      <p class="error">{{ serverError }}</p>
      <RouterLink :to="{ name: 'books' }">Volver</RouterLink>
    </div>

    <form v-else class="form-card" novalidate @submit.prevent="onSubmit">

      <BaseField v-model="title" v-bind="titleAttrs"
        label="Título" :error="errors.title" />

      <div class="field">
        <label for="author">Autor</label>
        <select id="author" v-model.number="authorId" v-bind="authorIdAttrs">
          <option :value="0" disabled>Selecciona un autor</option>
          <option v-for="author in authors" :key="author.id" :value="author.id">
            {{ author.name }}
          </option>
        </select>
        <small class="error">{{ errors.authorId }}</small>
      </div>

      <div class="field">
        <label for="genre">Género</label>
        <input id="genre" v-model="genre" v-bind="genreAttrs"
          maxlength="100" placeholder="Ej. Fantasía" />
        <small class="error">{{ errors.genre }}</small>
      </div>

      <div class="field">
        <label for="year">Año de publicación</label>
        <input id="year" v-model.number="publicationYear"
          v-bind="publicationYearAttrs" type="number" min="1" max="2100" />
        <small class="error">{{ errors.publicationYear }}</small>
      </div>

      <div class="field">
        <label for="pages">Cantidad de páginas</label>
        <input id="pages" v-model.number="pageCount"
          v-bind="pageCountAttrs" type="number" min="1" />
        <small class="error">{{ errors.pageCount }}</small>
      </div>

      <div class="field">
        <label for="synopsis">Sinopsis</label>
        <textarea id="synopsis" v-model="synopsis" v-bind="synopsisAttrs"
          rows="5" maxlength="3000"></textarea>
                <small class="error">{{ errors.synopsis }}</small>
      </div>

      <div class="field">
        <label for="coverUrl">URL de la portada</label>
        <input
          id="coverUrl"
          v-model="coverUrl"
          v-bind="coverUrlAttrs"
          type="url"
          maxlength="2048"
          placeholder="https://..."
        />
        <small class="error">{{ errors.coverUrl }}</small>
      </div>

      <p v-if="serverError" class="error">
        {{ serverError }}
      </p>

      <div class="form-actions">
        <RouterLink :to="{ name: 'books' }" class="btn-outline">
          Cancelar
        </RouterLink>

        <button type="submit" class="btn" :disabled="isSubmitting">
          {{ isSubmitting ? 'Guardando...' : 'Guardar' }}
        </button>
      </div>
    </form>
  </section>
</template>

<style scoped>
textarea {
  width: 100%;
  box-sizing: border-box;
  padding: 12px;
  border: 1px solid #d1d5db;
  border-radius: 8px;
  font: inherit;
  resize: vertical;
}
</style>
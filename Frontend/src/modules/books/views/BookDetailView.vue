<script setup lang="ts">
import { ref, watch } from 'vue'
import { RouterLink, useRoute } from 'vue-router'
import { booksService } from '../services/books.service'
import { getErrorMessage } from '@/core/api/errors'
import type { Book } from '../types/book.types'

const route = useRoute()
const book = ref<Book | null>(null)
const loading = ref(true)
const error = ref('')
const imageFailed = ref(false)

watch(() => route.params.id, async (id) => {
  loading.value = true
  error.value = ''
  book.value = null
  imageFailed.value = false

  try {
    book.value = await booksService.getById(Number(id))
  } catch (e) {
    error.value = getErrorMessage(e, 'No se pudo cargar el libro.')
  } finally {
    loading.value = false
  }
}, { immediate: true })
</script>

<template>
  <section class="book-detail">

    <div class="detail-navigation">
      <span>03 / THE BOOK EXPERIENCE</span>

      <RouterLink
        :to="{ name: 'books' }"
        class="btn-outline"
      >
        ← Volver a la biblioteca
      </RouterLink>
    </div>

    <p v-if="loading">Cargando libro...</p>
    <p v-else-if="error" class="error">{{ error }}</p>

    <template v-else-if="book">

      <header class="detail-header">
        <span class="section-label">
          BOOKCASE® — THE COLLECTION
        </span>

        <h1>{{ book.title }}<span>.</span></h1>

        <p>{{ book.authorName ?? book.authorId }}</p>
      </header>

      <div class="detail-layout">

        <!-- PORTADA -->

        <div class="cover-section">
          <div class="detail-cover">
            <img
              v-if="book.coverUrl && !imageFailed"
              :src="book.coverUrl"
              :alt="book.title"
              @error="imageFailed = true"
            />

            <div v-else class="cover-placeholder">
              <span>✳</span>
              <strong>{{ book.title }}</strong>
              <small>BOOKCASE EDITION</small>
            </div>
          </div>

          <div class="cover-caption">
            <span>BOOK / {{ book.id }}</span>
            <span>BOOKCASE®</span>
          </div>
        </div>

        <!-- INFORMACIÓN -->

        <div class="detail-information">

          <div class="information-heading">
            <span>01 / INFORMATION</span>
            <span class="symbol" aria-hidden="true">✳</span>
          </div>

          <h2>Sobre el libro.</h2>

          <div class="metadata">

            <div class="metadata-item">
              <span>AUTOR</span>
              <strong>
                {{ book.authorName ?? book.authorId }}
              </strong>
            </div>

            <div class="metadata-item">
              <span>GÉNERO</span>
              <strong>
                {{ book.genre || 'No especificado' }}
              </strong>
            </div>

            <div class="metadata-item">
              <span>PUBLICACIÓN</span>
              <strong>
                {{ book.publicationYear ?? 'No especificado' }}
              </strong>
            </div>

            <div class="metadata-item">
              <span>PÁGINAS</span>
              <strong>
                {{ book.pageCount ?? 'No especificado' }}
              </strong>
            </div>

          </div>

          <div class="synopsis">
            <span class="section-label">02 / THE STORY</span>

            <h2>Sinopsis.</h2>

            <p>
              {{ book.synopsis || 'Sin sinopsis disponible.' }}
            </p>
          </div>

          <RouterLink
            :to="{
              name: 'book-edit',
              params: { id: book.id }
            }"
            class="btn edit-button"
          >
            Editar libro ↗
          </RouterLink>

        </div>
      </div>

      <div class="closing-banner">
        <span>EVERY BOOK HAS A STORY.</span>
        <span aria-hidden="true">✳</span>
      </div>

    </template>
  </section>
</template>

<style scoped>

/* NAVEGACIÓN */

.detail-navigation {
  display: flex;
  align-items: center;
  justify-content: space-between;
  flex-wrap: wrap;
  gap: 1rem;
  padding-bottom: 1.5rem;
  border-bottom: 1px solid var(--dark);
}

.detail-navigation > span,
.section-label {
  font-size: 0.75rem;
  font-weight: 700;
  letter-spacing: 2px;
  color: var(--primary);
}

/* TÍTULO */

.detail-header {
  padding: 3rem 0;
  animation: revealDetail 0.7s ease both;
}

.detail-header h1 {
  font-size: clamp(3rem, 9vw, 8rem);
  line-height: 0.95;
  letter-spacing: -0.07em;
  margin: 1rem 0;
  overflow-wrap: anywhere;
}

.detail-header h1 span {
  color: var(--primary);
}

.detail-header p {
  color: var(--muted);
  font-size: 1.3rem;
  margin: 0;
}

/* DISTRIBUCIÓN */

.detail-layout {
  display: grid;
  grid-template-columns: minmax(0, 0.85fr) minmax(0, 1.15fr);
  gap: clamp(2rem, 5vw, 5rem);
  align-items: start;
  animation: revealDetail 0.8s ease both;
}

/* PORTADA */

.detail-cover {
  aspect-ratio: 3 / 4;
  background: #ded7ef;
  overflow: hidden;
}

.detail-cover img {
  display: block;
  width: 100%;
  height: 100%;
  object-fit: contain;
  transition: transform 0.5s ease;
}

.detail-cover:hover img {
  transform: scale(1.03);
}

.cover-placeholder {
  width: 100%;
  height: 100%;
  background: var(--primary);
  color: white;
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  padding: 2rem;
}

.cover-placeholder span {
  font-size: clamp(4rem, 10vw, 8rem);
}

.cover-placeholder strong {
  font-size: clamp(2rem, 4vw, 4rem);
  line-height: 1;
  overflow-wrap: anywhere;
}

.cover-placeholder small {
  font-weight: 700;
  letter-spacing: 2px;
}

.cover-caption {
  display: flex;
  justify-content: space-between;
  gap: 1rem;
  margin-top: 1rem;
  font-size: 0.75rem;
  font-weight: 700;
  letter-spacing: 1px;
}

/* INFORMACIÓN */

.information-heading {
  display: flex;
  align-items: center;
  justify-content: space-between;
  color: var(--primary);
  font-size: 0.75rem;
  font-weight: 700;
  letter-spacing: 2px;
}

.symbol {
  font-size: 3rem;
  line-height: 1;
  animation: rotateSymbol 20s linear infinite;
}

.detail-information h2 {
  font-size: clamp(2rem, 4vw, 4rem);
  letter-spacing: -0.06em;
  margin: 1rem 0 2rem;
}

.metadata {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  border-top: 1px solid var(--dark);
}

.metadata-item {
  display: flex;
  flex-direction: column;
  gap: 0.6rem;
  padding: 1.5rem 1rem 1.5rem 0;
  border-bottom: 1px solid var(--border);
}

.metadata-item span {
  color: var(--primary);
  font-size: 0.7rem;
  font-weight: 700;
  letter-spacing: 1px;
}

.metadata-item strong {
  font-size: 1.1rem;
  overflow-wrap: anywhere;
}

/* SINOPSIS */

.synopsis {
  margin-top: 3rem;
}

.synopsis h2 {
  margin-bottom: 1rem;
}

.synopsis p {
  color: var(--muted);
  font-size: 1.05rem;
  line-height: 1.8;
  white-space: pre-wrap;
  overflow-wrap: anywhere;
}

.edit-button {
  margin-top: 1.5rem;
}

/* BANNER FINAL */

.closing-banner {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 1rem;
  background: var(--primary);
  color: white;
  padding: 2rem;
  margin-top: 4rem;
  font-family: 'Space Grotesk', sans-serif;
  font-size: clamp(1.5rem, 4vw, 3.5rem);
  font-weight: 700;
  letter-spacing: -0.05em;
}

/* ANIMACIONES */

@keyframes revealDetail {
  from {
    opacity: 0;
    transform: translateY(30px);
  }

  to {
    opacity: 1;
    transform: translateY(0);
  }
}

@keyframes rotateSymbol {
  from {
    transform: rotate(0deg);
  }

  to {
    transform: rotate(360deg);
  }
}

/* RESPONSIVE */

@media (max-width: 768px) {
  .detail-layout {
    grid-template-columns: 1fr;
  }

  .detail-header {
    padding: 2rem 0;
  }

  .cover-section {
    width: 100%;
    max-width: 450px;
    margin: 0 auto;
  }

  .closing-banner {
    padding: 1.5rem;
  }
}

@media (prefers-reduced-motion: reduce) {
  .detail-header,
  .detail-layout,
  .symbol {
    animation: none;
  }
}

</style>
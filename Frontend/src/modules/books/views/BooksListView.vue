<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import ConfirmDialog from '@/shared/components/ConfirmDialog.vue'
import { getErrorMessage } from '@/core/api/errors'
import { booksService } from '../services/books.service'
import type { Book } from '../types/book.types'

const books = ref<Book[]>([])
const loading = ref(true)
const error = ref('')
const actionError = ref('')
const toDelete = ref<Book | null>(null)

onMounted(async () => {
  try {
    books.value = await booksService.getAll()
  } catch (e) {
    error.value = getErrorMessage(e, 'No se pudieron cargar los libros.')
  } finally {
    loading.value = false
  }
})

async function confirmDelete() {
  const target = toDelete.value
  toDelete.value = null

  if (!target) return

  actionError.value = ''

  try {
    await booksService.remove(target.id)
    books.value = books.value.filter((b) => b.id !== target.id)
  } catch (e) {
    actionError.value = getErrorMessage(e, 'No se pudo eliminar el libro.')
  }
}
</script>

<template>
  <section class="library">

    <!-- HERO -->

    <div class="library-hero">
      <div class="hero-top">
        <span>THE READING EXPERIENCE</span>
        <span>EST. 2026</span>
      </div>

      <div class="hero-content">
        <h1 class="hero-title">
          <span>READ.</span>
          <span class="purple">IMAGINE.</span>
          <span>DISCOVER.</span>
        </h1>

        <div class="hero-symbol" aria-hidden="true">✳</div>
      </div>

      <div class="hero-bottom">
        <p>
          Cada libro es una puerta hacia un mundo diferente.
        </p>

        <a href="#collection" class="scroll-button"
           aria-label="Ir a la colección">
          ↓
        </a>
      </div>
    </div>

    <!-- COLLECTION -->

    <div id="collection" class="collection-head">
      <div>
        <span class="section-label">01 / THE COLLECTION</span>
        <h2>Mi biblioteca.</h2>
        <p>{{ books.length }} libros en tu colección</p>
      </div>

      <RouterLink :to="{ name: 'book-create' }" class="btn">
        + Nuevo libro
      </RouterLink>
    </div>

    <p v-if="loading">Cargando biblioteca...</p>
    <p v-else-if="error" class="error">{{ error }}</p>

    <template v-else>
      <p v-if="actionError" class="error">{{ actionError }}</p>

      <p v-if="!books.length">
        Aún no hay libros registrados.
      </p>

      <div v-else class="book-grid">
        <article
          v-for="book in books"
          :key="book.id"
          class="book-item"
        >
          <RouterLink
            :to="{ name: 'book-detail', params: { id: book.id } }"
            class="cover-link"
          >
            <div class="book-cover">
              <img
                v-if="book.coverUrl"
                :src="book.coverUrl"
                :alt="book.title"
                loading="lazy"
                @error="book.coverUrl = null"
              />

              <div v-else class="cover-placeholder">
                <span>✳</span>
                <strong>{{ book.title }}</strong>
              </div>

              <span class="cover-arrow">↗</span>
            </div>
          </RouterLink>

          <div class="book-info">
            <span class="book-genre">
              {{ book.genre || 'LIBRO' }}
            </span>

            <h3>{{ book.title }}</h3>

            <p>{{ book.authorName ?? book.authorId }}</p>

            <div class="book-meta">
              <span v-if="book.publicationYear">
                {{ book.publicationYear }}
              </span>

              <span v-if="book.pageCount">
                {{ book.pageCount }} páginas
              </span>
            </div>

            <div class="book-actions">
              <RouterLink
                :to="{ name: 'book-detail', params: { id: book.id } }"
                class="detail-link"
              >
                Ver detalles ↗
              </RouterLink>

              <RouterLink
                :to="{ name: 'book-edit', params: { id: book.id } }"
                class="btn-outline btn-sm"
              >
                Editar
              </RouterLink>

              <button
                type="button"
                class="btn btn-danger btn-sm"
                @click="toDelete = book"
              >
                Eliminar
              </button>
            </div>
          </div>
        </article>
      </div>
    </template>

    <ConfirmDialog
      :open="toDelete !== null"
      title="Eliminar libro"
      :message="`¿Seguro que quieres eliminar «${toDelete?.title ?? ''}»? Esta acción no se puede deshacer.`"
      @confirm="confirmDelete"
      @cancel="toDelete = null"
    />
  </section>
</template>

<style scoped>
/* HERO */

.library-hero {
  padding: 1rem 0 3rem;
  border-bottom: 1px solid var(--dark);
}

.hero-top {
  display: flex;
  justify-content: space-between;
  gap: 1rem;
  font-size: 0.75rem;
  font-weight: 700;
  letter-spacing: 2px;
}

.hero-content {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 3rem 0;
  overflow: hidden;
}

.hero-title {
  margin: 0;
  font-size: clamp(3rem, 10vw, 9rem);
  line-height: 0.88;
  letter-spacing: -0.08em;
}

.hero-title span {
  display: block;
  animation: textReveal 0.8s ease both;
}

.hero-title span:nth-child(2) {
  animation-delay: 0.15s;
}

.hero-title span:nth-child(3) {
  animation-delay: 0.3s;
}

.purple {
  color: var(--primary);
}

.hero-symbol {
  font-size: clamp(5rem, 20vw, 19rem);
  color: var(--primary);
  line-height: 1;
  animation: rotateSymbol 25s linear infinite;
}

.hero-bottom {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 1rem;
}

.hero-bottom p {
  max-width: 380px;
  font-size: 1.1rem;
}

.scroll-button {
  display: grid;
  place-items: center;
  width: 60px;
  height: 60px;
  flex-shrink: 0;
  background: var(--primary);
  color: white;
  border-radius: 50%;
  font-size: 2rem;
  transition: transform 0.3s;
}

.scroll-button:hover {
  transform: translateY(5px);
}

/* COLLECTION */

.collection-head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 1rem;
  padding: 3rem 0;
  scroll-margin-top: 130px;
}

.section-label {
  color: var(--primary);
  font-size: 0.75rem;
  font-weight: 700;
  letter-spacing: 2px;
}

.collection-head h2 {
  font-size: clamp(2.5rem, 5vw, 5rem);
  letter-spacing: -0.06em;
  margin: 0.5rem 0;
}

.collection-head p {
  color: var(--muted);
  margin: 0;
}

/* BOOK GRID */

.book-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(240px, 1fr));
  gap: 2rem;
}

.book-item {
  min-width: 0;
  border-bottom: 1px solid var(--dark);
  padding-bottom: 1.5rem;
  animation: textReveal 0.6s ease both;
}

.cover-link {
  display: block;
}

.book-cover {
  position: relative;
  aspect-ratio: 3 / 4;
  background: #ded7ef;
  overflow: hidden;
}

.book-cover img {
  width: 100%;
  height: 100%;
  object-fit: cover;
  transition: transform 0.5s ease;
}

.book-item:hover .book-cover img {
  transform: scale(1.06);
}

.cover-placeholder {
  height: 100%;
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  padding: 1.5rem;
  background: var(--primary);
  color: white;
  overflow-wrap: anywhere;
}

.cover-placeholder span {
  font-size: 5rem;
}

.cover-placeholder strong {
  font-size: 1.8rem;
}

.cover-arrow {
  position: absolute;
  bottom: 1rem;
  right: 1rem;
  display: grid;
  place-items: center;
  width: 45px;
  height: 45px;
  background: white;
  color: var(--dark);
  border-radius: 50%;
  font-size: 1.5rem;
  transition: background 0.3s;
}

.cover-link:hover .cover-arrow {
  background: var(--primary);
  color: white;
}

.book-info {
  padding-top: 1rem;
}

.book-genre {
  font-size: 0.7rem;
  font-weight: 700;
  letter-spacing: 1px;
  color: var(--primary);
  text-transform: uppercase;
}

.book-info h3 {
  margin: 0.5rem 0;
  font-size: 1.6rem;
  overflow-wrap: anywhere;
}

.book-info p {
  margin: 0;
  color: var(--muted);
}

.book-meta {
  display: flex;
  gap: 1rem;
  margin-top: 0.8rem;
  font-size: 0.8rem;
  color: var(--muted);
}

.book-actions {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 0.6rem;
  margin-top: 1.2rem;
}

.detail-link {
  color: var(--primary);
  font-size: 0.85rem;
  font-weight: 700;
}

/* ANIMATIONS */

@keyframes textReveal {
  from {
    opacity: 0;
    transform: translateY(35px);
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
  .hero-content {
    padding: 2rem 0;
  }

  .hero-symbol {
    font-size: 4rem;
  }

  .hero-title {
    font-size: clamp(2.5rem, 10vw, 5rem);
  }

  .collection-head {
    flex-wrap: wrap;
  }

  .book-grid {
    grid-template-columns: repeat(auto-fill, minmax(200px, 1fr));
  }
}

@media (prefers-reduced-motion: reduce) {
  .hero-symbol,
  .hero-title span,
  .book-item {
    animation: none;
  }
}
</style>
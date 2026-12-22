<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import ConfirmDialog from '@/shared/components/ConfirmDialog.vue'
import { getErrorMessage } from '@/core/api/errors'
import { authorsService } from '../services/authors.service'
import type { Author } from '../types/author.types'

const authors = ref<Author[]>([])
const loading = ref(true)
const error = ref('')
const actionError = ref('')
const toDelete = ref<Author | null>(null)

onMounted(async () => {
  try {
    authors.value = await authorsService.getAll()
  } catch (e) {
    error.value = getErrorMessage(e, 'No se pudieron cargar los autores.')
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
    await authorsService.remove(target.id)
    authors.value = authors.value.filter((a) => a.id !== target.id)
  } catch (e) {
    actionError.value = getErrorMessage(e, 'No se pudo eliminar el autor.')
  }
}
</script>

<template>
  <section class="authors-page">

    <!-- HERO -->

    <div class="authors-hero">
      <div class="hero-top">
        <span>THE PEOPLE BEHIND THE STORIES</span>
        <span>BOOKCASE® 2026</span>
      </div>

      <div class="hero-content">
        <h1 class="hero-title">
          <span>GREAT.</span>
          <span class="purple">MINDS.</span>
          <span>STORIES.</span>
        </h1>

        <div class="hero-symbol" aria-hidden="true">
          <div class="symbol-circle"></div>
          <div class="symbol-circle"></div>
        </div>
      </div>

      <div class="hero-bottom">
        <p>
          Detrás de cada gran historia existe una mente
          capaz de imaginar lo extraordinario.
        </p>

        <a
          href="#authors-collection"
          class="scroll-button"
          aria-label="Explorar autores"
        >
          ↓
        </a>
      </div>
    </div>

    <!-- AUTHORS COLLECTION -->

    <div id="authors-collection" class="collection-head">
      <div>
        <span class="section-label">02 / THE AUTHORS</span>
        <h2>Nuestros autores.</h2>
        <p>{{ authors.length }} autores registrados</p>
      </div>

      <RouterLink
        :to="{ name: 'author-create' }"
        class="btn"
      >
        + Nuevo autor
      </RouterLink>
    </div>

    <p v-if="loading">Cargando autores...</p>

    <p v-else-if="error" class="error">
      {{ error }}
    </p>

    <template v-else>
      <p v-if="actionError" class="error">
        {{ actionError }}
      </p>

      <p v-if="!authors.length">
        Aún no hay autores registrados.
      </p>

      <div v-else class="authors-grid">

        <article
          v-for="(author, index) in authors"
          :key="author.id"
          class="author-item"
        >

          <!-- PHOTO -->

          <div class="author-photo">
            <img
              v-if="author.photoUrl"
              :src="author.photoUrl"
              :alt="author.name"
              loading="lazy"
              @error="author.photoUrl = null"
            />

            <div v-else class="photo-placeholder">
              <span>
                {{ author.name.charAt(0).toUpperCase() }}
              </span>
            </div>

            <span class="author-number">
              {{ String(index + 1).padStart(2, '0') }}
            </span>

            <span class="photo-symbol" aria-hidden="true">
              ✳
            </span>
          </div>

          <!-- INFORMATION -->

          <div class="author-info">
            <span class="author-nationality">
              {{ author.nationality || 'AUTOR' }}
            </span>

            <h3>{{ author.name }}</h3>

            <p class="author-biography">
              {{ author.biography || 'Biografía no disponible.' }}
            </p>

            <div class="author-actions">
              <RouterLink
                :to="{
                  name: 'author-edit',
                  params: { id: author.id }
                }"
                class="btn-outline btn-sm"
              >
                Editar ↗
              </RouterLink>

              <button
                type="button"
                class="btn btn-danger btn-sm"
                @click="toDelete = author"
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
      title="Eliminar autor"
      :message="`¿Seguro que quieres eliminar a ${toDelete?.name ?? ''}? Esta acción no se puede deshacer.`"
      @confirm="confirmDelete"
      @cancel="toDelete = null"
    />

  </section>
</template>

<style scoped>

/* ===== HERO ===== */

.authors-hero {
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
  gap: 2rem;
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

/* ===== GEOMETRIC SYMBOL ===== */

.hero-symbol {
  position: relative;
  width: clamp(90px, 22vw, 300px);
  aspect-ratio: 1;
  flex-shrink: 0;
  animation: rotateSymbol 20s linear infinite;
}

.symbol-circle {
  position: absolute;
  width: 72%;
  height: 72%;
  border: clamp(8px, 2vw, 28px) solid var(--primary);
  border-radius: 50%;
}

.symbol-circle:first-child {
  top: 0;
  left: 0;
}

.symbol-circle:last-child {
  bottom: 0;
  right: 0;
}

.hero-bottom {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 1rem;
}

.hero-bottom p {
  max-width: 420px;
  font-size: 1.1rem;
  line-height: 1.6;
}

.scroll-button {
  display: grid;
  place-items: center;
  width: 60px;
  height: 60px;
  flex-shrink: 0;
  border-radius: 50%;
  background: var(--primary);
  color: white;
  font-size: 2rem;
  transition: transform 0.3s ease;
}

.scroll-button:hover {
  transform: translateY(5px);
}

/* ===== COLLECTION ===== */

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

/* ===== AUTHORS GRID ===== */

.authors-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(260px, 1fr));
  gap: 2rem;
}

.author-item {
  min-width: 0;
  padding-bottom: 1.5rem;
  border-bottom: 1px solid var(--dark);
  animation: textReveal 0.6s ease both;
}

.author-photo {
  position: relative;
  aspect-ratio: 4 / 5;
  background: #ded7ef;
  overflow: hidden;
}

.author-photo img {
  display: block;
  width: 100%;
  height: 100%;
  object-fit: cover;
  filter: grayscale(100%);
  transition: filter 0.5s ease, transform 0.5s ease;
}

.author-item:hover .author-photo img,
.author-item:focus-within .author-photo img {
  filter: grayscale(0%);
  transform: scale(1.05);
}

.photo-placeholder {
  width: 100%;
  height: 100%;
  display: grid;
  place-items: center;
  background: var(--primary);
  color: white;
}

.photo-placeholder span {
  font-family: 'Space Grotesk', sans-serif;
  font-size: clamp(6rem, 12vw, 10rem);
  font-weight: 700;
}

.author-number {
  position: absolute;
  top: 1rem;
  left: 1rem;
  padding: 0.5rem 0.8rem;
  background: var(--dark);
  color: white;
  font-size: 0.8rem;
  font-weight: 700;
}

.photo-symbol {
  position: absolute;
  right: 1rem;
  bottom: 1rem;
  display: grid;
  place-items: center;
  width: 50px;
  height: 50px;
  border-radius: 50%;
  background: white;
  color: var(--primary);
  font-size: 2rem;
  transition: transform 0.4s ease;
}

.author-item:hover .photo-symbol {
  transform: rotate(90deg);
}

/* ===== AUTHOR INFORMATION ===== */

.author-info {
  padding-top: 1.2rem;
}

.author-nationality {
  color: var(--primary);
  font-size: 0.75rem;
  font-weight: 700;
  text-transform: uppercase;
  letter-spacing: 2px;
}

.author-info h3 {
  font-size: clamp(1.6rem, 3vw, 2.3rem);
  line-height: 1.1;
  margin: 0.6rem 0;
  overflow-wrap: anywhere;
}

.author-biography {
  display: -webkit-box;
  -webkit-line-clamp: 3;
  -webkit-box-orient: vertical;
  overflow: hidden;
  overflow-wrap: anywhere;
  color: var(--muted);
  line-height: 1.6;
  min-height: 4.8em;
  margin: 0.8rem 0;
}

.author-actions {
  display: flex;
  flex-wrap: wrap;
  gap: 0.6rem;
  margin-top: 1.2rem;
}

/* ===== ANIMATIONS ===== */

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

/* ===== RESPONSIVE ===== */

@media (max-width: 768px) {
  .hero-content {
    padding: 2rem 0;
    gap: 1rem;
  }

  .hero-title {
    font-size: clamp(2.5rem, 10vw, 5rem);
  }

  .hero-symbol {
    width: 80px;
  }

  .hero-top {
    font-size: 0.6rem;
    letter-spacing: 1px;
  }

  .collection-head {
    flex-wrap: wrap;
  }

  .authors-grid {
    grid-template-columns: repeat(
      auto-fill,
      minmax(min(220px, 100%), 1fr)
    );
  }
}

@media (prefers-reduced-motion: reduce) {
  .hero-symbol,
  .hero-title span,
  .author-item {
    animation: none;
  }
}

</style>
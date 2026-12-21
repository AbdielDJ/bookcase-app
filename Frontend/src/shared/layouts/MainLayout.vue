<script setup lang="ts">
import { RouterLink, RouterView, useRouter } from 'vue-router'
import { useAuthStore } from '@/modules/auth/stores/auth.store'

const auth = useAuthStore()
const router = useRouter()

async function logout() {
  await auth.logout()
  router.push({ name: 'login' })
}
</script>

<template>
  <header class="navbar">
    <RouterLink to="/books" class="brand">
      <span class="brand-name">Bookcase.</span>
      <span class="brand-subtitle">THE READING CLUB</span>
    </RouterLink>

    <nav class="main-nav">
      <RouterLink to="/books">Biblioteca</RouterLink>
      <RouterLink to="/authors">Autores</RouterLink>
    </nav>

    <div class="user">
      <span class="user-name">{{ auth.user?.name }}</span>
      <button class="btn-outline" @click="logout">
        Cerrar sesión
      </button>
    </div>
  </header>

  <main class="container">
    <RouterView />
  </main>

  <footer class="site-footer">
    <strong>Bookcase.</strong>
    <p>Every book has a story.</p>
    <span>© 2026 Bookcase V2</span>
  </footer>
</template>
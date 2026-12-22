<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { RouterLink, useRoute, useRouter } from 'vue-router'
import { useForm } from 'vee-validate'
import { toTypedSchema } from '@vee-validate/zod'
import BaseField from '@/shared/components/BaseField.vue'
import { getErrorMessage } from '@/core/api/errors'
import { authorSchema } from '../schemas/author.schema'
import { authorsService } from '../services/authors.service'

const route = useRoute()
const router = useRouter()

const id = computed(() =>
  route.params.id ? Number(route.params.id) : null
)

const isEdit = computed(() => id.value !== null)

const loading = ref(false)
const loadFailed = ref(false)
const serverError = ref('')

const {
  handleSubmit,
  errors,
  defineField,
  isSubmitting,
  setValues
} = useForm({
  validationSchema: toTypedSchema(authorSchema),
  initialValues: {
    name: '',
    nationality: '',
    biography: '',
    photoUrl: '',
  },
})

const [name, nameAttrs] = defineField('name')
const [nationality, nationalityAttrs] = defineField('nationality')
const [biography, biographyAttrs] = defineField('biography')
const [photoUrl, photoUrlAttrs] = defineField('photoUrl')

onMounted(async () => {
  if (id.value === null) return

  loading.value = true

  try {
    const author = await authorsService.getById(id.value)

    setValues({
      name: author.name,
      nationality: author.nationality ?? '',
      biography: author.biography ?? '',
      photoUrl: author.photoUrl ?? '',
    })
  } catch (e) {
    loadFailed.value = true
    serverError.value = getErrorMessage(
      e,
      'No se pudo cargar el autor.'
    )
  } finally {
    loading.value = false
  }
})

const onSubmit = handleSubmit(async (values) => {
  if (loadFailed.value) return

  serverError.value = ''

  const payload = {
    name: values.name,
    nationality: values.nationality?.trim() || null,
    biography: values.biography?.trim() || null,
    photoUrl: values.photoUrl?.trim() || null,
  }

  try {
    if (id.value !== null) {
      await authorsService.update(id.value, payload)
    } else {
      await authorsService.create(payload)
    }

    router.push({ name: 'authors' })
  } catch (e) {
    serverError.value = getErrorMessage(
      e,
      'No se pudo guardar el autor.'
    )
  }
})
</script>

<template>
  <section>
    <div class="page-head">
      <h1>{{ isEdit ? 'Editar autor' : 'Nuevo autor' }}</h1>
    </div>

    <p v-if="loading">Cargando...</p>

    <div v-else-if="loadFailed">
      <p class="error">{{ serverError }}</p>
      <RouterLink :to="{ name: 'authors' }" class="btn-outline">
        Volver
      </RouterLink>
    </div>

    <form
      v-else
      class="form-card"
      novalidate
      @submit.prevent="onSubmit"
    >
      <BaseField
        v-model="name"
        v-bind="nameAttrs"
        label="Nombre"
        :error="errors.name"
      />

      <div class="field">
        <label for="nationality">Nacionalidad</label>
        <input
          id="nationality"
          v-model="nationality"
          v-bind="nationalityAttrs"
          type="text"
          maxlength="100"
          placeholder="Ej. Dominicana"
          :class="{ invalid: errors.nationality }"
        />
        <small v-if="errors.nationality" class="error">
          {{ errors.nationality }}
        </small>
      </div>

      <div class="field">
        <label for="biography">Biografía</label>
        <textarea
          id="biography"
          v-model="biography"
          v-bind="biographyAttrs"
          rows="5"
          maxlength="2000"
          placeholder="Escribe una breve biografía del autor..."
          :class="{ invalid: errors.biography }"
        ></textarea>
        <small v-if="errors.biography" class="error">
          {{ errors.biography }}
        </small>
      </div>

      <div class="field">
        <label for="photoUrl">URL de la fotografía</label>
        <input
          id="photoUrl"
          v-model="photoUrl"
          v-bind="photoUrlAttrs"
          type="url"
          maxlength="2048"
          placeholder="https://..."
          :class="{ invalid: errors.photoUrl }"
        />
        <small v-if="errors.photoUrl" class="error">
          {{ errors.photoUrl }}
        </small>
      </div>

      <p v-if="serverError" class="error">
        {{ serverError }}
      </p>

      <div class="form-actions">
        <RouterLink
          :to="{ name: 'authors' }"
          class="btn-outline"
        >
          Cancelar
        </RouterLink>

        <button
          type="submit"
          class="btn"
          :disabled="isSubmitting"
        >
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

textarea:focus {
  outline: none;
  border-color: #6d28d9;
}

textarea.invalid {
  border-color: #dc2626;
}
</style>
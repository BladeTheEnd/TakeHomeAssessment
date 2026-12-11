<script setup>
import { ref } from 'vue';

const props = defineProps({
    loading: {
        type: Boolean,
        default: false
    }
});

const emit = defineEmits(['search']);
const ticker = ref('');
const validationError = ref('');

function submitSearch() {
    if (props.loading) {
        return;
    }

    const symbol = ticker.value.trim();

    if (!symbol) {
        validationError.value = 'Please enter a stock symbol.';
        return;
    }

    validationError.value = '';
    ticker.value = symbol;

    emit('search', symbol);
}
</script>

<template>
    <form class="search-panel" novalidate @submit.prevent="submitSearch">
        <div class="search-row">
            <input
                id="ticker"
                v-model="ticker"
                type="text"
                placeholder="e.g. TSLA"
                maxlength="40"
                autocomplete="off"
                autocapitalize="characters"
                spellcheck="false"
                :disabled="loading"
                :aria-invalid="Boolean(validationError)"
                :aria-describedby="validationError ? 'ticker-help ticker-error' : 'ticker-help'"
                @input="validationError = ''"
            />
            <button type="submit" :disabled="loading">
                {{ loading ? 'Searching…' : 'Search' }}
            </button>
        </div>

        <p v-if="validationError" id="ticker-error" class="field-error" role="alert">{{ validationError }}</p>
    </form>
</template>

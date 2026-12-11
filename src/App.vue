<script setup>
import { ref } from 'vue';
import StockSearch from './components/StockSearch.vue';
import StockChart from './components/StockChart.vue';
import StockTable from './components/StockTable.vue';
import { getDailyStockData } from './services/stockApi.js';

const results = ref([]);
const activeSymbol = ref('');
const loading = ref(false);
const errorMessage = ref('');
const hasSearched = ref(false);

async function searchStock(symbol) {
        if (loading.value) {
            return;
        }

        activeSymbol.value = symbol;
        results.value = [];
        errorMessage.value = '';
        hasSearched.value = true;
        loading.value = true;

        try {
            results.value = await getDailyStockData(symbol);
        } catch (error) {
            errorMessage.value = error.message || 'An unexpected error occurred.';
        } finally {
            loading.value = false;
        }
}
</script>

<template>
    <header class="site-header">
        <div class="header-inner">
            <span class="brand-mark" aria-hidden="true">
                <svg viewBox="0 0 28 28" width="25" height="25" fill="none">
                    <path d="M4 21V7M4 21H24M8 16l5-5 4 3 6-7"
                          stroke="currentColor"
                          stroke-width="2"
                          stroke-linecap="round"
                          stroke-linejoin="round" />
                </svg>
            </span>

            <span class="brand-name">Take Home Assessment 🔥</span>
        </div>
    </header>

    <main class="page">
        <section class="intro" aria-labelledby="page-title">
            <h1 id="page-title">Daily Average Stock Calculator</h1>

            <p class="intro-copy">
                Enter a stock symbol to see its daily high average,
                low average, and daily volume for the past month.
            </p>
        </section>

        <StockSearch :loading="loading" @search="searchStock" />

        <section v-if="hasSearched"
                 class="results"
                 aria-label="Stock search results"
                 :aria-busy="loading">

            <div v-if="loading" class="state-panel" role="status">
                <span class="spinner" aria-hidden="true"></span>
                <h2>Loading {{ activeSymbol }} data</h2>
                <p>Retrieving daily results from the stock API.</p>
            </div>

            <div v-else-if="errorMessage" class="state-panel error-panel" role="alert">
                <h2>Unable to load {{ activeSymbol }}</h2>
                <p>{{ errorMessage }}</p>
            </div>

            <div v-else-if="results.length === 0" class="state-panel" role="status">
                <h2>No data for {{ activeSymbol }}</h2>
                <p>The API did not return any trading days. Try another stock symbol.</p>
            </div>

            <template v-else>
                <div class="results-heading" role="status">
                    <div>
                        <p class="eyebrow">Search results</p>
                        <h2>{{ activeSymbol }}</h2>
                    </div>

                    <p>
                        {{ results.length }} trading
                        {{ results.length === 1 ? 'day' : 'days' }}
                        <br />
                        {{ results[0].day }} to {{ results[results.length - 1].day }}
                    </p>
                </div>

                <StockChart :rows="results" />

                <StockTable :rows="results" />
            </template>

        </section>
    </main>
</template>
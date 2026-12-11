<script setup>
import { formatPrice, formatVolume } from '../utils/stockData.js';

defineProps({
    rows: {
        type: Array,
        required: true
    }
});
</script>

<template>
    <section class="panel table-panel" aria-labelledby="table-title">
        <div class="panel-heading">
            <h3 id="table-title">Daily trading data</h3>
            <p>Price averages are shown to four decimal places.</p>
        </div>

        <div class="table-scroll" tabindex="0" role="region" aria-label="Scrollable daily trading data table">
            <table>
                <caption class="visually-hidden">Daily low averages, high averages and total volume</caption>
                <thead>
                    <tr>
                        <th scope="col">Trading date</th>
                        <th scope="col" class="numeric">Low average</th>
                        <th scope="col" class="numeric">High average</th>
                        <th scope="col" class="numeric">Volume</th>
                    </tr>
                </thead>
                <tbody>
                    <tr v-for="row in rows" :key="row.day">
                        <th scope="row">{{ row.day }}</th>
                        <td class="numeric">{{ formatPrice(row.lowAverage) }}</td>
                        <td class="numeric">{{ formatPrice(row.highAverage) }}</td>
                        <td class="numeric">{{ formatVolume(row.volume) }}</td>
                    </tr>
                </tbody>
            </table>
        </div>
    </section>
</template>

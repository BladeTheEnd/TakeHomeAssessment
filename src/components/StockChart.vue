<script setup>
import { computed } from 'vue';
import { buildChartData } from '../utils/chartData.js';

const props = defineProps({
    rows: {
        type: Array,
        required: true
    }
});

const chart = computed(() => buildChartData(props.rows));

const axisFormatter = new Intl.NumberFormat('en-US', {
    maximumFractionDigits: 4
});
</script>

<template>
    <section class="panel chart-panel" aria-labelledby="chart-title">
        <div class="panel-heading chart-heading">
            <div>
                <h3 id="chart-title">Daily price averages</h3>
                <p>Each point represents one trading day.</p>
            </div>
            <div class="legend" aria-hidden="true">
                <span><i class="legend-high"></i>High average</span>
                <span><i class="legend-low"></i>Low average</span>
            </div>
        </div>

        <div class="chart-scroll">
            <svg
                class="price-chart"
                :viewBox="`0 0 ${chart.width} ${chart.height}`"
                role="img"
                aria-labelledby="svg-title svg-description"
            >
                <title id="svg-title">Daily high and low price averages</title>
                <desc id="svg-description">Solid blue line for high averages and dashed teal line for low averages. Exact values are available in the daily data table below. Trading days are spaced equally.</desc>

                <g v-for="tick in chart.yTicks" :key="tick.y">
                    <line :x1="chart.left" :x2="chart.right" :y1="tick.y" :y2="tick.y" class="grid-line" />
                    <text :x="chart.left - 10" :y="tick.y + 4" text-anchor="end" class="axis-label">{{ axisFormatter.format(tick.value) }}</text>
                </g>

                <line :x1="chart.left" :x2="chart.right" :y1="chart.bottom" :y2="chart.bottom" class="axis-line" />

                <g v-for="tick in chart.xTicks" :key="tick.day">
                    <text :x="tick.x" :y="chart.bottom + 24" :text-anchor="tick.x === chart.right ? 'end' : tick.x === chart.left ? 'start' : 'middle'" class="axis-label">{{ tick.day.slice(5) }}</text>
                </g>

                <polyline :points="chart.highLine" class="series-high" />
                <polyline :points="chart.lowLine" class="series-low" />

                <g v-for="point in chart.points" :key="point.day">
                    <circle :cx="point.x" :cy="point.highY" r="2.8" class="point-high" />
                    <circle :cx="point.x" :cy="point.lowY" r="2.8" class="point-low" />
                </g>
            </svg>
        </div>
        <p class="chart-note">Trading days only; prices are in the instrument's quoted currency, which is not included in the API response.</p>
    </section>
</template>

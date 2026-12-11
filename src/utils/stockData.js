const priceFormatter = new Intl.NumberFormat('en-US', {
    minimumFractionDigits: 4,
    maximumFractionDigits: 4
});

const volumeFormatter = new Intl.NumberFormat('en-US');

export function normalizeDailyData(data) {
    if (!Array.isArray(data)) {
        throw new Error('The stock API did not return the expected array of daily results.');
    }

    for (const row of data) {
        if (!row || !isTradingDate(row.day) ||
            !Number.isFinite(row.lowAverage) || !Number.isFinite(row.highAverage) ||
            !Number.isSafeInteger(row.volume) || row.volume < 0) {
            throw new Error('The stock API returned an invalid daily result.');
        }
    }

    // ISO dates can be sorted lexicographically without timezone conversion.
    return [...data].sort((first, second) => first.day.localeCompare(second.day));
}

function isTradingDate(day) {
    if (typeof day !== 'string' || !/^\d{4}-\d{2}-\d{2}$/.test(day)) {
        return false;
    }

    const date = new Date(`${day}T00:00:00Z`);

    return Number.isFinite(date.getTime()) && date.toISOString().slice(0, 10) === day;
}

export function formatPrice(price) {
    return priceFormatter.format(price);
}

export function formatVolume(volume) {
    return volumeFormatter.format(volume);
}

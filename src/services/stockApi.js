import { normalizeDailyData } from '../utils/stockData.js';

export async function getDailyStockData(symbol, options = {}) {
    const endpoint = options.endpoint ?? '/api/stocks';



    const ticker = symbol.trim().toUpperCase();

    if (!ticker) {
        throw new Error('Enter a stock symbol.');
    }

    const url = `${endpoint.trim().replace(/\/+$/, '')}/${encodeURIComponent(ticker)}`;
    const request = options.request ?? fetch;
    let response;

    try {
        response = await request(url, {
            method: 'GET',
            headers: { Accept: 'application/json' },
            signal: AbortSignal.timeout(20000)
        });
    } catch (error) {
        if (error.name === 'TimeoutError') {
            throw new Error('The request timed out. Please try again.');
        }

        throw new Error('Could not reach the stock API. Check that it is running and try again.');
    }

    if (!response.ok) {
        throw new Error(await getErrorMessage(response));
    }

    let data;

    try {
        data = await response.json();
    } catch (error) {
        if (error.name === 'TimeoutError') {
            throw new Error('The request timed out. Please try again.');
        }

        throw new Error('The stock API returned an unreadable response.');
    }

    return normalizeDailyData(data);
}

async function getErrorMessage(response) {
    try {
        const body = await response.json();

        const message =
            body?.detail ?? body?.message ?? body?.title;

        if (typeof message === 'string' && message.trim()) {
            return message;
        }
    } catch (error) {
        // The server did not return a readable JSON error.
    }

    return `The request failed (HTTP ${response.status}).`;
}

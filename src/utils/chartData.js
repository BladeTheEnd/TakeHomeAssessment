export function buildChartData(rows) {
    const width = 760;
    const height = 280;
    const left = 88;
    const right = 24;
    const top = 20;
    const bottom = 42;
    const plotWidth = width - left - right;
    const plotHeight = height - top - bottom;

    const prices = rows.flatMap(row => [row.lowAverage, row.highAverage]);
    const lowest = Math.min(...prices);
    const highest = Math.max(...prices);
    const span = highest - lowest;
    const padding = span > 0 ? span * 0.1 : Math.max(Math.abs(highest) * 0.01, 0.0001);
    const minimum = lowest - padding;
    const maximum = highest + padding;

    function getX(index) {
        if (rows.length === 1) {
            return left + plotWidth / 2;
        }

        return left + index * plotWidth / (rows.length - 1);
    }

    function getY(price) {
        return top + (maximum - price) * plotHeight / (maximum - minimum);
    }

    const points = rows.map((row, index) => ({
        day: row.day,
        x: getX(index),
        lowY: getY(row.lowAverage),
        highY: getY(row.highAverage)
    }));

    const yTicks = Array.from({ length: 5 }, (_, index) => {
        const value = maximum - index * (maximum - minimum) / 4;

        return { value, y: getY(value) };
    });

    const tickCount = Math.min(5, rows.length);
    const xTicks = Array.from({ length: tickCount }, (_, index) => {
        const pointIndex = tickCount === 1 ? 0 : Math.round(index * (rows.length - 1) / (tickCount - 1));

        return { x: getX(pointIndex), day: rows[pointIndex].day };
    });

    return {
        width,
        height,
        left,
        right: width - right,
        top,
        bottom: height - bottom,
        points,
        yTicks,
        xTicks,
        highLine: points.map(point => `${point.x},${point.highY}`).join(' '),
        lowLine: points.map(point => `${point.x},${point.lowY}`).join(' ')
    };
}

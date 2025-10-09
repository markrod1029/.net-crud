import React from 'react';
import {
    LineChart,
    Line,
    XAxis,
    YAxis,
    CartesianGrid,
    Tooltip,
    ResponsiveContainer,
    Legend,
} from 'recharts';

interface LineChartComponentProps<T> {
    data: T[];
    xKey: keyof T;
    yKey: keyof T;
    title?: string;
    color?: string;
}

const LineChartComponent = <T extends Record<string, unknown>>({
    data,
    xKey,
    yKey,
    color,
}: LineChartComponentProps<T>) => {
    return (
        <ResponsiveContainer width="100%" height={300}>
            <LineChart data={data}>
                <CartesianGrid strokeDasharray="3 3" />
                <XAxis dataKey={xKey as string} />
                <YAxis />
                <Tooltip  />
                <Legend />
                <Line type="monotone" dataKey={yKey as string} stroke={color} strokeWidth={2} />
            </LineChart>
        </ResponsiveContainer>
    );
}
export default LineChartComponent;
import React from "react";
import {
    BarChart,
    Bar,
    XAxis,
    YAxis,
    CartesianGrid,
    Tooltip,
    Legend,
    ResponsiveContainer,
} from "recharts";

interface Product {
    id: number;
    name: string;
    sales: number;
}

interface SalesBarChartProps {
    data: Product[];
}
const BarChartComponent: React.FC<SalesBarChartProps> = ({ data }) => {
    return (
            <ResponsiveContainer width="100%" height={300}>
                <BarChart data={data}>
                    <CartesianGrid strokeDasharray="3 3" />
                    <XAxis dataKey="name" />
                    <YAxis />
                    <Tooltip />
                    <Legend />
                    <Bar dataKey="sales" fill="#3b82f6" radius={[5, 5, 0, 0]} />
                </BarChart>
            </ResponsiveContainer>
    );
}
export default BarChartComponent;

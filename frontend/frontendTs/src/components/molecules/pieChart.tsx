import { PieChart, Pie, Cell, ResponsiveContainer, Tooltip, Legend } from 'recharts';

interface PieChartComponentProps<T> {
    data: T[];
    xKey: keyof T;
    yKey: keyof T;
    title?: string;
    colors?: string[];
}

const PieChartComponent = <T extends Record<string, unknown>>({
    data,
    xKey,
    yKey,
    // color,
    colors = ['#3b82f6', '#10b981', '#f59e0b', '#ef4444', '#8b5cf6'],
}: PieChartComponentProps<T>) => {
    return (
        <ResponsiveContainer width="100%" height={300}>
            <PieChart>
                <Pie
                    data={data}
                    dataKey={yKey as string}
                    nameKey={xKey as string}  
                    cx="50%"
                    cy="50%"
                    outerRadius={100}
                    fill="#8884d8"
                    label={({ name, percent }) =>
                        typeof percent === 'number' ? `${name} ${(percent * 100).toFixed(0)}%` : name
                    }
                    labelLine={true}
                >
                    {data.map((_, index) => (
                        <Cell key={`cell-${index}`} fill={colors[index % colors.length]} />
                    ))}
                </Pie>
                <Tooltip />
                <Legend layout="horizontal" verticalAlign="bottom" align="center" />
            </PieChart>
        </ResponsiveContainer>
    );
}
export default PieChartComponent;
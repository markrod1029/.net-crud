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

interface BarChartComponentProps<T> {
  data: T[];
  xKey: keyof T;
  yKey: keyof T; 
  title?: string;
  color?: string;
}

const BarChartComponent = <T extends Record<string, unknown>>({
  data,
  xKey,
  yKey,
  color,
}: BarChartComponentProps<T>) => {
  return (
      <ResponsiveContainer width="100%" height={300}>
        <BarChart data={data}>
          <CartesianGrid strokeDasharray="3 3" />
          <XAxis dataKey={xKey as string} />
          <YAxis />
          <Tooltip />
          <Legend />
          <Bar dataKey={yKey as string} fill={color} radius={[5, 5, 0, 0]} />
        </BarChart>
      </ResponsiveContainer>
  );
};

export default BarChartComponent;

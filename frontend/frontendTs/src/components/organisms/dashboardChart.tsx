import React from 'react';
import BarChartComponent from "../molecules/barChart";
import LineChartComponent from "../molecules/lineChart";
import PieChartComponent from "../molecules/pieChart";


interface Product {
  id: number;
  name: string;
  category: string;
  price: number;
  sales: number;
  stock: number;
  [key: string]: string | number;
}

interface DashboardChartsProps {
  products: Product[];
}


const DashboardCharts: React.FC<DashboardChartsProps> = ({ products }) => {
  // Group sales by category for the pie chart
  const categoryData = products.reduce<{ name: string; value: number }[]>((acc, p) => {
    const existing = acc.find((c) => c.name === p.category);
    if (existing) {
      existing.value += p.sales;
    } else {
      acc.push({ name: p.category, value: p.sales });
    }
    return acc;
  }, []);

  return (
    <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
      {/* Sales by Product */}
      <div className="bg-white p-6 rounded-lg shadow-sm border border-gray-200">
        <h3 className="text-lg font-semibold mb-4">Sales by Product</h3>
        <BarChartComponent
          data={products}
          xKey="name"
          yKey="sales"
          title="Sales by Product"
          color="#3b82f6"
        />
      </div>

      {/* Price by Product */}
      <div className="bg-white p-6 rounded-lg shadow-sm border border-gray-200">
        <h3 className="text-lg font-semibold mb-4">Price by Product</h3>
           <LineChartComponent
          data={products}
          xKey="name"
          yKey="price"
          title="Price by Product"
          color="#10b981"
        />
      </div>

      {/* Stock Levels */}
      <div className="bg-white p-6 rounded-lg shadow-sm border border-gray-200">
        <h3 className="text-lg font-semibold mb-4">Stock Levels</h3>
        <BarChartComponent
          data={products}
          xKey="name"
          yKey="stock"
          title="Stock Levels"
          color="#f59e0b"
        />
      </div>

      {/* Sales by Category (Pie) */}
      <div className="bg-white p-6 rounded-lg shadow-sm border border-gray-200">
        <h3 className="text-lg font-semibold mb-4">Sales by Category</h3>
        
          <PieChartComponent
          data={categoryData}
          xKey="name"
          yKey="value"
          title="Sales by Category"
        />
      </div>
    </div>
  );
};

export default DashboardCharts;

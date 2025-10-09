import React from 'react';
import { useProducts } from '../hooks/useProducts';
import { DollarSign, Package, TrendingUp, Users } from 'lucide-react';
import { StatCard } from '../Components/dashboard/StatCard';
import DashboardCharts from '../Components/dashboard/DashboardCharts';

export default function DashboardPage() {
  const { products, loading, error } = useProducts();

  if (loading) return <div className="text-xl text-gray-600">Loading...</div>;
  if (error) return <div className="mb-4 p-4 bg-red-50 border border-red-200 rounded-lg text-red-700">{error}</div>;

  const totalRevenue = products.reduce((sum, p) => sum + (p.price * p.sales), 0);
  const totalStock = products.reduce((sum, p) => sum + p.stock, 0);
  const totalSales = products.reduce((sum, p) => sum + p.sales, 0);

  return (
    <>
      <div className="grid grid-cols-1 md:grid-cols-4 gap-6 mb-8">
        <StatCard title="Total Revenue" value={`₱${totalRevenue.toLocaleString()}`} icon={<DollarSign className="text-blue-600" size={24} />} color="blue" />
        <StatCard title="Total Products" value={products.length} icon={<Package className="text-green-600" size={24} />} color="green" />
        <StatCard title="Total Stock" value={totalStock} icon={<TrendingUp className="text-purple-600" size={24} />} color="purple" />
        <StatCard title="Total Sales" value={totalSales} icon={<Users className="text-orange-600" size={24} />} color="orange" />
      </div>
      <DashboardCharts products={products} />
    </>
  );
}
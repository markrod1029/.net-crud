import React from 'react';
import { useProducts } from '../hooks/useProducts';
import ProductTable from '../components/products/ProductTable';

export default function ProductsPage() {
  const { products, addProduct, updateProduct, deleteProduct, loading, error } = useProducts();

  if (loading) return <div className="text-xl text-gray-600">Loading...</div>;
  if (error) return <div className="mb-4 p-4 bg-red-50 border border-red-200 rounded-lg text-red-700">{error}</div>;

  return (
    <ProductTable
      products={products}
      onAdd={addProduct}
      onUpdate={updateProduct}
      onDelete={deleteProduct}
    />
  );
}
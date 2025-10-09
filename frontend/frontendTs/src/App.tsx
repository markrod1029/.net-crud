import { useState } from 'react'
import MainLayout from './layouts/mainLayout';
import DashboardPage from './pages/DashboardPage';
// import ProductsPage from './pages/ProductsPage';
import './App.css'

function App() {
  const [activeTab, setActiveTab] = useState('dashboard');

  return (
    <MainLayout activeTab={activeTab} setActiveTab={setActiveTab}>
      {activeTab === 'dashboard' ? <DashboardPage /> : <DashboardPage />}

      {/* {activeTab === 'dashboard' ? <DashboardPage /> : <ProductsPage />} */}
    </MainLayout>
  );
}

export default App

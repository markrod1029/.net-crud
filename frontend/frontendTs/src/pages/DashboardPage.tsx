
import DashboardCharts from '../components/organisms/dashboardChart';
import { dummyProducts } from '../data/dummyProducts';

const DashboardPage = () => {
  return (
    <div className="p-6">
      <h1 className="text-2xl font-bold mb-6">Dashboard</h1>
      <DashboardCharts products={dummyProducts} />
    </div>
  );
};

export default DashboardPage;

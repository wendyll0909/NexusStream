import React, { useState, useEffect } from 'react';
import { Package, Truck, DollarSign } from 'lucide-react';
import { Chart as ChartJS, ArcElement, Tooltip, Legend, CategoryScale, LinearScale, BarElement } from 'chart.js';
import { Doughnut } from 'react-chartjs-2';
import api from '../services/api';
import toast from 'react-hot-toast';

ChartJS.register(ArcElement, Tooltip, Legend, CategoryScale, LinearScale, BarElement);

const Dashboard = () => {
  const [data, setData] = useState(null);
  const [loading, setLoading] = useState(true);
  const [alerts, setAlerts] = useState([]);

  useEffect(() => {
    loadDashboard();
  }, []);

  const loadDashboard = async () => {
    try {
      const [summaryRes, alertsRes] = await Promise.all([
        api.get('/dashboard/summary'),
        api.get('/dashboard/alerts')
      ]);
      
      if (summaryRes.success) setData(summaryRes.data);
      if (alertsRes.success) setAlerts(alertsRes.data);
    } catch (error) {
      toast.error('Failed to load dashboard data');
    } finally {
      setLoading(false);
    }
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-purple-600"></div>
      </div>
    );
  }

  const chartData = data?.categoryDistribution ? {
    labels: Object.keys(data.categoryDistribution),
    datasets: [{
      data: Object.values(data.categoryDistribution),
      backgroundColor: ['#8b5cf6', '#3b82f6', '#10b981', '#f59e0b', '#ef4444', '#06b6d4', '#ec4899'],
      borderWidth: 0
    }]
  } : null;

  return (
    <div className="p-8">
      <div className="grid grid-cols-1 md:grid-cols-3 gap-6 mb-8">
        <div className="bg-white p-6 rounded-xl shadow-md border-l-4 border-purple-600">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-sm text-gray-500 font-medium uppercase">Total Inventory</p>
              <h3 className="text-2xl font-bold text-gray-800">{data?.totalInventoryItems || 0}</h3>
            </div>
            <div className="bg-purple-100 p-3 rounded-lg">
              <Package className="text-purple-600" size={24} />
            </div>
          </div>
        </div>
        
        <div className="bg-white p-6 rounded-xl shadow-md border-l-4 border-blue-600">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-sm text-gray-500 font-medium uppercase">Active Suppliers</p>
              <h3 className="text-2xl font-bold text-gray-800">{data?.totalSuppliers || 0}</h3>
            </div>
            <div className="bg-blue-100 p-3 rounded-lg">
              <Truck className="text-blue-600" size={24} />
            </div>
          </div>
        </div>
        
        <div className="bg-white p-6 rounded-xl shadow-md border-l-4 border-green-600">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-sm text-gray-500 font-medium uppercase">Stock Value</p>
              <h3 className="text-2xl font-bold text-gray-800">
                ₱{(data?.totalInventoryValue || 0).toLocaleString()}
              </h3>
            </div>
            <div className="bg-green-100 p-3 rounded-lg">
              <DollarSign className="text-green-600" size={24} />
            </div>
          </div>
        </div>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-8">
        <div className="bg-white p-6 rounded-xl shadow-md">
          <h3 className="text-gray-700 font-bold mb-4">Stock Distribution by Category</h3>
          <div className="h-64">
            {chartData ? <Doughnut data={chartData} options={{ maintainAspectRatio: false }} /> : <p className="text-center text-gray-500">No data</p>}
          </div>
        </div>
        
        <div className="bg-white p-6 rounded-xl shadow-md">
          <h3 className="text-gray-700 font-bold mb-4">Low Stock Alerts</h3>
          <div className="space-y-3 max-h-64 overflow-y-auto">
            {alerts.length > 0 ? alerts.map((alert, idx) => (
              <div key={idx} className="bg-red-50 border-l-4 border-red-500 p-3 rounded">
                <p className="font-semibold text-red-700 text-sm">{alert.type}</p>
                <p className="text-red-600 text-xs">{alert.message}</p>
              </div>
            )) : (
              <div className="text-gray-500 text-center py-4">No low stock alerts</div>
            )}
          </div>
        </div>
      </div>
    </div>
  );
};

export default Dashboard;
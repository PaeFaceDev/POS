'use client';

import { useEffect, useState } from 'react';
import { 
  BarChart3, 
  TrendingUp, 
  DollarSign, 
  ShoppingCart, 
  Users, 
  Calendar,
  Download,
  RefreshCw
} from 'lucide-react';

interface SalesData {
  date: string;
  sales: number;
  orders: number;
}

export default function ReportsPage() {
  const [salesData, setSalesData] = useState<SalesData[]>([]);
  const [loading, setLoading] = useState(true);
  const [dateRange, setDateRange] = useState<'today' | 'week' | 'month' | 'year'>('week');

  useEffect(() => {
    loadSalesData();
  }, [dateRange]);

  const loadSalesData = async () => {
    try {
      // TODO: Replace with actual API call when reports API is ready
      // const data = await reportsApi.getSalesData(dateRange);
      // setSalesData(data);
      
      // Mock data for now
      const mockData: SalesData[] = [];
      const now = new Date();
      for (let i = 6; i >= 0; i--) {
        const date = new Date(now);
        date.setDate(date.getDate() - i);
        mockData.push({
          date: date.toLocaleDateString(),
          sales: Math.floor(Math.random() * 10000) + 5000,
          orders: Math.floor(Math.random() * 50) + 10,
        });
      }
      setSalesData(mockData);
    } catch (error) {
      console.error('Failed to load sales data:', error);
    } finally {
      setLoading(false);
    }
  };

  const totalSales = salesData.reduce((sum, d) => sum + d.sales, 0);
  const totalOrders = salesData.reduce((sum, d) => sum + d.orders, 0);
  const avgOrderValue = totalOrders > 0 ? totalSales / totalOrders : 0;
  const maxSales = Math.max(...salesData.map(d => d.sales), 0);

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-bold text-gray-800 dark:text-white">Sales Reports</h1>
          <p className="text-gray-600 dark:text-gray-400 mt-1">Analytics and insights</p>
        </div>
        <div className="flex gap-2">
          <select
            value={dateRange}
            onChange={(e) => setDateRange(e.target.value as any)}
            className="px-4 py-2 border border-gray-300 dark:border-gray-600 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500 dark:bg-gray-800 dark:text-white"
          >
            <option value="today">Today</option>
            <option value="week">This Week</option>
            <option value="month">This Month</option>
            <option value="year">This Year</option>
          </select>
          <button
            onClick={loadSalesData}
            className="p-2 bg-gray-200 dark:bg-gray-700 hover:bg-gray-300 dark:hover:bg-gray-600 rounded-lg transition-colors"
          >
            <RefreshCw className="w-5 h-5 text-gray-600 dark:text-gray-300" />
          </button>
          <button className="flex items-center gap-2 px-4 py-2 bg-blue-500 hover:bg-blue-600 text-white rounded-lg transition-colors">
            <Download className="w-5 h-5" />
            Export
          </button>
        </div>
      </div>

      {/* Stats Cards */}
      <div className="grid grid-cols-1 md:grid-cols-4 gap-6">
        <div className="bg-white dark:bg-gray-800 rounded-lg shadow-md p-6">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-sm text-gray-600 dark:text-gray-400">Total Sales</p>
              <p className="text-2xl font-bold text-gray-800 dark:text-white mt-1">
                ฿{totalSales.toLocaleString()}
              </p>
              <p className="text-xs text-green-500 mt-1">+12.5% from last period</p>
            </div>
            <div className="p-3 bg-green-100 dark:bg-green-900/30 rounded-lg">
              <DollarSign className="w-6 h-6 text-green-600 dark:text-green-400" />
            </div>
          </div>
        </div>
        <div className="bg-white dark:bg-gray-800 rounded-lg shadow-md p-6">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-sm text-gray-600 dark:text-gray-400">Total Orders</p>
              <p className="text-2xl font-bold text-gray-800 dark:text-white mt-1">
                {totalOrders}
              </p>
              <p className="text-xs text-green-500 mt-1">+8.2% from last period</p>
            </div>
            <div className="p-3 bg-blue-100 dark:bg-blue-900/30 rounded-lg">
              <ShoppingCart className="w-6 h-6 text-blue-600 dark:text-blue-400" />
            </div>
          </div>
        </div>
        <div className="bg-white dark:bg-gray-800 rounded-lg shadow-md p-6">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-sm text-gray-600 dark:text-gray-400">Avg Order Value</p>
              <p className="text-2xl font-bold text-gray-800 dark:text-white mt-1">
                ฿{avgOrderValue.toFixed(2)}
              </p>
              <p className="text-xs text-red-500 mt-1">-2.1% from last period</p>
            </div>
            <div className="p-3 bg-purple-100 dark:bg-purple-900/30 rounded-lg">
              <TrendingUp className="w-6 h-6 text-purple-600 dark:text-purple-400" />
            </div>
          </div>
        </div>
        <div className="bg-white dark:bg-gray-800 rounded-lg shadow-md p-6">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-sm text-gray-600 dark:text-gray-400">Customers</p>
              <p className="text-2xl font-bold text-gray-800 dark:text-white mt-1">
                {Math.floor(totalOrders * 0.8)}
              </p>
              <p className="text-xs text-green-500 mt-1">+5.3% from last period</p>
            </div>
            <div className="p-3 bg-orange-100 dark:bg-orange-900/30 rounded-lg">
              <Users className="w-6 h-6 text-orange-600 dark:text-orange-400" />
            </div>
          </div>
        </div>
      </div>

      {/* Sales Chart */}
      <div className="bg-white dark:bg-gray-800 rounded-lg shadow-md p-6">
        <h2 className="text-xl font-bold mb-4 text-gray-800 dark:text-white flex items-center gap-2">
          <BarChart3 className="w-5 h-5" />
          Sales Trend
        </h2>
        {loading ? (
          <div className="flex items-center justify-center h-64">Loading chart...</div>
        ) : (
          <div className="h-64 flex items-end gap-4">
            {salesData.map((data, index) => {
              const height = (data.sales / maxSales) * 100;
              return (
                <div key={index} className="flex-1 flex flex-col items-center">
                  <div
                    className="w-full bg-blue-500 hover:bg-blue-600 transition-colors rounded-t"
                    style={{ height: `${height}%` }}
                    title={`฿${data.sales.toLocaleString()}`}
                  />
                  <div className="mt-2 text-xs text-gray-600 dark:text-gray-400 text-center">
                    <div>{data.date}</div>
                    <div className="font-medium">฿{data.sales.toLocaleString()}</div>
                  </div>
                </div>
              );
            })}
          </div>
        )}
      </div>

      {/* Top Products */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        <div className="bg-white dark:bg-gray-800 rounded-lg shadow-md p-6">
          <h2 className="text-xl font-bold mb-4 text-gray-800 dark:text-white">Top Selling Products.</h2>
          <div className="space-y-3">
            {[
              { name: 'Beverages', sales: 45000, percentage: 35 },
              { name: 'Snacks', sales: 32000, percentage: 25 },
              { name: 'Dairy', sales: 25000, percentage: 20 },
              { name: 'Bakery', sales: 18000, percentage: 14 },
              { name: 'Others', sales: 8000, percentage: 6 },
            ].map((item, index) => (
              <div key={index} className="space-y-1">
                <div className="flex justify-between text-sm">
                  <span className="text-gray-800 dark:text-white">{item.name}</span>
                  <span className="text-gray-600 dark:text-gray-400">฿{item.sales.toLocaleString()}</span>
                </div>
                <div className="w-full bg-gray-200 dark:bg-gray-700 rounded-full h-2">
                  <div
                    className="bg-blue-500 h-2 rounded-full"
                    style={{ width: `${item.percentage}%` }}
                  />
                </div>
              </div>
            ))}
          </div>
        </div>

        <div className="bg-white dark:bg-gray-800 rounded-lg shadow-md p-6">
          <h2 className="text-xl font-bold mb-4 text-gray-800 dark:text-white flex items-center gap-2">
            <Calendar className="w-5 h-5" />
            Peak Hours
          </h2>
          <div className="space-y-3">
            {[
              { hour: '12:00 - 14:00', orders: 45, percentage: 30 },
              { hour: '18:00 - 20:00', orders: 38, percentage: 25 },
              { hour: '08:00 - 10:00', orders: 32, percentage: 21 },
              { hour: '14:00 - 16:00', orders: 22, percentage: 15 },
              { hour: 'Other', orders: 13, percentage: 9 },
            ].map((item, index) => (
              <div key={index} className="space-y-1">
                <div className="flex justify-between text-sm">
                  <span className="text-gray-800 dark:text-white">{item.hour}</span>
                  <span className="text-gray-600 dark:text-gray-400">{item.orders} orders</span>
                </div>
                <div className="w-full bg-gray-200 dark:bg-gray-700 rounded-full h-2">
                  <div
                    className="bg-green-500 h-2 rounded-full"
                    style={{ width: `${item.percentage}%` }}
                  />
                </div>
              </div>
            ))}
          </div>
        </div>
      </div>
    </div>
  );
}

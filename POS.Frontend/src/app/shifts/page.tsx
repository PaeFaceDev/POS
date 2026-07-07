'use client';

import { useEffect, useState } from 'react';
import { Play, Square, RefreshCw, Clock, DollarSign, User } from 'lucide-react';

interface Shift {
  id: string;
  employeeId: string;
  employeeName: string;
  openTime: string;
  closeTime?: string;
  openingCash: number;
  closingCash?: number;
  notes?: string;
  status: 'Open' | 'Closed';
}

export default function ShiftsPage() {
  const [shifts, setShifts] = useState<Shift[]>([]);
  const [loading, setLoading] = useState(true);
  const [hasOpenShift, setHasOpenShift] = useState(false);

  useEffect(() => {
    loadShifts();
  }, []);

  const loadShifts = async () => {
    try {
      // TODO: Replace with actual API call when shift API is ready
      // const data = await shiftApi.getAll(1, 50);
      // setShifts(data.data);
      
      // Mock data for now
      setShifts([
        {
          id: '1',
          employeeId: '1',
          employeeName: 'Admin User',
          openTime: new Date().toISOString(),
          openingCash: 1000,
          status: 'Open',
        },
      ]);
      setHasOpenShift(true);
    } catch (error) {
      console.error('Failed to load shifts:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleOpenShift = async () => {
    try {
      // TODO: Replace with actual API call
      // await shiftApi.open({ openingCash: 1000 });
      loadShifts();
      alert('Shift opened successfully!');
    } catch (error) {
      console.error('Failed to open shift:', error);
      alert('Failed to open shift');
    }
  };

  const handleCloseShift = async () => {
    if (!confirm('Are you sure you want to close this shift?')) return;
    
    try {
      // TODO: Replace with actual API call
      // await shiftApi.close(shiftId, { closingCash: 1500, notes: 'Normal shift' });
      loadShifts();
      alert('Shift closed successfully!');
    } catch (error) {
      console.error('Failed to close shift:', error);
      alert('Failed to close shift');
    }
  };

  const openShift = shifts.find(s => s.status === 'Open');

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-3xl font-bold text-gray-800 dark:text-white">Shift Management</h1>
        <p className="text-gray-600 dark:text-gray-400 mt-1">Manage cashier shifts</p>
      </div>

      {/* Current Shift Status */}
      {openShift ? (
        <div className="bg-gradient-to-r from-green-500 to-green-600 rounded-lg shadow-md p-6 text-white">
          <div className="flex items-center justify-between">
            <div>
              <div className="flex items-center gap-2 mb-2">
                <Play className="w-5 h-5" />
                <h2 className="text-xl font-bold">Shift Open</h2>
              </div>
              <div className="space-y-1">
                <p className="flex items-center gap-2">
                  <User className="w-4 h-4" />
                  <span>Cashier: {openShift.employeeName}</span>
                </p>
                <p className="flex items-center gap-2">
                  <Clock className="w-4 h-4" />
                  <span>Opened: {new Date(openShift.openTime).toLocaleString()}</span>
                </p>
                <p className="flex items-center gap-2">
                  <DollarSign className="w-4 h-4" />
                  <span>Opening Cash: ฿{openShift.openingCash.toLocaleString()}</span>
                </p>
              </div>
            </div>
            <button
              onClick={handleCloseShift}
              className="flex items-center gap-2 px-6 py-3 bg-white text-green-600 rounded-lg hover:bg-gray-100 transition-colors font-medium"
            >
              <Square className="w-5 h-5" />
              Close Shift
            </button>
          </div>
        </div>
      ) : (
        <div className="bg-gradient-to-r from-gray-500 to-gray-600 rounded-lg shadow-md p-6 text-white">
          <div className="flex items-center justify-between">
            <div>
              <div className="flex items-center gap-2 mb-2">
                <Square className="w-5 h-5" />
                <h2 className="text-xl font-bold">No Open Shift</h2>
              </div>
              <p className="text-gray-200">Open a shift to start processing transactions</p>
            </div>
            <button
              onClick={handleOpenShift}
              className="flex items-center gap-2 px-6 py-3 bg-white text-gray-600 rounded-lg hover:bg-gray-100 transition-colors font-medium"
            >
              <Play className="w-5 h-5" />
              Open Shift
            </button>
          </div>
        </div>
      )}

      {/* Shifts History */}
      <div className="bg-white dark:bg-gray-800 rounded-lg shadow-md overflow-hidden">
        <div className="flex items-center justify-between p-6 border-b border-gray-200 dark:border-gray-700">
          <h2 className="text-xl font-bold text-gray-800 dark:text-white">Shift History</h2>
          <button
            onClick={loadShifts}
            className="p-2 bg-gray-200 dark:bg-gray-700 hover:bg-gray-300 dark:hover:bg-gray-600 rounded-lg transition-colors"
          >
            <RefreshCw className="w-5 h-5 text-gray-600 dark:text-gray-300" />
          </button>
        </div>
        
        {loading ? (
          <div className="flex items-center justify-center h-64">Loading shifts...</div>
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full">
              <thead className="bg-gray-50 dark:bg-gray-700">
                <tr>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">
                    Employee
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">
                    Open Time
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">
                    Close Time
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">
                    Opening Cash
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">
                    Closing Cash
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">
                    Status
                  </th>
                </tr>
              </thead>
              <tbody className="bg-white dark:bg-gray-800 divide-y divide-gray-200 dark:divide-gray-700">
                {shifts.map((shift) => (
                  <tr key={shift.id} className="hover:bg-gray-50 dark:hover:bg-gray-700">
                    <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-900 dark:text-white">
                      {shift.employeeName}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-900 dark:text-white">
                      {new Date(shift.openTime).toLocaleString()}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-900 dark:text-white">
                      {shift.closeTime ? new Date(shift.closeTime).toLocaleString() : '-'}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-900 dark:text-white">
                      ฿{shift.openingCash.toLocaleString()}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-900 dark:text-white">
                      {shift.closingCash ? `฿${shift.closingCash.toLocaleString()}` : '-'}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap">
                      <span
                        className={`px-2 py-1 text-xs rounded-full ${
                          shift.status === 'Open'
                            ? 'bg-green-100 text-green-800'
                            : 'bg-gray-100 text-gray-800'
                        }`}
                      >
                        {shift.status}
                      </span>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </div>
  );
}

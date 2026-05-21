import React, { useState, useEffect } from 'react';
import { RefreshCw } from 'lucide-react';
import api from '../services/api';
import toast from 'react-hot-toast';

const Audit = () => {
  const [logs, setLogs] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadLogs();
  }, []);

  const loadLogs = async () => {
    try {
      const response = await api.get('/audit');
      if (response.success) {
        setLogs(response.data);
      }
    } catch (error) {
      toast.error('Failed to load audit logs');
    } finally {
      setLoading(false);
    }
  };

  const getActionClass = (action) => {
    if (!action) return 'bg-gray-100 text-gray-700';
    const upper = action.toUpperCase();
    if (upper.includes('DELETE') || upper.includes('REJECTED') || upper.includes('FAILED'))
      return 'bg-red-100 text-red-700';
    if (upper.includes('CREATE') || upper.includes('ADDED') || upper.includes('SUCCESS'))
      return 'bg-green-100 text-green-700';
    if (upper.includes('UPDATE') || upper.includes('EDIT'))
      return 'bg-blue-100 text-blue-700';
    if (upper.includes('LOGIN'))
      return 'bg-purple-100 text-purple-700';
    return 'bg-gray-100 text-gray-700';
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-purple-600"></div>
      </div>
    );
  }

  return (
    <div className="p-8">
      <div className="bg-white shadow-sm px-6 py-4 rounded-lg mb-6 flex justify-between items-center">
        <div>
          <h2 className="text-2xl font-bold text-gray-800">System Audit Logs</h2>
          <p className="text-gray-500">Security trail and activity history</p>
        </div>
        <button
          onClick={loadLogs}
          className="bg-gray-100 hover:bg-gray-200 p-2 rounded-lg transition"
        >
          <RefreshCw size={20} />
        </button>
      </div>

      <div className="bg-white rounded-xl shadow-md overflow-hidden">
        <div className="overflow-x-auto">
          <table className="w-full">
            <thead className="bg-gray-50">
              <tr>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Timestamp</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Action</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Entity</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Details</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">IP Address</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-200">
              {logs.map((log, index) => (
                <tr key={index} className="hover:bg-gray-50">
                  <td className="px-6 py-4 text-xs text-gray-500 whitespace-nowrap">
                    {new Date(log.timestamp || log.createdAt).toLocaleString()}
                  </td>
                  <td className="px-6 py-4">
                    <span className={`px-2 py-1 rounded-md text-xs font-bold ${getActionClass(log.action)}`}>
                      {log.action}
                    </span>
                  </td>
                  <td className="px-6 py-4 text-sm font-medium text-gray-700">
                    {log.entity} <span className="text-gray-400 text-xs">#{log.entityId || 'N/A'}</span>
                  </td>
                  <td className="px-6 py-4 text-sm text-gray-600 italic">"{log.details}"</td>
                  <td className="px-6 py-4 text-xs font-mono text-gray-400">{log.ipAddress || '-'}</td>
                </tr>
              ))}
              {logs.length === 0 && (
                <tr>
                  <td colSpan="5" className="px-6 py-4 text-center text-gray-500">No audit logs found</td>
                </tr>
              )}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
};

export default Audit;
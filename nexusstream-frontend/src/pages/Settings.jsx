import React, { useState, useEffect } from 'react';
import { Save, RefreshCw, Globe, Shield, Package as PackageIcon, Bell } from 'lucide-react';
import api from '../services/api';
import toast from 'react-hot-toast';

const Settings = () => {
  const [loading, setLoading] = useState(false);
  const [settings, setSettings] = useState({
    systemName: 'NexusStream',
    sessionTimeout: 120,
    defaultLanguage: 'en',
    timeZone: 'Asia/Manila',
    dateFormat: 'MM/DD/YYYY',
    mfaRequired: 'all',
    passwordExpiry: 90,
    maxLoginAttempts: 5,
    lockoutDuration: 15,
    auditEnabled: true,
    lowStockThreshold: 10,
    autoReorder: false,
    defaultWarehouse: 'Manila',
    valuationMethod: 'fifo',
    lowStockAlerts: true,
    dailySummary: false
  });

  useEffect(() => {
    loadSettings();
  }, []);

  const loadSettings = async () => {
    try {
      const response = await api.get('/settings');
      if (response.success) {
        setSettings(response.data);
      }
    } catch (error) {
      console.error('Failed to load settings', error);
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.put('/settings', settings);
      toast.success('Settings saved successfully');
    } catch (error) {
      toast.error('Failed to save settings');
    } finally {
      setLoading(false);
    }
  };

  const resetSettings = () => {
    setSettings({
      systemName: 'NexusStream',
      sessionTimeout: 120,
      defaultLanguage: 'en',
      timeZone: 'Asia/Manila',
      dateFormat: 'MM/DD/YYYY',
      mfaRequired: 'all',
      passwordExpiry: 90,
      maxLoginAttempts: 5,
      lockoutDuration: 15,
      auditEnabled: true,
      lowStockThreshold: 10,
      autoReorder: false,
      defaultWarehouse: 'Manila',
      valuationMethod: 'fifo',
      lowStockAlerts: true,
      dailySummary: false
    });
    toast.success('Settings reset to defaults');
  };

  return (
    <div className="p-8">
      <div className="bg-white shadow-sm px-6 py-4 rounded-lg mb-6">
        <h2 className="text-2xl font-bold text-gray-800">System Settings</h2>
        <p className="text-gray-500">Configure global system preferences and security policies</p>
      </div>

      <form onSubmit={handleSubmit} className="space-y-6">
        {/* General Settings */}
        <div className="bg-white rounded-xl shadow-md p-6">
          <h3 className="text-lg font-bold text-gray-800 mb-4 border-b pb-2 flex items-center gap-2">
            <Globe size={20} className="text-purple-600" /> General Settings
          </h3>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div>
              <label className="block text-sm font-medium text-gray-700">System Name</label>
              <input
                type="text"
                value={settings.systemName}
                onChange={(e) => setSettings({ ...settings, systemName: e.target.value })}
                className="mt-1 block w-full px-3 py-2 border rounded-lg"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700">Session Timeout (minutes)</label>
              <input
                type="number"
                min="5"
                max="480"
                value={settings.sessionTimeout}
                onChange={(e) => setSettings({ ...settings, sessionTimeout: parseInt(e.target.value) })}
                className="mt-1 block w-full px-3 py-2 border rounded-lg"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700">Default Language</label>
              <select
                value={settings.defaultLanguage}
                onChange={(e) => setSettings({ ...settings, defaultLanguage: e.target.value })}
                className="mt-1 block w-full px-3 py-2 border rounded-lg"
              >
                <option value="en">English</option>
                <option value="tl">Filipino (Tagalog)</option>
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700">Time Zone</label>
              <select
                value={settings.timeZone}
                onChange={(e) => setSettings({ ...settings, timeZone: e.target.value })}
                className="mt-1 block w-full px-3 py-2 border rounded-lg"
              >
                <option value="Asia/Manila">Asia/Manila (GMT+8)</option>
                <option value="Asia/Singapore">Asia/Singapore (GMT+8)</option>
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700">Date Format</label>
              <select
                value={settings.dateFormat}
                onChange={(e) => setSettings({ ...settings, dateFormat: e.target.value })}
                className="mt-1 block w-full px-3 py-2 border rounded-lg"
              >
                <option value="MM/DD/YYYY">MM/DD/YYYY</option>
                <option value="DD/MM/YYYY">DD/MM/YYYY</option>
                <option value="YYYY-MM-DD">YYYY-MM-DD</option>
              </select>
            </div>
          </div>
        </div>

        {/* Security Settings */}
        <div className="bg-white rounded-xl shadow-md p-6">
          <h3 className="text-lg font-bold text-gray-800 mb-4 border-b pb-2 flex items-center gap-2">
            <Shield size={20} className="text-purple-600" /> Security Settings
          </h3>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div>
              <label className="block text-sm font-medium text-gray-700">MFA Required for</label>
              <select
                value={settings.mfaRequired}
                onChange={(e) => setSettings({ ...settings, mfaRequired: e.target.value })}
                className="mt-1 block w-full px-3 py-2 border rounded-lg"
              >
                <option value="all">All Users</option>
                <option value="admin">Admin Only</option>
                <option value="none">None</option>
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700">Password Expiry (days)</label>
              <input
                type="number"
                min="30"
                max="365"
                value={settings.passwordExpiry}
                onChange={(e) => setSettings({ ...settings, passwordExpiry: parseInt(e.target.value) })}
                className="mt-1 block w-full px-3 py-2 border rounded-lg"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700">Max Login Attempts</label>
              <input
                type="number"
                min="3"
                max="10"
                value={settings.maxLoginAttempts}
                onChange={(e) => setSettings({ ...settings, maxLoginAttempts: parseInt(e.target.value) })}
                className="mt-1 block w-full px-3 py-2 border rounded-lg"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700">Lockout Duration (minutes)</label>
              <input
                type="number"
                min="5"
                max="60"
                value={settings.lockoutDuration}
                onChange={(e) => setSettings({ ...settings, lockoutDuration: parseInt(e.target.value) })}
                className="mt-1 block w-full px-3 py-2 border rounded-lg"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700">Enable Audit Logging</label>
              <select
                value={settings.auditEnabled ? 'true' : 'false'}
                onChange={(e) => setSettings({ ...settings, auditEnabled: e.target.value === 'true' })}
                className="mt-1 block w-full px-3 py-2 border rounded-lg"
              >
                <option value="true">Enabled</option>
                <option value="false">Disabled</option>
              </select>
            </div>
          </div>
        </div>

        {/* Inventory Settings */}
        <div className="bg-white rounded-xl shadow-md p-6">
          <h3 className="text-lg font-bold text-gray-800 mb-4 border-b pb-2 flex items-center gap-2">
            <PackageIcon size={20} className="text-purple-600" /> Inventory Settings
          </h3>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div>
              <label className="block text-sm font-medium text-gray-700">Low Stock Alert Threshold (units)</label>
              <input
                type="number"
                min="1"
                max="100"
                value={settings.lowStockThreshold}
                onChange={(e) => setSettings({ ...settings, lowStockThreshold: parseInt(e.target.value) })}
                className="mt-1 block w-full px-3 py-2 border rounded-lg"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700">Auto-Reorder Enabled</label>
              <select
                value={settings.autoReorder ? 'true' : 'false'}
                onChange={(e) => setSettings({ ...settings, autoReorder: e.target.value === 'true' })}
                className="mt-1 block w-full px-3 py-2 border rounded-lg"
              >
                <option value="true">Yes (Automatic Purchase Order)</option>
                <option value="false">No (Manual Approval Required)</option>
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700">Default Warehouse</label>
              <select
                value={settings.defaultWarehouse}
                onChange={(e) => setSettings({ ...settings, defaultWarehouse: e.target.value })}
                className="mt-1 block w-full px-3 py-2 border rounded-lg"
              >
                <option value="Manila">Manila Warehouse</option>
                <option value="Cebu">Cebu Warehouse</option>
                <option value="Davao">Davao Warehouse</option>
                <option value="Clark">Clark Hub</option>
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700">Inventory Valuation Method</label>
              <select
                value={settings.valuationMethod}
                onChange={(e) => setSettings({ ...settings, valuationMethod: e.target.value })}
                className="mt-1 block w-full px-3 py-2 border rounded-lg"
              >
                <option value="fifo">FIFO (First In, First Out)</option>
                <option value="lifo">LIFO (Last In, First Out)</option>
                <option value="weighted">Weighted Average</option>
              </select>
            </div>
          </div>
        </div>

        {/* Notification Settings */}
        <div className="bg-white rounded-xl shadow-md p-6">
          <h3 className="text-lg font-bold text-gray-800 mb-4 border-b pb-2 flex items-center gap-2">
            <Bell size={20} className="text-purple-600" /> Notification Settings
          </h3>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div>
              <label className="block text-sm font-medium text-gray-700">Low Stock Email Alerts</label>
              <select
                value={settings.lowStockAlerts ? 'true' : 'false'}
                onChange={(e) => setSettings({ ...settings, lowStockAlerts: e.target.value === 'true' })}
                className="mt-1 block w-full px-3 py-2 border rounded-lg"
              >
                <option value="true">Send to Inventory Manager</option>
                <option value="false">Disabled</option>
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700">Daily Summary Report</label>
              <select
                value={settings.dailySummary ? 'true' : 'false'}
                onChange={(e) => setSettings({ ...settings, dailySummary: e.target.value === 'true' })}
                className="mt-1 block w-full px-3 py-2 border rounded-lg"
              >
                <option value="true">Send Daily at 8 AM</option>
                <option value="false">Disabled</option>
              </select>
            </div>
          </div>
        </div>

        <div className="flex justify-end gap-3">
          <button
            type="button"
            onClick={resetSettings}
            className="px-4 py-2 bg-gray-200 text-gray-700 rounded-lg hover:bg-gray-300 transition"
          >
            <RefreshCw size={18} className="inline mr-2" /> Reset to Default
          </button>
          <button
            type="submit"
            disabled={loading}
            className="px-4 py-2 bg-purple-600 text-white rounded-lg hover:bg-purple-700 transition flex items-center gap-2"
          >
            {loading ? <RefreshCw size={18} className="animate-spin" /> : <Save size={18} />}
            Save All Settings
          </button>
        </div>
      </form>
    </div>
  );
};

export default Settings;
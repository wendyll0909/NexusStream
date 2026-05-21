import React from 'react';
import { Routes, Route, Navigate } from 'react-router-dom';
import { useAuth } from './contexts/AuthContext';
import ProtectedRoute from './components/Layout/ProtectedRoute';
import Layout from './components/Layout/Layout';
import Login from './pages/Login';
import Dashboard from './pages/Dashboard';
import Inventory from './pages/Inventory';
import Suppliers from './pages/Suppliers';
import Bids from './pages/Bids';
import Shipments from './pages/Shipments';
import Users from './pages/Users';
import Audit from './pages/Audit';
import Profile from './pages/Profile';
import Settings from './pages/Settings';

function App() {
  const { loading } = useAuth();

  if (loading) {
    return (
      <div className="min-h-screen bg-gradient-to-br from-purple-600 to-indigo-600 flex items-center justify-center">
        <div className="text-white text-center">
          <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-white mx-auto mb-4"></div>
          <p>Loading NexusStream...</p>
        </div>
      </div>
    );
  }

  return (
    <Routes>
      <Route path="/login" element={<Login />} />
      <Route path="/" element={<ProtectedRoute><Layout /></ProtectedRoute>}>
        <Route index element={<Navigate to="/dashboard" replace />} />
        <Route path="dashboard" element={<Dashboard />} />
        <Route path="inventory" element={<ProtectedRoute allowedRoles={['Admin', 'InventoryManager']}><Inventory /></ProtectedRoute>} />
        <Route path="suppliers" element={<ProtectedRoute allowedRoles={['Admin', 'ProcurementOfficer']}><Suppliers /></ProtectedRoute>} />
        <Route path="bids" element={<ProtectedRoute allowedRoles={['Admin', 'ProcurementOfficer']}><Bids /></ProtectedRoute>} />
        <Route path="shipments" element={<ProtectedRoute allowedRoles={['Admin', 'LogisticsCoordinator']}><Shipments /></ProtectedRoute>} />
        <Route path="users" element={<ProtectedRoute allowedRoles={['Admin']}><Users /></ProtectedRoute>} />
        <Route path="audit" element={<ProtectedRoute allowedRoles={['Admin']}><Audit /></ProtectedRoute>} />
        <Route path="profile" element={<Profile />} />
        <Route path="settings" element={<ProtectedRoute allowedRoles={['Admin']}><Settings /></ProtectedRoute>} />
      </Route>
    </Routes>
  );
}

export default App;
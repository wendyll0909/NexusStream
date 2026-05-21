import React, { useState } from 'react';
import { Outlet, useNavigate, NavLink } from 'react-router-dom';
import { useAuth } from '../../contexts/AuthContext';
import { 
  LayoutDashboard, 
  Package, 
  Truck, 
  FileText, 
  Users, 
  ClipboardList, 
  UserCircle, 
  Settings, 
  LogOut,
  Menu,
  X
} from 'lucide-react';

const Layout = () => {
  const { user, logout } = useAuth();
  const navigate = useNavigate();
  const [sidebarOpen, setSidebarOpen] = useState(false);

  const menuItems = [
    { path: '/dashboard', icon: LayoutDashboard, label: 'Dashboard', roles: ['Admin', 'InventoryManager', 'ProcurementOfficer', 'LogisticsCoordinator'] },
    { path: '/inventory', icon: Package, label: 'Inventory', roles: ['Admin', 'InventoryManager'] },
    { path: '/suppliers', icon: Truck, label: 'Suppliers', roles: ['Admin', 'ProcurementOfficer'] },
    { path: '/bids', icon: FileText, label: 'Bids', roles: ['Admin', 'ProcurementOfficer'] },
    { path: '/shipments', icon: ClipboardList, label: 'Shipments', roles: ['Admin', 'LogisticsCoordinator'] },
    { path: '/users', icon: Users, label: 'Users', roles: ['Admin'] },
    { path: '/audit', icon: ClipboardList, label: 'Audit Logs', roles: ['Admin'] },
    { path: '/profile', icon: UserCircle, label: 'Profile', roles: ['Admin', 'InventoryManager', 'ProcurementOfficer', 'LogisticsCoordinator'] },
    { path: '/settings', icon: Settings, label: 'Settings', roles: ['Admin'] },
  ];

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <div className="flex h-screen bg-gray-100">
      {/* Mobile sidebar toggle */}
      <button
        onClick={() => setSidebarOpen(!sidebarOpen)}
        className="lg:hidden fixed top-4 left-4 z-50 p-2 bg-purple-600 text-white rounded-lg"
      >
        {sidebarOpen ? <X size={20} /> : <Menu size={20} />}
      </button>

      {/* Sidebar */}
      <div className={`
        fixed inset-y-0 left-0 z-40 w-64 bg-gradient-to-b from-purple-800 to-purple-900 text-white transform transition-transform duration-300 ease-in-out
        ${sidebarOpen ? 'translate-x-0' : '-translate-x-full'}
        lg:relative lg:translate-x-0
      `}>
        <div className="p-6 border-b border-purple-700">
          <h1 className="text-2xl font-bold">NexusStream</h1>
          <p className="text-purple-300 text-sm mt-1">ISCMS v1.0</p>
        </div>

        <nav className="flex-1 py-6">
          {menuItems.map((item) => {
            if (!item.roles.includes(user?.role)) return null;
            return (
              <NavLink
                key={item.path}
                to={item.path}
                onClick={() => setSidebarOpen(false)}
                className={({ isActive }) => `
                  flex items-center space-x-3 px-6 py-3 transition-all duration-200
                  ${isActive ? 'bg-purple-700 border-l-4 border-purple-300' : 'hover:bg-purple-700/50'}
                `}
              >
                <item.icon size={20} />
                <span>{item.label}</span>
              </NavLink>
            );
          })}
        </nav>

        <div className="p-4 border-t border-purple-700">
          <div className="mb-4 text-sm text-purple-300 text-center">
            <div className="font-semibold text-white">{user?.name}</div>
            <div>{user?.role}</div>
          </div>
          <button
            onClick={handleLogout}
            className="w-full flex items-center justify-center space-x-2 px-4 py-2 bg-red-600 hover:bg-red-700 rounded-lg transition"
          >
            <LogOut size={18} />
            <span>Logout</span>
          </button>
        </div>
      </div>

      {/* Main Content */}
      <div className="flex-1 overflow-auto">
        <Outlet />
      </div>
    </div>
  );
};

export default Layout;
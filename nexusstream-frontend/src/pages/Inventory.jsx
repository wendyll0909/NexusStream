import React, { useState, useEffect } from 'react';
import { Plus, Pencil, Trash2, RefreshCw, Search, Download, Filter } from 'lucide-react';
import api from '../services/api';
import toast from 'react-hot-toast';

const Inventory = () => {
  const [items, setItems] = useState([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [editingItem, setEditingItem] = useState(null);
  const [searchTerm, setSearchTerm] = useState('');
  const [warehouseFilter, setWarehouseFilter] = useState('all');
  const [formData, setFormData] = useState({
    sku: '',
    itemName: '',
    stockLevel: 0,
    reorderPoint: 0,
    unitPrice: 0,
    warehouseLocation: '',
    adjustmentReason: 'initial'
  });

  useEffect(() => {
    loadInventory();
  }, []);

  const loadInventory = async () => {
    try {
      const response = await api.get('/inventory');
      if (response.success) {
        setItems(response.data);
      }
    } catch (error) {
      toast.error('Failed to load inventory');
    } finally {
      setLoading(false);
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      if (editingItem) {
        await api.put(`/inventory/${editingItem.itemID}`, formData);
        toast.success('Item updated successfully');
      } else {
        await api.post('/inventory', formData);
        toast.success('Item added successfully');
      }
      setShowModal(false);
      resetForm();
      loadInventory();
    } catch (error) {
      toast.error(error.message || 'Failed to save item');
    }
  };

  const handleDelete = async (id) => {
    if (window.confirm('Are you sure you want to delete this item?')) {
      try {
        await api.delete(`/inventory/${id}`);
        toast.success('Item deleted successfully');
        loadInventory();
      } catch (error) {
        toast.error('Failed to delete item');
      }
    }
  };

  const handleEdit = (item) => {
    setEditingItem(item);
    setFormData({
      sku: item.sku,
      itemName: item.itemName,
      stockLevel: item.stockLevel,
      reorderPoint: item.reorderPoint,
      unitPrice: item.unitPrice,
      warehouseLocation: item.warehouseLocation || '',
      adjustmentReason: 'restock'
    });
    setShowModal(true);
  };

  const resetForm = () => {
    setEditingItem(null);
    setFormData({
      sku: '',
      itemName: '',
      stockLevel: 0,
      reorderPoint: 0,
      unitPrice: 0,
      warehouseLocation: '',
      adjustmentReason: 'initial'
    });
  };

  const syncWarehouse = async () => {
    if (warehouseFilter === 'all') {
      toast.error('Please select a specific warehouse to sync');
      return;
    }
    try {
      await api.post('/inventory/sync-warehouse', { warehouse: warehouseFilter });
      toast.success(`Warehouse ${warehouseFilter} synchronized successfully`);
      loadInventory();
    } catch (error) {
      toast.error('Sync failed');
    }
  };

  const filteredItems = items.filter(item => {
    const matchesSearch = item.sku.toLowerCase().includes(searchTerm.toLowerCase()) ||
                         item.itemName.toLowerCase().includes(searchTerm.toLowerCase());
    const matchesWarehouse = warehouseFilter === 'all' || item.warehouseLocation === warehouseFilter;
    return matchesSearch && matchesWarehouse;
  });

  const downloadCSV = () => {
    const headers = ['SKU', 'Item Name', 'Stock Level', 'Reorder Point', 'Unit Price', 'Location'];
    const csvData = filteredItems.map(item => [
      item.sku,
      item.itemName,
      item.stockLevel,
      item.reorderPoint,
      item.unitPrice,
      item.warehouseLocation || '-'
    ]);
    
    const csvContent = [headers, ...csvData].map(row => row.join(',')).join('\n');
    const blob = new Blob([csvContent], { type: 'text/csv' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = 'inventory_report.csv';
    a.click();
    URL.revokeObjectURL(url);
    toast.success('Report downloaded');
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
      <div className="bg-white shadow-sm px-6 py-4 rounded-lg mb-6">
        <h2 className="text-2xl font-bold text-gray-800">Inventory Management</h2>
        <p className="text-gray-500">Manage your warehouse stock levels</p>
      </div>

      {/* Filters and Actions */}
      <div className="bg-white rounded-xl shadow-md p-4 mb-6">
        <div className="flex flex-wrap gap-4 items-end">
          <div className="flex-1 min-w-[200px]">
            <label className="block text-sm font-medium text-gray-700 mb-1">Search</label>
            <div className="relative">
              <Search className="absolute left-3 top-1/2 transform -translate-y-1/2 text-gray-400" size={18} />
              <input
                type="text"
                placeholder="Search by SKU or Item Name..."
                value={searchTerm}
                onChange={(e) => setSearchTerm(e.target.value)}
                className="w-full pl-10 pr-4 py-2 border rounded-lg focus:ring-2 focus:ring-purple-500"
              />
            </div>
          </div>
          
          <div className="flex-1 min-w-[200px]">
            <label className="block text-sm font-medium text-gray-700 mb-1">Warehouse</label>
            <select
              value={warehouseFilter}
              onChange={(e) => setWarehouseFilter(e.target.value)}
              className="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-purple-500"
            >
              <option value="all">All Warehouses</option>
              <option value="Manila">🏢 Manila Warehouse</option>
              <option value="Cebu">🏭 Cebu Warehouse</option>
              <option value="Davao">📦 Davao Warehouse</option>
              <option value="Clark">✈️ Clark Hub</option>
            </select>
          </div>
          
          <button
            onClick={syncWarehouse}
            className="bg-blue-600 hover:bg-blue-700 text-white px-5 py-2 rounded-lg flex items-center gap-2"
          >
            <RefreshCw size={18} /> Sync
          </button>
          
          <button
            onClick={downloadCSV}
            className="bg-green-600 hover:bg-green-700 text-white px-5 py-2 rounded-lg flex items-center gap-2"
          >
            <Download size={18} /> Export
          </button>
          
          <button
            onClick={() => setShowModal(true)}
            className="bg-purple-600 hover:bg-purple-700 text-white px-5 py-2 rounded-lg flex items-center gap-2"
          >
            <Plus size={18} /> Add Item
          </button>
        </div>
      </div>

      {/* Inventory Table */}
      <div className="bg-white rounded-xl shadow-md overflow-hidden">
        <div className="overflow-x-auto">
          <table className="w-full">
            <thead className="bg-gray-50">
              <tr>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">SKU</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Item Name</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Stock Level</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Reorder Point</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Unit Price</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Location</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Actions</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-200">
              {filteredItems.map((item) => {
                const isLowStock = item.stockLevel <= item.reorderPoint;
                return (
                  <tr key={item.itemID} className={`hover:bg-gray-50 ${isLowStock ? 'bg-red-50' : ''}`}>
                    <td className="px-6 py-4 font-mono text-sm font-medium">{item.sku}</td>
                    <td className="px-6 py-4">{item.itemName}</td>
                    <td className="px-6 py-4">
                      <span className={isLowStock ? 'text-red-600 font-bold' : 'text-green-600'}>
                        {isLowStock && '⚠️ '}{item.stockLevel} units
                      </span>
                    </td>
                    <td className="px-6 py-4 text-gray-500">{item.reorderPoint}</td>
                    <td className="px-6 py-4 font-semibold">₱{item.unitPrice.toLocaleString()}</td>
                    <td className="px-6 py-4">{item.warehouseLocation || '-'}</td>
                    <td className="px-6 py-4">
                      <button onClick={() => handleEdit(item)} className="text-blue-600 hover:text-blue-800 mr-3">
                        <Pencil size={18} />
                      </button>
                      <button onClick={() => handleDelete(item.itemID)} className="text-red-600 hover:text-red-800">
                        <Trash2 size={18} />
                      </button>
                    </td>
                  </tr>
                );
              })}
              {filteredItems.length === 0 && (
                <tr>
                  <td colSpan="7" className="px-6 py-4 text-center text-gray-500">No inventory items found</td>
                </tr>
              )}
            </tbody>
          </table>
        </div>
      </div>

      {/* Modal */}
      {showModal && (
        <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50">
          <div className="bg-white rounded-xl shadow-xl w-full max-w-md p-6 max-h-[90vh] overflow-y-auto">
            <h2 className="text-xl font-bold mb-4">{editingItem ? 'Edit Item' : 'Add Inventory Item'}</h2>
            <form onSubmit={handleSubmit}>
              <div className="space-y-3">
                <div>
                  <label className="block text-sm font-medium mb-1">SKU *</label>
                  <input
                    type="text"
                    value={formData.sku}
                    onChange={(e) => setFormData({ ...formData, sku: e.target.value })}
                    required
                    className="w-full px-3 py-2 border rounded-lg"
                  />
                </div>
                <div>
                  <label className="block text-sm font-medium mb-1">Item Name *</label>
                  <input
                    type="text"
                    value={formData.itemName}
                    onChange={(e) => setFormData({ ...formData, itemName: e.target.value })}
                    required
                    className="w-full px-3 py-2 border rounded-lg"
                  />
                </div>
                <div>
                  <label className="block text-sm font-medium mb-1">Stock Level *</label>
                  <input
                    type="number"
                    value={formData.stockLevel}
                    onChange={(e) => setFormData({ ...formData, stockLevel: parseInt(e.target.value) })}
                    required
                    className="w-full px-3 py-2 border rounded-lg"
                  />
                </div>
                <div>
                  <label className="block text-sm font-medium mb-1">Reorder Point *</label>
                  <input
                    type="number"
                    value={formData.reorderPoint}
                    onChange={(e) => setFormData({ ...formData, reorderPoint: parseInt(e.target.value) })}
                    required
                    className="w-full px-3 py-2 border rounded-lg"
                  />
                </div>
                <div>
                  <label className="block text-sm font-medium mb-1">Unit Price *</label>
                  <input
                    type="number"
                    step="0.01"
                    value={formData.unitPrice}
                    onChange={(e) => setFormData({ ...formData, unitPrice: parseFloat(e.target.value) })}
                    required
                    className="w-full px-3 py-2 border rounded-lg"
                  />
                </div>
                <div>
                  <label className="block text-sm font-medium mb-1">Warehouse Location</label>
                  <input
                    type="text"
                    value={formData.warehouseLocation}
                    onChange={(e) => setFormData({ ...formData, warehouseLocation: e.target.value })}
                    placeholder="e.g., Manila, Cebu, Davao, Clark"
                    className="w-full px-3 py-2 border rounded-lg"
                  />
                </div>
                {!editingItem && (
                  <div>
                    <label className="block text-sm font-medium mb-1">Adjustment Reason</label>
                    <select
                      value={formData.adjustmentReason}
                      onChange={(e) => setFormData({ ...formData, adjustmentReason: e.target.value })}
                      className="w-full px-3 py-2 border rounded-lg"
                    >
                      <option value="initial">Initial Stock Entry</option>
                      <option value="restock">Restock / Replenishment</option>
                      <option value="damage">Damaged Goods Write-off</option>
                      <option value="return">Customer Return</option>
                    </select>
                  </div>
                )}
              </div>
              <div className="flex gap-3 mt-6">
                <button type="submit" className="flex-1 bg-purple-600 text-white py-2 rounded-lg hover:bg-purple-700">
                  Save
                </button>
                <button
                  type="button"
                  onClick={() => {
                    setShowModal(false);
                    resetForm();
                  }}
                  className="flex-1 bg-gray-300 py-2 rounded-lg hover:bg-gray-400"
                >
                  Cancel
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
};

export default Inventory;
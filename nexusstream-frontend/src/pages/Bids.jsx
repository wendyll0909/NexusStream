import React, { useState, useEffect } from 'react';
import { Plus, CheckCircle, XCircle } from 'lucide-react';
import api from '../services/api';
import toast from 'react-hot-toast';

const Bids = () => {
  const [bids, setBids] = useState([]);
  const [suppliers, setSuppliers] = useState([]);
  const [inventory, setInventory] = useState([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [filter, setFilter] = useState('all');
  const [formData, setFormData] = useState({
    supplierID: '',
    itemID: '',
    quantity: 1,
    bidAmount: 0
  });

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      const [bidsRes, suppliersRes, inventoryRes] = await Promise.all([
        api.get('/bids'),
        api.get('/suppliers'),
        api.get('/inventory')
      ]);
      if (bidsRes.success) setBids(bidsRes.data);
      if (suppliersRes.success) setSuppliers(suppliersRes.data);
      if (inventoryRes.success) setInventory(inventoryRes.data);
    } catch (error) {
      toast.error('Failed to load data');
    } finally {
      setLoading(false);
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      await api.post('/bids', formData);
      toast.success('Bid submitted successfully');
      setShowModal(false);
      setFormData({ supplierID: '', itemID: '', quantity: 1, bidAmount: 0 });
      loadData();
    } catch (error) {
      toast.error(error.message || 'Failed to submit bid');
    }
  };

  const updateStatus = async (id, status) => {
    if (!window.confirm(`Are you sure you want to ${status.toLowerCase()} this bid?`)) return;
    try {
      await api.put(`/bids/${id}/status`, status);
      toast.success(`Bid ${status} successfully`);
      loadData();
    } catch (error) {
      toast.error('Failed to update bid status');
    }
  };

  const getStatusClass = (status) => {
    switch(status) {
      case 'Accepted': return 'bg-green-100 text-green-700';
      case 'Rejected': return 'bg-red-100 text-red-700';
      default: return 'bg-yellow-100 text-yellow-700';
    }
  };

  const filteredBids = filter === 'all' ? bids : bids.filter(b => b.status === filter);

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
          <h2 className="text-2xl font-bold text-gray-800">Procurement & Bidding</h2>
          <p className="text-gray-500">Manage supplier bids and purchase requisitions</p>
        </div>
        <button
          onClick={() => setShowModal(true)}
          className="bg-purple-600 hover:bg-purple-700 text-white px-4 py-2 rounded-lg flex items-center gap-2"
        >
          <Plus size={18} /> Create New Bid
        </button>
      </div>

      {/* Filters */}
      <div className="flex gap-2 mb-6">
        {['all', 'Pending', 'Accepted', 'Rejected'].map((f) => (
          <button
            key={f}
            onClick={() => setFilter(f)}
            className={`px-4 py-2 rounded-lg transition ${
              filter === f ? 'bg-purple-600 text-white' : 'bg-gray-200 text-gray-700 hover:bg-gray-300'
            }`}
          >
            {f.charAt(0).toUpperCase() + f.slice(1)}
          </button>
        ))}
      </div>

      {/* Bids Table */}
      <div className="bg-white rounded-xl shadow-md overflow-hidden">
        <div className="overflow-x-auto">
          <table className="w-full">
            <thead className="bg-gray-50">
              <tr>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Date</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Supplier</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Item</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Quantity</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Unit Price</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Total</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Status</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Actions</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-200">
              {filteredBids.map((bid) => (
                <tr key={bid.bidID} className="hover:bg-gray-50">
                  <td className="px-6 py-4 text-sm">{new Date(bid.submittedAt).toLocaleDateString()}</td>
                  <td className="px-6 py-4 font-medium">{bid.supplierName}</td>
                  <td className="px-6 py-4">{bid.itemName}</td>
                  <td className="px-6 py-4">{bid.quantity}</td>
                  <td className="px-6 py-4">₱{bid.bidAmount.toLocaleString()}</td>
                  <td className="px-6 py-4 font-bold">₱{(bid.bidAmount * bid.quantity).toLocaleString()}</td>
                  <td className="px-6 py-4">
                    <span className={`px-2 py-1 rounded-full text-xs font-semibold ${getStatusClass(bid.status)}`}>
                      {bid.status}
                    </span>
                  </td>
                  <td className="px-6 py-4">
                    {bid.status === 'Pending' ? (
                      <div className="flex gap-2">
                        <button onClick={() => updateStatus(bid.bidID, 'Accepted')} className="text-green-600 hover:text-green-800">
                          <CheckCircle size={18} />
                        </button>
                        <button onClick={() => updateStatus(bid.bidID, 'Rejected')} className="text-red-600 hover:text-red-800">
                          <XCircle size={18} />
                        </button>
                      </div>
                    ) : (
                      <span className="text-gray-400 text-sm">Processed</span>
                    )}
                  </td>
                </tr>
              ))}
              {filteredBids.length === 0 && (
                <tr>
                  <td colSpan="8" className="px-6 py-4 text-center text-gray-500">No bids found</td>
                </tr>
              )}
            </tbody>
          </table>
        </div>
      </div>

      {/* Create Bid Modal */}
      {showModal && (
        <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50">
          <div className="bg-white rounded-xl shadow-xl w-full max-w-md p-6">
            <h2 className="text-xl font-bold mb-4">Create New Bid</h2>
            <form onSubmit={handleSubmit}>
              <div className="space-y-3">
                <div>
                  <label className="block text-sm font-medium mb-1">Supplier *</label>
                  <select
                    value={formData.supplierID}
                    onChange={(e) => setFormData({ ...formData, supplierID: parseInt(e.target.value) })}
                    required
                    className="w-full px-3 py-2 border rounded-lg"
                  >
                    <option value="">Select Supplier</option>
                    {suppliers.map(s => (
                      <option key={s.supplierID} value={s.supplierID}>{s.companyName}</option>
                    ))}
                  </select>
                </div>
                <div>
                  <label className="block text-sm font-medium mb-1">Item *</label>
                  <select
                    value={formData.itemID}
                    onChange={(e) => setFormData({ ...formData, itemID: parseInt(e.target.value) })}
                    required
                    className="w-full px-3 py-2 border rounded-lg"
                  >
                    <option value="">Select Item</option>
                    {inventory.map(i => (
                      <option key={i.itemID} value={i.itemID}>{i.itemName} ({i.sku})</option>
                    ))}
                  </select>
                </div>
                <div>
                  <label className="block text-sm font-medium mb-1">Quantity *</label>
                  <input
                    type="number"
                    min="1"
                    value={formData.quantity}
                    onChange={(e) => setFormData({ ...formData, quantity: parseInt(e.target.value) })}
                    required
                    className="w-full px-3 py-2 border rounded-lg"
                  />
                </div>
                <div>
                  <label className="block text-sm font-medium mb-1">Bid Amount (₱) *</label>
                  <input
                    type="number"
                    step="0.01"
                    min="0.01"
                    value={formData.bidAmount}
                    onChange={(e) => setFormData({ ...formData, bidAmount: parseFloat(e.target.value) })}
                    required
                    className="w-full px-3 py-2 border rounded-lg"
                  />
                </div>
              </div>
              <div className="flex gap-3 mt-6">
                <button type="submit" className="flex-1 bg-purple-600 text-white py-2 rounded-lg hover:bg-purple-700">
                  Submit Bid
                </button>
                <button
                  type="button"
                  onClick={() => setShowModal(false)}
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

export default Bids;
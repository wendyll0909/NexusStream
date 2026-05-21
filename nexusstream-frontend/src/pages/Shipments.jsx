import React, { useState, useEffect } from 'react';
import { Plus, Pencil } from 'lucide-react';
import api from '../services/api';
import toast from 'react-hot-toast';

const Shipments = () => {
  const [shipments, setShipments] = useState([]);
  const [bids, setBids] = useState([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [showStatusModal, setShowStatusModal] = useState(false);
  const [selectedShipment, setSelectedShipment] = useState(null);
  const [filter, setFilter] = useState('all');
  const [formData, setFormData] = useState({
    bidID: '',
    trackingNumber: '',
    deliveryDate: ''
  });
  const [newStatus, setNewStatus] = useState('');

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      const [shipmentsRes, bidsRes] = await Promise.all([
        api.get('/shipments'),
        api.get('/bids')
      ]);
      if (shipmentsRes.success) setShipments(shipmentsRes.data);
      if (bidsRes.success) setBids(bidsRes.data.filter(b => b.status === 'Accepted'));
    } catch (error) {
      toast.error('Failed to load shipments');
    } finally {
      setLoading(false);
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      await api.post('/shipments', formData);
      toast.success('Shipment created successfully');
      setShowModal(false);
      setFormData({ bidID: '', trackingNumber: '', deliveryDate: '' });
      loadData();
    } catch (error) {
      toast.error(error.message || 'Failed to create shipment');
    }
  };

  const updateStatus = async () => {
    try {
      await api.put(`/shipments/${selectedShipment.shipmentID}/status`, newStatus);
      toast.success(`Status updated to ${newStatus}`);
      setShowStatusModal(false);
      loadData();
    } catch (error) {
      toast.error('Failed to update status');
    }
  };

  const getStatusClass = (status) => {
    switch(status) {
      case 'Delivered': return 'bg-green-100 text-green-700';
      case 'In Transit': return 'bg-blue-100 text-blue-700';
      case 'Cancelled': return 'bg-red-100 text-red-700';
      default: return 'bg-yellow-100 text-yellow-700';
    }
  };

  const filteredShipments = filter === 'all' ? shipments : shipments.filter(s => s.status === filter);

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
          <h2 className="text-2xl font-bold text-gray-800">Logistics & Shipments</h2>
          <p className="text-gray-500">Track and manage deliveries from suppliers</p>
        </div>
        <button
          onClick={() => setShowModal(true)}
          className="bg-purple-600 hover:bg-purple-700 text-white px-4 py-2 rounded-lg flex items-center gap-2"
        >
          <Plus size={18} /> Create Shipment
        </button>
      </div>

      {/* Filters */}
      <div className="flex gap-2 mb-6">
        {['all', 'Processing', 'In Transit', 'Delivered'].map((f) => (
          <button
            key={f}
            onClick={() => setFilter(f)}
            className={`px-4 py-2 rounded-lg transition ${
              filter === f ? 'bg-purple-600 text-white' : 'bg-gray-200 text-gray-700 hover:bg-gray-300'
            }`}
          >
            {f}
          </button>
        ))}
      </div>

      {/* Shipments Table */}
      <div className="bg-white rounded-xl shadow-md overflow-hidden">
        <div className="overflow-x-auto">
          <table className="w-full">
            <thead className="bg-gray-50">
              <tr>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Tracking #</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Item / Supplier</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Quantity</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Status</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Est. Delivery</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Actions</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-200">
              {filteredShipments.map((shipment) => {
                let bidInfo = { itemName: 'N/A', supplierName: 'N/A', quantity: 0 };
                if (shipment.bidInfo) {
                  const parts = shipment.bidInfo.split(' - ');
                  bidInfo.itemName = parts[0] || 'N/A';
                  bidInfo.quantity = parts[1]?.replace(' units', '') || 0;
                  bidInfo.supplierName = parts[2] || 'N/A';
                }
                return (
                  <tr key={shipment.shipmentID} className="hover:bg-gray-50">
                    <td className="px-6 py-4 font-mono text-sm font-bold text-purple-600">{shipment.trackingNumber}</td>
                    <td className="px-6 py-4">
                      <div className="font-medium">{bidInfo.itemName}</div>
                      <div className="text-xs text-gray-500">{bidInfo.supplierName}</div>
                    </td>
                    <td className="px-6 py-4">{bidInfo.quantity}</td>
                    <td className="px-6 py-4">
                      <span className={`px-2 py-1 rounded-full text-xs font-semibold ${getStatusClass(shipment.status)}`}>
                        {shipment.status}
                      </span>
                    </td>
                    <td className="px-6 py-4 text-sm">
                      {shipment.deliveryDate ? new Date(shipment.deliveryDate).toLocaleDateString() : '-'}
                    </td>
                    <td className="px-6 py-4">
                      <button
                        onClick={() => {
                          setSelectedShipment(shipment);
                          setNewStatus(shipment.status);
                          setShowStatusModal(true);
                        }}
                        className="text-purple-600 hover:text-purple-800"
                      >
                        <Pencil size={18} />
                      </button>
                    </td>
                  </tr>
                );
              })}
              {filteredShipments.length === 0 && (
                <tr>
                  <td colSpan="6" className="px-6 py-4 text-center text-gray-500">No shipments found</td>
                </tr>
              )}
            </tbody>
          </table>
        </div>
      </div>

      {/* Create Shipment Modal */}
      {showModal && (
        <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50">
          <div className="bg-white rounded-xl shadow-xl w-full max-w-md p-6">
            <h2 className="text-xl font-bold mb-4">Create New Shipment</h2>
            <form onSubmit={handleSubmit}>
              <div className="space-y-3">
                <div>
                  <label className="block text-sm font-medium mb-1">Accepted Bid *</label>
                  <select
                    value={formData.bidID}
                    onChange={(e) => setFormData({ ...formData, bidID: parseInt(e.target.value) })}
                    required
                    className="w-full px-3 py-2 border rounded-lg"
                  >
                    <option value="">Select Bid</option>
                    {bids.map(b => (
                      <option key={b.bidID} value={b.bidID}>
                        {b.itemName} - {b.supplierName} ({b.quantity} units)
                      </option>
                    ))}
                  </select>
                </div>
                <div>
                  <label className="block text-sm font-medium mb-1">Tracking Number *</label>
                  <input
                    type="text"
                    value={formData.trackingNumber}
                    onChange={(e) => setFormData({ ...formData, trackingNumber: e.target.value })}
                    placeholder="TRK-0000"
                    required
                    className="w-full px-3 py-2 border rounded-lg"
                  />
                </div>
                <div>
                  <label className="block text-sm font-medium mb-1">Expected Delivery Date *</label>
                  <input
                    type="date"
                    value={formData.deliveryDate}
                    onChange={(e) => setFormData({ ...formData, deliveryDate: e.target.value })}
                    required
                    className="w-full px-3 py-2 border rounded-lg"
                  />
                </div>
              </div>
              <div className="flex gap-3 mt-6">
                <button type="submit" className="flex-1 bg-purple-600 text-white py-2 rounded-lg hover:bg-purple-700">
                  Create Shipment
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

      {/* Update Status Modal */}
      {showStatusModal && selectedShipment && (
        <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50">
          <div className="bg-white rounded-xl shadow-xl w-full max-w-sm p-6">
            <h2 className="text-xl font-bold mb-4">Update Shipment Status</h2>
            <div className="mb-4">
              <label className="block text-sm font-medium mb-1">New Status</label>
              <select
                value={newStatus}
                onChange={(e) => setNewStatus(e.target.value)}
                className="w-full px-3 py-2 border rounded-lg"
              >
                <option value="Processing">Processing</option>
                <option value="In Transit">In Transit</option>
                <option value="Delivered">Delivered</option>
                <option value="Cancelled">Cancelled</option>
              </select>
            </div>
            <div className="flex gap-3">
              <button onClick={updateStatus} className="flex-1 bg-purple-600 text-white py-2 rounded-lg hover:bg-purple-700">
                Update
              </button>
              <button
                onClick={() => setShowStatusModal(false)}
                className="flex-1 bg-gray-300 py-2 rounded-lg hover:bg-gray-400"
              >
                Cancel
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default Shipments;
import React, { createContext, useState, useContext, useEffect } from 'react';
import api from '../services/api';
import toast from 'react-hot-toast';

const AuthContext = createContext();

export const useAuth = () => useContext(AuthContext);

export const AuthProvider = ({ children }) => {
  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(true);
  const [token, setToken] = useState(localStorage.getItem('token'));

  useEffect(() => {
    if (token) {
      loadUser();
    } else {
      setLoading(false);
    }
  }, [token]);

  const loadUser = async () => {
    try {
      const response = await api.get('/auth/me');
      if (response.success) {
        setUser({
          id: response.data.userID,
          name: response.data.fullName,
          username: response.data.userName,
          email: response.data.email,
          role: response.data.role,
        });
      }
    } catch (error) {
      console.error('Failed to load user:', error);
      logout();
    } finally {
      setLoading(false);
    }
  };

  const login = async (username, password, captchaToken, otpCode = null) => {
    try {
      const payload = { userName: username, password, captchaToken };
      if (otpCode) payload.otpCode = otpCode;
      
      const response = await api.post('/auth/login', payload);
      
      if (response.success && response.data) {
        if (response.data.requiresMfa) {
          return { requiresMfa: true, userId: response.data.userId, debugOtp: response.data.debugOtp };
        }
        
        localStorage.setItem('token', response.data.token);
        setToken(response.data.token);
        setUser({
          id: response.data.user.userID,
          name: response.data.user.fullName,
          username: response.data.user.userName,
          email: response.data.user.email,
          role: response.data.user.role,
        });
        return { success: true };
      }
      return { success: false, message: response.message };
    } catch (error) {
      return { success: false, message: error.message };
    }
  };

  const logout = () => {
    localStorage.removeItem('token');
    setToken(null);
    setUser(null);
    toast.success('Logged out successfully');
  };

  const hasRole = (roles) => {
    if (!user) return false;
    if (typeof roles === 'string') return user.role === roles;
    return roles.includes(user.role);
  };

  return (
    <AuthContext.Provider value={{ user, token, loading, login, logout, hasRole, isAuthenticated: !!token }}>
      {children}
    </AuthContext.Provider>
  );
};
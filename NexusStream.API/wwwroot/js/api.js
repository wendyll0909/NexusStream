// api.js - Unified API service with error handling

const API_BASE_URL = CONFIG.API_BASE_URL;

const api = {
  async request(endpoint, options = {}) {
    const token = localStorage.getItem("token");

    const defaultHeaders = {
      "Content-Type": "application/json",
      Accept: "application/json",
    };

    if (token) {
      defaultHeaders["Authorization"] = `Bearer ${token}`;
    }

    try {
      const response = await fetch(`${API_BASE_URL}/${endpoint}`, {
        ...options,
        headers: { ...defaultHeaders, ...options.headers },
      });

      const data = await response.json();

      if (!response.ok) {
        if (response.status === 401) {
          localStorage.clear();
          window.location.href = "/index.html";
          throw new Error("Session expired. Please login again.");
        }

        // Display validation errors if present
        if (data.Errors && data.Errors.length > 0) {
          const errorMessage = data.Errors.join(", ");
          throw new Error(errorMessage);
        }

        throw new Error(
          data.Message || `HTTP ${response.status}: ${response.statusText}`,
        );
      }

      return data;
    } catch (error) {
      console.error(`API Error [${endpoint}]:`, error);
      throw error;
    }
  },

  get(endpoint) {
    return this.request(endpoint, { method: "GET" });
  },

  post(endpoint, data) {
    return this.request(endpoint, {
      method: "POST",
      body: JSON.stringify(data),
    });
  },

  put(endpoint, data) {
    return this.request(endpoint, {
      method: "PUT",
      body: JSON.stringify(data),
    });
  },

  delete(endpoint) {
    return this.request(endpoint, { method: "DELETE" });
  },

  isAuthenticated() {
    const token = localStorage.getItem("token");
    if (!token) return false;

    try {
      const payload = JSON.parse(atob(token.split(".")[1]));
      const exp = payload.exp * 1000;
      return exp > Date.now();
    } catch {
      return !!token;
    }
  },

  getCurrentUser() {
    return {
      id: localStorage.getItem("userId"),
      name: localStorage.getItem("userName"),
      role: localStorage.getItem("userRole"),
      isAuthenticated: this.isAuthenticated(),
    };
  },

  logout() {
    localStorage.clear();
    window.location.href = "/index.html";
  },
};

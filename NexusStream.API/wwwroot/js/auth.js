// Check if user is logged in
(function checkAuth() {
    const token = localStorage.getItem('token');
    const user = JSON.parse(localStorage.getItem('user') || '{}');

    if (!token) {
        window.location.href = '/index.html';
        return;
    }

    // Role-based UI protection
    const currentPath = window.location.pathname;
    if (currentPath.includes('users.html') && user.role !== 'Admin') {
        alert('Access Denied: Admins Only');
        window.location.href = '/layout.html';
    }
})();

function getAuthHeader() {
    return {
        'Authorization': `Bearer ${localStorage.getItem('token')}`,
        'Content-Type': 'application/json'
    };
}
import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import LoginPage from '../auth/LoginPage';
import RegisterPage from '../auth/RegisterPage';
import ProtectedRoute from '../auth/ProtectedRoute';
import AdminLayout from '../layouts/AdminLayout';
import DashboardPage from '../features/dashboard/DashboardPage';

export default function AppRoutes() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/login" element={<LoginPage />} />
        <Route path="/register" element={<RegisterPage />} />
        <Route path="/" element={<ProtectedRoute><AdminLayout /></ProtectedRoute>}>
          <Route index element={<DashboardPage />} />
          <Route path="visitors" element={<div><h1>Visitors</h1><p>Coming soon...</p></div>} />
          <Route path="locations" element={<div><h1>Locations</h1><p>Coming soon...</p></div>} />
          <Route path="security" element={<div><h1>Security</h1><p>Coming soon...</p></div>} />
          <Route path="deliveries" element={<div><h1>Deliveries</h1><p>Coming soon...</p></div>} />
          <Route path="settings" element={<div><h1>Settings</h1><p>Coming soon...</p></div>} />
        </Route>
        <Route path="*" element={<Navigate to="/" replace />} />
      </Routes>
    </BrowserRouter>
  );
}

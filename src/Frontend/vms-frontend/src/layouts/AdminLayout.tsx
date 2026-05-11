import { Outlet, Link, useNavigate } from 'react-router-dom';
import { useAuthStore } from '../stores/authStore';
import { LogOut, LayoutDashboard, Users, Building2, Settings, Shield, Bell, Package } from 'lucide-react';

const navItems = [
  { to: '/', icon: LayoutDashboard, label: 'Dashboard' },
  { to: '/visitors', icon: Users, label: 'Visitors' },
  { to: '/locations', icon: Building2, label: 'Locations' },
  { to: '/security', icon: Shield, label: 'Security' },
  { to: '/deliveries', icon: Package, label: 'Deliveries' },
  { to: '/settings', icon: Settings, label: 'Settings' },
];

export default function AdminLayout() {
  const { user, logout } = useAuthStore();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <div data-testid="admin-layout" style={{ display: 'flex', minHeight: '100vh' }}>
      <aside style={{ width: '240px', background: '#1e293b', color: 'white', padding: '1rem 0', display: 'flex', flexDirection: 'column' }}>
        <div style={{ padding: '0 1rem 1.5rem', borderBottom: '1px solid #334155' }}>
          <h2 style={{ fontSize: '1.125rem', fontWeight: 700 }}>VMS</h2>
          <p style={{ fontSize: '0.75rem', color: '#94a3b8', marginTop: '0.25rem' }}>Visitor Management</p>
        </div>
        <nav style={{ flex: 1, padding: '1rem 0' }}>
          {navItems.map(({ to, icon: Icon, label }) => (
            <Link key={to} to={to} data-testid={`nav-${label.toLowerCase()}`} style={{ display: 'flex', alignItems: 'center', gap: '0.75rem', padding: '0.625rem 1rem', color: '#cbd5e1', textDecoration: 'none', fontSize: '0.875rem' }}>
              <Icon size={18} />
              {label}
            </Link>
          ))}
        </nav>
        <div style={{ padding: '1rem', borderTop: '1px solid #334155' }}>
          <p style={{ fontSize: '0.75rem', color: '#94a3b8' }}>{user?.fullName}</p>
          <button data-testid="signout-button" onClick={handleLogout} style={{ display: 'flex', alignItems: 'center', gap: '0.5rem', marginTop: '0.5rem', background: 'none', border: 'none', color: '#ef4444', cursor: 'pointer', fontSize: '0.875rem', padding: 0 }}>
            <LogOut size={16} /> Sign Out
          </button>
        </div>
      </aside>
      <main style={{ flex: 1, background: '#f8fafc' }}>
        <header style={{ background: 'white', borderBottom: '1px solid #e2e8f0', padding: '0.75rem 1.5rem', display: 'flex', justifyContent: 'flex-end', alignItems: 'center', gap: '1rem' }}>
          <button style={{ background: 'none', border: 'none', cursor: 'pointer', position: 'relative' }}>
            <Bell size={20} color="#64748b" />
          </button>
        </header>
        <div style={{ padding: '1.5rem' }}>
          <Outlet />
        </div>
      </main>
    </div>
  );
}

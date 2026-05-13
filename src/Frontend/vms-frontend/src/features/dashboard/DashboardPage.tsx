import { useEffect } from 'react';
import { Users, LogIn, LogOut, AlertTriangle, Package } from 'lucide-react';
import { locationsApi } from '../../api/locations';

const stats = [
  { label: 'On-Site Visitors', value: '—', icon: Users, color: '#2563eb' },
  { label: 'Expected Today', value: '—', icon: LogIn, color: '#16a34a' },
  { label: 'Checked Out', value: '—', icon: LogOut, color: '#6b7280' },
  { label: 'Active Alerts', value: '—', icon: AlertTriangle, color: '#dc2626' },
  { label: 'Pending Deliveries', value: '—', icon: Package, color: '#d97706' },
];

export default function DashboardPage() {
  useEffect(() => {
    // #region agent log
    fetch('http://127.0.0.1:7661/ingest/f46c09a9-e12e-4b8b-88c5-eea17ac11154',{method:'POST',headers:{'Content-Type':'application/json','X-Debug-Session-Id':'2028bb'},body:JSON.stringify({sessionId:'2028bb',runId:'post-fix',hypothesisId:'H2',location:'DashboardPage.tsx:mount',message:'dashboard_locations_probe_start',data:{lsTokenLen:(localStorage.getItem('accessToken')??'').length},timestamp:Date.now()})}).catch(()=>{});
    // #endregion
    // Keep a lightweight authenticated probe so 401 interceptor can expire sessions consistently.
    locationsApi.getAll().catch(() => {});
  }, []);

  return (
    <div data-testid="dashboard-page">
      <h1 style={{ fontSize: '1.5rem', fontWeight: 700, marginBottom: '1.5rem' }}>Dashboard</h1>
      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(200px, 1fr))', gap: '1rem', marginBottom: '2rem' }}>
        {stats.map(({ label, value, icon: Icon, color }) => (
          <div key={label} data-testid="dashboard-stat-card" style={{ background: 'white', borderRadius: '8px', padding: '1.25rem', boxShadow: '0 1px 3px rgba(0,0,0,0.1)' }}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start' }}>
              <div>
                <p style={{ fontSize: '0.75rem', color: '#64748b', textTransform: 'uppercase', letterSpacing: '0.05em' }}>{label}</p>
                <p style={{ fontSize: '1.75rem', fontWeight: 700, marginTop: '0.25rem' }}>{value}</p>
              </div>
              <div style={{ background: `${color}15`, padding: '0.5rem', borderRadius: '8px' }}>
                <Icon size={20} color={color} />
              </div>
            </div>
          </div>
        ))}
      </div>
      <div style={{ background: 'white', borderRadius: '8px', padding: '1.25rem', boxShadow: '0 1px 3px rgba(0,0,0,0.1)' }}>
        <h2 style={{ fontSize: '1rem', fontWeight: 600, marginBottom: '1rem' }}>Recent Visitors</h2>
        <p style={{ color: '#64748b' }}>No visitors checked in yet. Data will appear here once the system is connected.</p>
      </div>
    </div>
  );
}

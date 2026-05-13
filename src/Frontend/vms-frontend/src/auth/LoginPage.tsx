import { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { useAuthStore } from '../stores/authStore';
import { authApi } from '../api/auth';
import { parseTokensFromAuthPayload } from '../utils/storedToken';
import toast from 'react-hot-toast';

export default function LoginPage() {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();
  const login = useAuthStore((s) => s.login);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      const { data } = await authApi.login({ email, password });
      const { accessToken, refreshToken } = parseTokensFromAuthPayload(data);
      // #region agent log
      const d = data as unknown as Record<string, unknown>;
      fetch('http://127.0.0.1:7661/ingest/f46c09a9-e12e-4b8b-88c5-eea17ac11154',{method:'POST',headers:{'Content-Type':'application/json','X-Debug-Session-Id':'2028bb'},body:JSON.stringify({sessionId:'2028bb',runId:'post-fix',hypothesisId:'H1',location:'LoginPage.tsx:login_ok',message:'login_response_shape',data:{keys:Object.keys(d).sort(),camelAccessLen:typeof d.accessToken==='string'?String(d.accessToken).length:null,pascalAccessLen:typeof d.AccessToken==='string'?String(d.AccessToken).length:null,parsedAccessLen:accessToken.length},timestamp:Date.now()})}).catch(()=>{});
      // #endregion
      if (!accessToken) {
        toast.error('Login response missing access token.');
        return;
      }
      login(accessToken, refreshToken || '', {
        userId: data.userId,
        email: data.email,
        fullName: data.fullName,
        roles: data.roles,
      });
      toast.success('Welcome back!');
      navigate('/');
    } catch (err: any) {
      toast.error(err.response?.data?.error || 'Login failed');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div data-testid="login-page" style={{ minHeight: '100vh', display: 'flex', alignItems: 'center', justifyContent: 'center', background: '#f5f5f5' }}>
      <div style={{ background: 'white', padding: '2rem', borderRadius: '8px', boxShadow: '0 2px 10px rgba(0,0,0,0.1)', width: '100%', maxWidth: '400px' }}>
        <h1 style={{ textAlign: 'center', marginBottom: '1.5rem', fontSize: '1.5rem' }}>Visitor Management System</h1>
        <form onSubmit={handleSubmit} data-testid="login-form">
          <div style={{ marginBottom: '1rem' }}>
            <label style={{ display: 'block', marginBottom: '0.25rem', fontWeight: 500 }}>Email</label>
            <input
              data-testid="login-email"
              type="email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              required
              style={{ width: '100%', padding: '0.5rem', border: '1px solid #ddd', borderRadius: '4px', boxSizing: 'border-box' }}
            />
          </div>
          <div style={{ marginBottom: '1.5rem' }}>
            <label style={{ display: 'block', marginBottom: '0.25rem', fontWeight: 500 }}>Password</label>
            <input
              data-testid="login-password"
              type="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              required
              style={{ width: '100%', padding: '0.5rem', border: '1px solid #ddd', borderRadius: '4px', boxSizing: 'border-box' }}
            />
          </div>
          <button
            data-testid="login-submit"
            type="submit"
            disabled={loading}
            style={{ width: '100%', padding: '0.75rem', background: '#2563eb', color: 'white', border: 'none', borderRadius: '4px', cursor: 'pointer', fontWeight: 600 }}
          >
            {loading ? 'Signing in...' : 'Sign In'}
          </button>
        </form>
        <p style={{ textAlign: 'center', marginTop: '1rem', color: '#666' }}>
          Don't have an account? <Link to="/register" style={{ color: '#2563eb' }}>Register</Link>
        </p>
      </div>
    </div>
  );
}

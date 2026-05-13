import { create } from 'zustand';
import { sanitizeStoredAccessToken } from '../utils/storedToken';

interface AuthState {
  accessToken: string | null;
  user: {
    userId: string;
    email: string;
    fullName: string;
    roles: string[];
  } | null;
  isAuthenticated: boolean;
  login: (token: string, refreshToken: string, user: AuthState['user']) => void;
  logout: () => void;
}

export const useAuthStore = create<AuthState>((set) => ({
  accessToken: sanitizeStoredAccessToken(localStorage.getItem('accessToken')),
  user: localStorage.getItem('user') ? JSON.parse(localStorage.getItem('user')!) : null,
  isAuthenticated: !!sanitizeStoredAccessToken(localStorage.getItem('accessToken')),
  login: (token, refreshToken, user) => {
    const at = sanitizeStoredAccessToken(typeof token === 'string' ? token : null);
    const rtRaw = sanitizeStoredAccessToken(typeof refreshToken === 'string' ? refreshToken : null);
    if (!at) {
      return;
    }
    localStorage.setItem('accessToken', at);
    if (rtRaw) {
      localStorage.setItem('refreshToken', rtRaw);
    }
    localStorage.setItem('user', JSON.stringify(user));
    set({ accessToken: at, user, isAuthenticated: true });
  },
  logout: () => {
    localStorage.removeItem('accessToken');
    localStorage.removeItem('refreshToken');
    localStorage.removeItem('user');
    set({ accessToken: null, user: null, isAuthenticated: false });
  },
}));

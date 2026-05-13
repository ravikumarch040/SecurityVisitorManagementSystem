import axios, { type AxiosError, type InternalAxiosRequestConfig } from 'axios';
import { parseTokensFromAuthPayload, sanitizeStoredAccessToken } from '../utils/storedToken';

const API_BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000/api';
const REFRESH_RELATIVE = '/auth/refresh';

const apiClient = axios.create({
  baseURL: API_BASE_URL,
  headers: { 'Content-Type': 'application/json' },
});

type ReqWithRetry = InternalAxiosRequestConfig & { _retry?: boolean };

let refreshFlight: Promise<string | null> | null = null;

async function rotateAccessViaRefreshOnce(): Promise<string | null> {
  const refresh = sanitizeStoredAccessToken(localStorage.getItem('refreshToken'));
  if (!refresh) return null;
  const base = API_BASE_URL.replace(/\/$/, '');
  try {
    const { data } = await axios.post<unknown>(
      `${base}${REFRESH_RELATIVE}`,
      { refreshToken: refresh },
      { headers: { 'Content-Type': 'application/json' } },
    );
    const parsed = parseTokensFromAuthPayload(data);
    // #region agent log
    fetch('http://127.0.0.1:7661/ingest/f46c09a9-e12e-4b8b-88c5-eea17ac11154', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json', 'X-Debug-Session-Id': '2028bb' },
      body: JSON.stringify({
        sessionId: '2028bb',
        runId: 'refresh-path',
        hypothesisId: 'H-RF',
        location: 'client.ts:refresh',
        message: 'refresh_exchange_result',
        data: {
          parsedAccessLen: parsed.accessToken.length,
          parsedRefreshLen: parsed.refreshToken.length,
        },
        timestamp: Date.now(),
      }),
    }).catch(() => {});
    // #endregion
    if (!parsed.accessToken) return null;
    localStorage.setItem('accessToken', parsed.accessToken);
    const rtSan = sanitizeStoredAccessToken(parsed.refreshToken || null);
    if (rtSan) localStorage.setItem('refreshToken', rtSan);
    return parsed.accessToken;
  } catch {
    return null;
  }
}

apiClient.interceptors.request.use((config) => {
  const token = sanitizeStoredAccessToken(localStorage.getItem('accessToken'));
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  const rawLs = localStorage.getItem('accessToken');
  // #region agent log
  fetch('http://127.0.0.1:7661/ingest/f46c09a9-e12e-4b8b-88c5-eea17ac11154',{method:'POST',headers:{'Content-Type':'application/json','X-Debug-Session-Id':'2028bb'},body:JSON.stringify({sessionId:'2028bb',runId:'post-fix',hypothesisId:'H5',location:'client.ts:request',message:'outgoing_api_request',data:{baseURL:API_BASE_URL,method:config.method?.toUpperCase?.()??'',url:String(config.url??''),hasAuthHeader:!!config.headers.Authorization,tokenRawLen:(rawLs??'').length,tokenAccepted:!!token},timestamp:Date.now()})}).catch(()=>{});
  try {
    sessionStorage.setItem(
      '__vms_dbg_req',
      JSON.stringify({ t: Date.now(), url: String(config.url ?? ''), hasBearer: !!config.headers.Authorization }),
    );
  } catch {
    /* ignore */
  }
  // #endregion
  return config;
});

apiClient.interceptors.response.use(
  (response) => response,
  async (error: AxiosError) => {
    const orig = error.config as ReqWithRetry | undefined;
    const st = error.response?.status;
    const ru = orig?.url ?? '';
    const rm = orig?.method ?? '';
    const pathLower = String(ru).toLowerCase();

    const shouldSilentRefresh =
      st === 401 &&
      !!orig &&
      !orig._retry &&
      !pathLower.includes('/auth/refresh') &&
      !pathLower.includes('/auth/login');

    if (shouldSilentRefresh) {
      orig._retry = true;
      if (!refreshFlight) {
        refreshFlight = rotateAccessViaRefreshOnce().finally(() => {
          refreshFlight = null;
        });
      }
      const fresh = await refreshFlight;
      if (fresh && orig.headers) {
        orig.headers.Authorization = `Bearer ${fresh}`;
        return apiClient(orig);
      }
    }

    // #region agent log
    fetch('http://127.0.0.1:7661/ingest/f46c09a9-e12e-4b8b-88c5-eea17ac11154',{method:'POST',headers:{'Content-Type':'application/json','X-Debug-Session-Id':'2028bb'},body:JSON.stringify({sessionId:'2028bb',runId:'post-fix',hypothesisId:'H2',location:'client.ts:response_error',message:'api_response_error',data:{status:st??null,url:String(ru),method:String(rm)},timestamp:Date.now()})}).catch(()=>{});
    try {
      sessionStorage.setItem('__vms_dbg_err', JSON.stringify({ t: Date.now(), status: st ?? null, url: String(ru), method: String(rm) }));
    } catch {
      /* ignore */
    }
    // #endregion
    if (error.response?.status === 401) {
      localStorage.removeItem('accessToken');
      localStorage.removeItem('refreshToken');
      window.location.href = '/login';
    }
    return Promise.reject(error);
  },
);

export default apiClient;

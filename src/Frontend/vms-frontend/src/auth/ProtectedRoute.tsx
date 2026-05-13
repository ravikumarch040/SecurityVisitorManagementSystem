import { Navigate } from 'react-router-dom';
import { useAuthStore } from '../stores/authStore';

interface Props {
  children: React.ReactNode;
  roles?: string[];
}

export default function ProtectedRoute({ children, roles }: Props) {
  const { isAuthenticated, user } = useAuthStore();

  // #region agent log
  fetch('http://127.0.0.1:7661/ingest/f46c09a9-e12e-4b8b-88c5-eea17ac11154',{method:'POST',headers:{'Content-Type':'application/json','X-Debug-Session-Id':'2028bb'},body:JSON.stringify({sessionId:'2028bb',runId:'post-fix',hypothesisId:'H4',location:'ProtectedRoute.tsx:render',message:'guard_render',data:{isAuthenticated:!!isAuthenticated,lsTokenLen:(typeof localStorage!=='undefined'?(localStorage.getItem('accessToken')??''):'').length,path:(typeof window!=='undefined'?window.location.pathname:''),userId:user?.userId??null},timestamp:Date.now()})}).catch(()=>{});
  // #endregion

  if (!isAuthenticated) return <Navigate to="/login" replace />;
  if (roles && user && !roles.some((r) => user.roles.includes(r))) {
    return <Navigate to="/" replace />;
  }

  return <>{children}</>;
}

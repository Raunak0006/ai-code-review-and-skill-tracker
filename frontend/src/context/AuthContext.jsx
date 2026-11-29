import { createContext, useContext, useState, useEffect } from 'react';
import { loginStudent as loginApi, registerStudent as registerApi } from '../services/api';

const AuthContext = createContext(null);

export const useAuth = () => {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error('useAuth must be used within AuthProvider');
  return ctx;
};

export const AuthProvider = ({ children }) => {
  const [token, setToken] = useState(null);
  const [studentName, setStudentName] = useState('');
  const [studentId, setStudentId] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const savedToken = localStorage.getItem('token');
    const savedName = localStorage.getItem('studentName');
    const savedId = localStorage.getItem('studentId');
    if (savedToken) {
      setToken(savedToken);
      setStudentName(savedName || '');
      setStudentId(savedId ? parseInt(savedId) : null);
    }
    setLoading(false);
  }, []);

  const login = async (email, password) => {
    const res = await loginApi({ email, password });
    const { token: t, studentName: name, studentId: id } = res.data;
    setToken(t);
    setStudentName(name);
    setStudentId(id);
    localStorage.setItem('token', t);
    localStorage.setItem('studentName', name);
    localStorage.setItem('studentId', String(id));
    return res.data;
  };

  const register = async (name, email, password) => {
    const res = await registerApi({ name, email, password });
    return res.data;
  };

  const logout = () => {
    setToken(null);
    setStudentName('');
    setStudentId(null);
    localStorage.removeItem('token');
    localStorage.removeItem('studentName');
    localStorage.removeItem('studentId');
  };

  const isAuthenticated = !!token;

  return (
    <AuthContext.Provider value={{ token, studentName, studentId, isAuthenticated, loading, login, register, logout }}>
      {children}
    </AuthContext.Provider>
  );
};

export default AuthContext;

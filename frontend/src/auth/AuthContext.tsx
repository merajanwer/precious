import React, { createContext, useCallback, useContext, useEffect, useState } from 'react';
import { http, tokenStore } from '../api/http';
import type { LoginPortal, LoginResponse, UserProfile } from '../types/api';

interface AuthContextValue {
  user: UserProfile | null;
  loading: boolean;
  login: (portal: LoginPortal, identifier: string, password: string, isCccPractice?: boolean) => Promise<void>;
  logout: () => void;
}

const AuthContext = createContext<AuthContextValue | null>(null);

export const AuthProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const [user, setUser] = useState<UserProfile | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const token = tokenStore.get();
    if (!token) {
      setLoading(false);
      return;
    }

    http
      .get<UserProfile>('/auth/me')
      .then((res) => setUser(res.data))
      .catch(() => {
        tokenStore.clear();
        setUser(null);
      })
      .finally(() => setLoading(false));
  }, []);

  const login = useCallback(
    async (portal: LoginPortal, identifier: string, password: string, isCccPractice = false) => {
      const { data } = await http.post<LoginResponse>('/auth/login', {
        portal,
        identifier,
        password,
        isCccPractice,
      });
      tokenStore.set(data.accessToken);
      setUser(data.user);
    },
    [],
  );

  const logout = useCallback(() => {
    tokenStore.clear();
    setUser(null);
  }, []);

  return <AuthContext.Provider value={{ user, loading, login, logout }}>{children}</AuthContext.Provider>;
};

export function useAuth(): AuthContextValue {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error('useAuth must be used inside AuthProvider');
  return ctx;
}

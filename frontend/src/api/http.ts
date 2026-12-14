import axios from 'axios';

const TOKEN_STORAGE_KEY = 'precious_jwt_token';

export const tokenStore = {
  get: (): string | null => sessionStorage.getItem(TOKEN_STORAGE_KEY),
  set: (token: string) => sessionStorage.setItem(TOKEN_STORAGE_KEY, token),
  clear: () => sessionStorage.removeItem(TOKEN_STORAGE_KEY),
};

export const http = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL || '/api',
  timeout: 15000,
});

http.interceptors.request.use((config) => {
  const token = tokenStore.get();
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

http.interceptors.response.use(
  (res) => res,
  (err) => {
    if (err.response?.status === 401) {
      tokenStore.clear();
      if (window.location.pathname !== '/login') {
        window.location.href = '/login';
      }
    }
    return Promise.reject(err);
  },
);

import { create } from 'zustand';
import type { User } from '../types/auth';

interface AuthState {
  token: string | null;
  refreshToken: string | null;
  user: User | null;
  isAuthenticated: boolean;
  login: (token: string, refreshToken: string, user: User) => void;
  logout: () => void;
  setUser: (user: User) => void;
}

export const useAuthStore = create<AuthState>((set) => ({
  token: localStorage.getItem('spendledger_token'),
  refreshToken: localStorage.getItem('spendledger_refresh_token'),
  user: null,
  isAuthenticated: !!localStorage.getItem('spendledger_token'),

  login: (token, refreshToken, user) => {
    localStorage.setItem('spendledger_token', token);
    localStorage.setItem('spendledger_refresh_token', refreshToken);
    set({ token, refreshToken, user, isAuthenticated: true });
  },

  logout: () => {
    localStorage.removeItem('spendledger_token');
    localStorage.removeItem('spendledger_refresh_token');
    set({ token: null, refreshToken: null, user: null, isAuthenticated: false });
  },

  setUser: (user) => set({ user }),
}));

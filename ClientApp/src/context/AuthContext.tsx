// src/context/AuthContext.tsx
import React, { createContext, useContext, useEffect, useState } from 'react';
import type {
    AuthResponse,
    LoginRequest,
    RegisterRequest,
} from '../api/authApi';
import { login, me, register } from '../api/authApi';



export interface AuthState {
    user: AuthResponse['user'] | null;
    token: string | null;
    loading: boolean;
}

interface AuthContextValue extends AuthState {
    loginUser: (req: LoginRequest) => Promise<void>;
    registerUser: (req: RegisterRequest) => Promise<void>;
    logout: () => void;
}

const AuthContext = createContext<AuthContextValue | undefined>(undefined);

export const AuthProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
    const [user, setUser] = useState<AuthState['user']>(null);
    const [token, setToken] = useState<string | null>(localStorage.getItem('authToken'));
    const [loading, setLoading] = useState<boolean>(true);

    useEffect(() => {
        if (!token) {
            setLoading(false);
            return;
        }

        me()
            .then((u) => {
                setUser(u);
            })
            .catch(() => {
                setUser(null);
                setToken(null);
                localStorage.removeItem('authToken');
            })
            .finally(() => setLoading(false));
    }, [token]);

    const loginUser = async (req: LoginRequest) => {
        const res = await login(req);
        setUser(res.user);
        setToken(res.token);
        localStorage.setItem('authToken', res.token);
    };

    const registerUser = async (req: RegisterRequest) => {
        const res = await register(req);
        setUser(res.user);
        setToken(res.token);
        localStorage.setItem('authToken', res.token);
    };

    const logout = () => {
        setUser(null);
        setToken(null);
        localStorage.removeItem('authToken');
    };

    const value: AuthContextValue = {
        user,
        token,
        loading,
        loginUser,
        registerUser,
        logout,
    };

    return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
};

export function useAuth(): AuthContextValue {
    const ctx = useContext(AuthContext);
    if (!ctx) throw new Error('useAuth must be used within AuthProvider');
    return ctx;
}

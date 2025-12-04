// src/components/Layout/MainLayout.tsx
import React from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../../context/AuthContext';

export const MainLayout: React.FC<{ children: React.ReactNode }> = ({ children }) => {
    const { user, logout } = useAuth();

    return (
        <div className="app-root">
            <header className="app-header">
                <div className="left">
                    <Link to="/campaigns">RPG Tracker</Link>
                </div>
                <div className="right">
                    {user ? (
                        <>
                            <span>{user.displayName}</span>
                            <button onClick={logout}>Logout</button>
                        </>
                    ) : (
                        <>
                            <Link to="/login">Login</Link>
                            <Link to="/register">Register</Link>
                        </>
                    )}
                </div>
            </header>

            <main className="app-main">{children}</main>
        </div>
    );
};

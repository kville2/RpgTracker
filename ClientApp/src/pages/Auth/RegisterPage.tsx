// src/pages/Auth/RegisterPage.tsx
import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../../context/AuthContext';

export const RegisterPage: React.FC = () => {
    const { registerUser } = useAuth();
    const nav = useNavigate();

    const [email, setEmail] = useState('');
    const [displayName, setDisplayName] = useState('');
    const [password, setPassword] = useState('');
    const [error, setError] = useState<string | null>(null);
    const [loading, setLoading] = useState(false);

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setError(null);
        setLoading(true);
        try {
            await registerUser({ email, displayName, password });
            nav('/campaigns');
        } catch (err: any) {
            setError(err?.response?.data ?? 'Registration failed');
        } finally {
            setLoading(false);
        }
    };

    return (
        <div>
            <h1>Register</h1>
            {error && <div style={{ color: 'red' }}>{String(error)}</div>}
            <form onSubmit={handleSubmit}>
                <div>
                    <label>Email</label>
                    <input value={email} onChange={(e) => setEmail(e.target.value)} type="email" required />
                </div>
                <div>
                    <label>Display Name</label>
                    <input
                        value={displayName}
                        onChange={(e) => setDisplayName(e.target.value)}
                        required
                    />
                </div>
                <div>
                    <label>Password</label>
                    <input
                        value={password}
                        onChange={(e) => setPassword(e.target.value)}
                        type="password"
                        required
                    />
                </div>
                <button type="submit" disabled={loading}>
                    {loading ? '...' : 'Register'}
                </button>
            </form>
        </div>
    );
};

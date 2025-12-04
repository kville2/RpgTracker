// src/routes/AppRouter.tsx
import React from 'react';
import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { MainLayout } from '../components/Layout/MainLayout';
import { LoginPage } from '../pages/Auth/LoginPage';
import { RegisterPage } from '../pages/Auth/RegisterPage';
import { CampaignListPage } from '../pages/Campaigns/CampaignListPage';

const ProtectedRoute: React.FC<{ children: React.ReactNode }> = ({ children }) => {
    const { user, loading } = useAuth();
    if (loading) return <div>Loading...</div>;
    if (!user) return <Navigate to="/login" replace />;
    return <>{children}</>;
};

export const AppRouter: React.FC = () => (
    <BrowserRouter>
        <MainLayout>
            <Routes>
                <Route path="/login" element={<LoginPage />} />
                <Route path="/register" element={<RegisterPage />} />

                <Route
                    path="/campaigns"
                    element={
                        <ProtectedRoute>
                            <CampaignListPage />
                        </ProtectedRoute>
                    }
                />

                <Route path="/" element={<Navigate to="/campaigns" replace />} />
                <Route path="*" element={<Navigate to="/campaigns" replace />} />
            </Routes>
        </MainLayout>
    </BrowserRouter>
);

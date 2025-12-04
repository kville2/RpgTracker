// src/App.tsx
import React from 'react';
import { BrowserRouter, Routes, Route, Link } from 'react-router-dom';

const Home: React.FC = () => (
    <div>
        <h1>Home</h1>
        <p>This proves React Router is working.</p>
        <p>
            <Link to="/login">Go to Login</Link>
        </p>
    </div>
);

const Login: React.FC = () => (
    <div>
        <h1>Login (stub)</h1>
        <p>Later we will wire real login here.</p>
        <p>
            <Link to="/">Back home</Link>
        </p>
    </div>
);

const App: React.FC = () => {
    return (
        <BrowserRouter>
            <Routes>
                <Route path="/" element={<Home />} />
                <Route path="/login" element={<Login />} />
            </Routes>
        </BrowserRouter>
    );
};

export default App;

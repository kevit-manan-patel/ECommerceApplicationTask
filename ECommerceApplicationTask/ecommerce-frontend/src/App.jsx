import { useState } from "react";
import {
    BrowserRouter,
    Routes,
    Route,
    Navigate
} from "react-router-dom";
import { Toaster } from "react-hot-toast";

import Navbar from "./components/Navbar";
import Products from "./pages/Products";

import "./App.css";

function AppContent() {

    const [searchTerm, setSearchTerm] = useState("");

    return (
        <>
            <Navbar
                searchTerm={searchTerm}
                setSearchTerm={setSearchTerm}
            />
            <Routes>

                <Route
                    path="/"
                    element={
                        <Products searchTerm={searchTerm} />
                    }
                />

                <Route
                    path="/product"
                    element={
                        <Products searchTerm={searchTerm} />
                    }
                />

                <Route
                    path="*"
                    element={<Navigate to="/" replace />}
                />

            </Routes>
        </>
    );
}

function App() {
    return (
        <BrowserRouter>
            <AppContent />
            <Toaster position="top-right" />
        </BrowserRouter>
    );
}

export default App;

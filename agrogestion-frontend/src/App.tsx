import { BrowserRouter, Navigate, Route, Routes } from "react-router-dom";
import { AuthProvider } from "./auth/AuthContext";
import ProtectedRoute from "./components/ProtectedRoute";
import Layout from "./components/Layout";
import LoginPage from "./pages/LoginPage";
import RegisterPage from "./pages/RegisterPage";
import DashboardPage from "./pages/DashboardPage";
import CultivosPage from "./pages/CultivosPage";
import ParcelasPage from "./pages/ParcelasPage";
import SiembrasPage from "./pages/SiembrasPage";
import RiegosPage from "./pages/RiegosPage";
import CosechasPage from "./pages/CosechasPage";
import ProductosCosechaPage from "./pages/ProductosCosechaPage";
import VentasPage from "./pages/VentasPage";
import ReportesPage from "./pages/ReportesPage";
import UsuariosPage from "./pages/UsuariosPage";
import CatalogosPage from "./pages/CatalogosPage";

function App() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <Routes>
          <Route path="/login" element={<LoginPage />} />
          <Route path="/register" element={<RegisterPage />} />

          <Route
            element={
              <ProtectedRoute>
                <Layout />
              </ProtectedRoute>
            }
          >
            <Route path="/dashboard" element={<DashboardPage />} />
            <Route path="/cultivos" element={<CultivosPage />} />
            <Route path="/parcelas" element={<ParcelasPage />} />
            <Route path="/siembras" element={<SiembrasPage />} />
            <Route path="/riegos" element={<RiegosPage />} />
            <Route path="/cosechas" element={<CosechasPage />} />
            <Route path="/productos-cosecha" element={<ProductosCosechaPage />} />
            <Route path="/ventas" element={<VentasPage />} />
            <Route path="/reportes" element={<ReportesPage />} />
            <Route path="/usuarios" element={<UsuariosPage />} />
            <Route path="/catalogos" element={<CatalogosPage />} />
          </Route>

          <Route path="/" element={<Navigate to="/login" replace />} />
          <Route path="*" element={<Navigate to="/login" replace />} />
        </Routes>
      </BrowserRouter>
    </AuthProvider>
  );
}

export default App;
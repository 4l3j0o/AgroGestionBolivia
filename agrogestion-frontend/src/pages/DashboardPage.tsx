import { useEffect, useState } from "react";
import axiosClient from "../api/axiosClient";
import { useAuth } from "../auth/AuthContext";

type Dashboard = {
  totalParcelas: number;
  totalCultivos: number;
  siembrasActivas: number;
  totalCosechas: number;
  totalVentas: number;
  ingresosTotales: number;
  productosConStock: number;
};

export default function DashboardPage() {
  const { user, logout } = useAuth();
  const [dashboard, setDashboard] = useState<Dashboard | null>(null);

  useEffect(() => {
    axiosClient
      .get("/Reportes/dashboard")
      .then((res) => setDashboard(res.data))
      .catch((err) => console.error(err));
  }, []);

  return (
    <div className="page">
      <div className="topbar">
        <div>
          <h1>Dashboard</h1>
          <p>Bienvenido, {user?.nombre}</p>
        </div>

        <button className="logout-button" onClick={logout}>
          Cerrar sesión
        </button>
      </div>

      <div className="cards-grid">
        <div className="card">
          <h3>Parcelas</h3>
          <span>{dashboard?.totalParcelas ?? 0}</span>
        </div>

        <div className="card">
          <h3>Cultivos</h3>
          <span>{dashboard?.totalCultivos ?? 0}</span>
        </div>

        <div className="card">
          <h3>Siembras activas</h3>
          <span>{dashboard?.siembrasActivas ?? 0}</span>
        </div>

        <div className="card">
          <h3>Cosechas</h3>
          <span>{dashboard?.totalCosechas ?? 0}</span>
        </div>

        <div className="card">
          <h3>Ventas</h3>
          <span>{dashboard?.totalVentas ?? 0}</span>
        </div>

        <div className="card">
          <h3>Ingresos</h3>
          <span>Bs {dashboard?.ingresosTotales ?? 0}</span>
        </div>

        <div className="card">
          <h3>Productos con stock</h3>
          <span>{dashboard?.productosConStock ?? 0}</span>
        </div>
      </div>
    </div>
  );
}
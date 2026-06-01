import { Outlet } from "react-router-dom";
import Sidebar from "./Sidebar";
import { useAuth } from "../auth/AuthContext";

export default function Layout() {
  const { user, logout } = useAuth();

  return (
    <div className="app-layout">
      <Sidebar />

      <main className="main-content">
        <header className="main-header">
          <div>
            <h1>Sistema AgroGestión</h1>
            <p>
              Usuario: {user?.nombre} | Rol: {user?.rol}
            </p>
          </div>

          <button className="logout-small" onClick={logout}>
            Cerrar sesión
          </button>
        </header>

        <section className="content-area">
          <Outlet />
        </section>
      </main>
    </div>
  );
}
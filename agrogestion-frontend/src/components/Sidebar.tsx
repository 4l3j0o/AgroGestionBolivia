import { NavLink } from "react-router-dom";

const menuItems = [
  { path: "/dashboard", label: "Dashboard" },
  { path: "/cultivos", label: "Cultivos" },
  { path: "/parcelas", label: "Parcelas" },
  { path: "/siembras", label: "Siembras" },
  { path: "/riegos", label: "Riegos" },
  { path: "/cosechas", label: "Cosechas" },
  { path: "/productos-cosecha", label: "Productos Cosecha" },
  { path: "/ventas", label: "Ventas" },
  { path: "/reportes", label: "Reportes" },
  { path: "/usuarios", label: "Usuarios" },
  { path: "/catalogos", label: "Catálogos" },
];

export default function Sidebar() {
  return (
    <aside className="sidebar">
      <div className="sidebar-logo">
        <h2>AgroGestión</h2>
        <p>Bolivia</p>
      </div>

      <nav className="sidebar-menu">
        {menuItems.map((item) => (
          <NavLink
            key={item.path}
            to={item.path}
            className={({ isActive }) =>
              isActive ? "sidebar-link active" : "sidebar-link"
            }
          >
            {item.label}
          </NavLink>
        ))}
      </nav>
    </aside>
  );
}
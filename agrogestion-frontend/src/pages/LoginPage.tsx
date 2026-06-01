import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { useAuth } from "../auth/AuthContext";
import loginBg from "../assets/fondito.png";

export default function LoginPage() {
  const navigate = useNavigate();
  const { login } = useAuth();

  const [correo, setCorreo] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError("");
    setLoading(true);

    try {
      await login(correo, password);
      navigate("/dashboard");
    } catch {
      setError("Correo o contraseña incorrectos.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div
      className="login-background"
      style={{
        backgroundImage: `linear-gradient(rgba(8, 30, 16, 0.65), rgba(8, 30, 16, 0.65)), url(${loginBg})`,
      }}
    >
      <div className="login-overlay-content">
        <div className="login-info-panel">
          <span className="module-badge">Sistema Agrícola</span>
          <h1>AgroGestión Bolivia</h1>
          <p>
            Controla tus cultivos, parcelas, siembras, riegos, cosechas,
            inventario y ventas desde una sola plataforma.
          </p>

          <div className="login-feature-list">
            <div className="login-feature-item">✔ Gestión de parcelas</div>
            <div className="login-feature-item">✔ Seguimiento de siembras</div>
            <div className="login-feature-item">✔ Registro de cosechas</div>
            <div className="login-feature-item">✔ Control de stock y ventas</div>
            <div className="login-feature-item">✔ Reportes e historial</div>
          </div>
        </div>

        <div className="login-card modern-login-card">
          <h2>Iniciar sesión</h2>
          <p>Ingrese sus credenciales para acceder al sistema.</p>

          <form onSubmit={handleSubmit}>
            <label>Correo electrónico</label>
            <input
              type="email"
              value={correo}
              onChange={(e) => setCorreo(e.target.value)}
              placeholder="admin@agrogestion.com"
              required
            />

            <label>Contraseña</label>
            <input
              type="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              placeholder="********"
              required
            />

            {error && <div className="error-message">{error}</div>}

            <button type="submit" disabled={loading}>
              {loading ? "Ingresando..." : "Iniciar sesión"}
            </button>
          </form>

          <p style={{ marginTop: "16px", textAlign: "center" }}>
            ¿No tienes cuenta? <Link to="/register">Regístrate</Link>
          </p>
        </div>
      </div>
    </div>
  );
}
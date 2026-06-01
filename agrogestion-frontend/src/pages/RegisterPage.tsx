import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { useAuth } from "../auth/AuthContext";
import loginBg from "../assets/fondito.png";

export default function RegisterPage() {
  const navigate = useNavigate();
  const { register } = useAuth();

  const [nombre, setNombre] = useState("");
  const [correo, setCorreo] = useState("");
  const [password, setPassword] = useState("");
  const [rolId, setRolId] = useState(1);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError("");
    setLoading(true);

    try {
      await register({
        nombre,
        correo,
        password,
        rolId,
      });

      navigate("/dashboard");
    } catch (error: any) {
      const mensaje =
        error?.response?.data?.mensaje ||
        "No se pudo registrar el usuario.";
      setError(mensaje);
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
            Crea tu cuenta para administrar cultivos, parcelas, siembras,
            riegos, cosechas, ventas y reportes desde una sola plataforma.
          </p>

          <div className="login-feature-list">
            <div className="login-feature-item">✔ Registro de usuarios</div>
            <div className="login-feature-item">✔ Acceso rápido al sistema</div>
            <div className="login-feature-item">✔ Control de parcelas y cultivos</div>
            <div className="login-feature-item">✔ Gestión agrícola integral</div>
            <div className="login-feature-item">✔ Panel administrativo</div>
          </div>
        </div>

        <div className="login-card modern-login-card">
          <h2>Crear cuenta</h2>
          <p>Completa tus datos para registrarte en el sistema.</p>

          <form onSubmit={handleSubmit}>
            <label>Nombre completo</label>
            <input
              type="text"
              value={nombre}
              onChange={(e) => setNombre(e.target.value)}
              placeholder="Tu nombre"
              required
            />

            <label>Correo electrónico</label>
            <input
              type="email"
              value={correo}
              onChange={(e) => setCorreo(e.target.value)}
              placeholder="correo@ejemplo.com"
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

            <label>Rol</label>
            <select
              value={rolId}
              onChange={(e) => setRolId(Number(e.target.value))}
              required
            >
              <option value={1}>Administrador</option>
              <option value={2}>Técnico Agrícola</option>
              <option value={3}>Agricultor</option>
            </select>

            {error && <div className="error-message">{error}</div>}

            <button type="submit" disabled={loading}>
              {loading ? "Registrando..." : "Crear cuenta"}
            </button>
          </form>

          <p style={{ marginTop: "16px", textAlign: "center" }}>
            ¿Ya tienes cuenta? <Link to="/login">Inicia sesión</Link>
          </p>
        </div>
      </div>
    </div>
  );
}
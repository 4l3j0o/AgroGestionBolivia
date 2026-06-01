import { useEffect, useMemo, useState } from "react";
import axios from "axios";
import axiosClient from "../api/axiosClient";

type Usuario = {
  id: string;
  nombre: string;
  correo: string;
  rolId: number;
  rolNombre: string;
  createdAt: string;
};

type Rol = {
  id: number;
  nombre: string;
};

type UsuarioForm = {
  nombre: string;
  correo: string;
  rolId: string;
};

const initialForm: UsuarioForm = {
  nombre: "",
  correo: "",
  rolId: "",
};

function getErrorMessage(error: unknown) {
  if (axios.isAxiosError(error)) {
    if (error.response?.status === 403) {
      return "No tienes permiso para acceder a este módulo. Solo Administrador.";
    }

    const data = error.response?.data as { mensaje?: string } | undefined;
    return data?.mensaje || "Ocurrió un error al procesar la solicitud.";
  }

  return "Ocurrió un error inesperado.";
}

export default function UsuariosPage() {
  const [usuarios, setUsuarios] = useState<Usuario[]>([]);
  const [roles, setRoles] = useState<Rol[]>([]);

  const [form, setForm] = useState<UsuarioForm>(initialForm);
  const [editingId, setEditingId] = useState<string | null>(null);
  const [search, setSearch] = useState("");

  const [loading, setLoading] = useState(false);
  const [saving, setSaving] = useState(false);

  const [success, setSuccess] = useState("");
  const [error, setError] = useState("");

  const filteredUsuarios = useMemo(() => {
    const value = search.toLowerCase().trim();

    if (!value) return usuarios;

    return usuarios.filter(
      (usuario) =>
        usuario.nombre.toLowerCase().includes(value) ||
        usuario.correo.toLowerCase().includes(value) ||
        usuario.rolNombre.toLowerCase().includes(value)
    );
  }, [usuarios, search]);

  const loadData = async () => {
    try {
      setLoading(true);
      setError("");

      const [usuariosRes, rolesRes] = await Promise.all([
        axiosClient.get<Usuario[]>("/Usuarios"),
        axiosClient.get<Rol[]>("/Catalogos/roles"),
      ]);

      setUsuarios(usuariosRes.data);
      setRoles(rolesRes.data);
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, []);

  const resetForm = () => {
    setForm(initialForm);
    setEditingId(null);
  };

  const handleChange = (
    e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>
  ) => {
    const { name, value } = e.target;

    setForm((prev) => ({
      ...prev,
      [name]: value,
    }));
  };

  const validateForm = () => {
    if (!form.nombre.trim()) {
      setError("El nombre del usuario es obligatorio.");
      return false;
    }

    if (!form.correo.trim()) {
      setError("El correo del usuario es obligatorio.");
      return false;
    }

    if (!form.rolId) {
      setError("Debe seleccionar un rol.");
      return false;
    }

    return true;
  };

  const handleEdit = (usuario: Usuario) => {
    setEditingId(usuario.id);

    setForm({
      nombre: usuario.nombre,
      correo: usuario.correo,
      rolId: String(usuario.rolId),
    });

    setSuccess("");
    setError("");
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    setError("");
    setSuccess("");

    if (!validateForm()) return;

    if (!editingId) {
      setError("Seleccione un usuario para editar.");
      return;
    }

    try {
      setSaving(true);

      await axiosClient.put(`/Usuarios/${editingId}`, {
        nombre: form.nombre.trim(),
        correo: form.correo.trim(),
        rolId: Number(form.rolId),
      });

      setSuccess("Usuario actualizado correctamente.");
      resetForm();
      await loadData();
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  const handleDelete = async (id: string) => {
    const confirmDelete = window.confirm(
      "¿Estás seguro de eliminar este usuario?"
    );

    if (!confirmDelete) return;

    try {
      setError("");
      setSuccess("");

      await axiosClient.delete(`/Usuarios/${id}`);

      setSuccess("Usuario eliminado correctamente.");
      await loadData();
    } catch (err) {
      setError(getErrorMessage(err));
    }
  };

  return (
    <div className="module-page">
      <div className="module-header">
        <div>
          <span className="module-badge">Módulo administrativo</span>
          <h2>Gestión de Usuarios</h2>
          <p>
            Consulta, busca, actualiza roles y administra los usuarios del
            sistema.
          </p>
        </div>

        <div className="module-counter">
          <strong>{usuarios.length}</strong>
          <span>usuarios registrados</span>
        </div>
      </div>

      {(success || error) && (
        <div className={success ? "alert success" : "alert error"}>
          {success || error}
        </div>
      )}

      <div className="module-grid">
        <section className="form-card">
          <h3>{editingId ? "Editar usuario" : "Seleccione un usuario"}</h3>
          <p>
            Desde esta sección el administrador puede modificar nombre, correo y
            rol del usuario.
          </p>

          <form onSubmit={handleSubmit}>
            <label>Nombre</label>
            <input
              name="nombre"
              value={form.nombre}
              onChange={handleChange}
              placeholder="Nombre del usuario"
            />

            <label>Correo</label>
            <input
              name="correo"
              type="email"
              value={form.correo}
              onChange={handleChange}
              placeholder="correo@ejemplo.com"
            />

            <label>Rol</label>
            <select name="rolId" value={form.rolId} onChange={handleChange}>
              <option value="">Seleccione un rol</option>
              {roles.map((rol) => (
                <option key={rol.id} value={rol.id}>
                  {rol.nombre}
                </option>
              ))}
            </select>

            <div className="form-actions">
              <button type="submit" disabled={saving || !editingId}>
                {saving ? "Guardando..." : "Actualizar usuario"}
              </button>

              {editingId && (
                <button
                  type="button"
                  className="secondary-button"
                  onClick={resetForm}
                >
                  Cancelar edición
                </button>
              )}
            </div>
          </form>
        </section>

        <section className="table-card">
          <div className="table-header">
            <div>
              <h3>Listado de usuarios</h3>
              <p>Consulta usuarios registrados y sus roles asignados.</p>
            </div>

            <input
              className="search-input"
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              placeholder="Buscar usuario..."
            />
          </div>

          {loading ? (
            <div className="empty-state">Cargando usuarios...</div>
          ) : filteredUsuarios.length === 0 ? (
            <div className="empty-state">
              No se encontraron usuarios registrados.
            </div>
          ) : (
            <div className="table-wrapper">
              <table className="data-table">
                <thead>
                  <tr>
                    <th>Nombre</th>
                    <th>Correo</th>
                    <th>Rol</th>
                    <th>Fecha registro</th>
                    <th>Acciones</th>
                  </tr>
                </thead>

                <tbody>
                  {filteredUsuarios.map((usuario) => (
                    <tr key={usuario.id}>
                      <td>
                        <strong>{usuario.nombre}</strong>
                      </td>
                      <td>{usuario.correo}</td>
                      <td>
                        <span className="status-badge active">
                          {usuario.rolNombre}
                        </span>
                      </td>
                      <td>
                        {new Date(usuario.createdAt).toLocaleDateString()}
                      </td>
                      <td>
                        <div className="table-actions">
                          <button
                            className="edit-button"
                            onClick={() => handleEdit(usuario)}
                          >
                            Editar
                          </button>

                          <button
                            className="delete-button"
                            onClick={() => handleDelete(usuario.id)}
                          >
                            Eliminar
                          </button>
                        </div>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </section>
      </div>
    </div>
  );
}
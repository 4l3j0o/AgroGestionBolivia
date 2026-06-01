import { useEffect, useMemo, useState } from "react";
import axios from "axios";
import axiosClient from "../api/axiosClient";

type Cultivo = {
  id: string;
  nombre: string;
  descripcion: string | null;
  diasEstimadosCosecha: number;
  createdAt: string;
};

type CultivoForm = {
  nombre: string;
  descripcion: string;
  diasEstimadosCosecha: string;
};

const initialForm: CultivoForm = {
  nombre: "",
  descripcion: "",
  diasEstimadosCosecha: "",
};

function getErrorMessage(error: unknown) {
  if (axios.isAxiosError(error)) {
    const data = error.response?.data as { mensaje?: string } | undefined;
    return data?.mensaje || "Ocurrió un error al procesar la solicitud.";
  }

  return "Ocurrió un error inesperado.";
}

export default function CultivosPage() {
  const [cultivos, setCultivos] = useState<Cultivo[]>([]);
  const [form, setForm] = useState<CultivoForm>(initialForm);
  const [editingId, setEditingId] = useState<string | null>(null);
  const [search, setSearch] = useState("");
  const [loading, setLoading] = useState(false);
  const [saving, setSaving] = useState(false);

  const [success, setSuccess] = useState("");
  const [error, setError] = useState("");

  const filteredCultivos = useMemo(() => {
    const value = search.toLowerCase().trim();

    if (!value) return cultivos;

    return cultivos.filter(
      (cultivo) =>
        cultivo.nombre.toLowerCase().includes(value) ||
        cultivo.descripcion?.toLowerCase().includes(value)
    );
  }, [cultivos, search]);

  const loadCultivos = async () => {
    try {
      setLoading(true);
      setError("");

      const response = await axiosClient.get<Cultivo[]>("/Cultivos");
      setCultivos(response.data);
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadCultivos();
  }, []);

  const resetForm = () => {
    setForm(initialForm);
    setEditingId(null);
  };

  const handleChange = (
    e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>
  ) => {
    const { name, value } = e.target;

    setForm((prev) => ({
      ...prev,
      [name]: value,
    }));
  };

  const validateForm = () => {
    if (!form.nombre.trim()) {
      setError("El nombre del cultivo es obligatorio.");
      return false;
    }

    const dias = Number(form.diasEstimadosCosecha);

    if (!dias || dias <= 0) {
      setError("Los días estimados de cosecha deben ser mayores a cero.");
      return false;
    }

    return true;
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    setError("");
    setSuccess("");

    if (!validateForm()) return;

    const payload = {
      nombre: form.nombre.trim(),
      descripcion: form.descripcion.trim() || null,
      diasEstimadosCosecha: Number(form.diasEstimadosCosecha),
    };

    try {
      setSaving(true);

      if (editingId) {
        await axiosClient.put(`/Cultivos/${editingId}`, payload);
        setSuccess("Cultivo actualizado correctamente.");
      } else {
        await axiosClient.post("/Cultivos", payload);
        setSuccess("Cultivo registrado correctamente.");
      }

      resetForm();
      await loadCultivos();
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  const handleEdit = (cultivo: Cultivo) => {
    setEditingId(cultivo.id);
    setForm({
      nombre: cultivo.nombre,
      descripcion: cultivo.descripcion || "",
      diasEstimadosCosecha: String(cultivo.diasEstimadosCosecha),
    });

    setError("");
    setSuccess("");
  };

  const handleDelete = async (id: string) => {
    const confirmDelete = window.confirm(
      "¿Estás seguro de eliminar este cultivo?"
    );

    if (!confirmDelete) return;

    try {
      setError("");
      setSuccess("");

      await axiosClient.delete(`/Cultivos/${id}`);

      setSuccess("Cultivo eliminado correctamente.");
      await loadCultivos();
    } catch (err) {
      setError(getErrorMessage(err));
    }
  };

  return (
    <div className="module-page">
      <div className="module-header">
        <div>
          <span className="module-badge">Módulo de producción</span>
          <h2>Gestión de Cultivos</h2>
          <p>
            Administra los tipos de cultivo, su descripción y los días estimados
            para cosecha.
          </p>
        </div>

        <div className="module-counter">
          <strong>{cultivos.length}</strong>
          <span>cultivos registrados</span>
        </div>
      </div>

      {(success || error) && (
        <div className={success ? "alert success" : "alert error"}>
          {success || error}
        </div>
      )}

      <div className="module-grid">
        <section className="form-card">
          <h3>{editingId ? "Editar cultivo" : "Registrar nuevo cultivo"}</h3>
          <p>
            Complete los datos del cultivo para utilizarlo posteriormente en las
            siembras.
          </p>

          <form onSubmit={handleSubmit}>
            <label>Nombre del cultivo</label>
            <input
              name="nombre"
              value={form.nombre}
              onChange={handleChange}
              placeholder="Ejemplo: Papa"
            />

            <label>Descripción</label>
            <textarea
              name="descripcion"
              value={form.descripcion}
              onChange={handleChange}
              placeholder="Descripción breve del cultivo"
              rows={4}
            />

            <label>Días estimados de cosecha</label>
            <input
              name="diasEstimadosCosecha"
              type="number"
              min="1"
              value={form.diasEstimadosCosecha}
              onChange={handleChange}
              placeholder="Ejemplo: 120"
            />

            <div className="form-actions">
              <button type="submit" disabled={saving}>
                {saving
                  ? "Guardando..."
                  : editingId
                  ? "Actualizar cultivo"
                  : "Registrar cultivo"}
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
              <h3>Listado de cultivos</h3>
              <p>Consulta, edita o elimina los cultivos registrados.</p>
            </div>

            <input
              className="search-input"
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              placeholder="Buscar cultivo..."
            />
          </div>

          {loading ? (
            <div className="empty-state">Cargando cultivos...</div>
          ) : filteredCultivos.length === 0 ? (
            <div className="empty-state">
              No se encontraron cultivos registrados.
            </div>
          ) : (
            <div className="table-wrapper">
              <table className="data-table">
                <thead>
                  <tr>
                    <th>Nombre</th>
                    <th>Descripción</th>
                    <th>Días cosecha</th>
                    <th>Fecha registro</th>
                    <th>Acciones</th>
                  </tr>
                </thead>

                <tbody>
                  {filteredCultivos.map((cultivo) => (
                    <tr key={cultivo.id}>
                      <td>
                        <strong>{cultivo.nombre}</strong>
                      </td>
                      <td>{cultivo.descripcion || "Sin descripción"}</td>
                      <td>{cultivo.diasEstimadosCosecha} días</td>
                      <td>
                        {new Date(cultivo.createdAt).toLocaleDateString()}
                      </td>
                      <td>
                        <div className="table-actions">
                          <button
                            className="edit-button"
                            onClick={() => handleEdit(cultivo)}
                          >
                            Editar
                          </button>

                          <button
                            className="delete-button"
                            onClick={() => handleDelete(cultivo.id)}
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
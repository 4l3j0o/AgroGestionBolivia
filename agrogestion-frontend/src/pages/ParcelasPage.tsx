import { useEffect, useMemo, useState } from "react";
import axios from "axios";
import axiosClient from "../api/axiosClient";

type Parcela = {
  id: string;
  usuarioId: string;
  usuarioNombre: string;
  nombre: string;
  superficieHa: number;
  ubicacion: string;
  estado: string;
  createdAt: string;
};

type ParcelaForm = {
  nombre: string;
  superficieHa: string;
  ubicacion: string;
};

const initialForm: ParcelaForm = {
  nombre: "",
  superficieHa: "",
  ubicacion: "",
};

function getErrorMessage(error: unknown) {
  if (axios.isAxiosError(error)) {
    const data = error.response?.data as { mensaje?: string } | undefined;
    return data?.mensaje || "Ocurrió un error al procesar la solicitud.";
  }

  return "Ocurrió un error inesperado.";
}

export default function ParcelasPage() {
  const [parcelas, setParcelas] = useState<Parcela[]>([]);
  const [form, setForm] = useState<ParcelaForm>(initialForm);
  const [editingId, setEditingId] = useState<string | null>(null);
  const [search, setSearch] = useState("");

  const [loading, setLoading] = useState(false);
  const [saving, setSaving] = useState(false);

  const [success, setSuccess] = useState("");
  const [error, setError] = useState("");

  const filteredParcelas = useMemo(() => {
    const value = search.toLowerCase().trim();

    if (!value) return parcelas;

    return parcelas.filter(
      (parcela) =>
        parcela.nombre.toLowerCase().includes(value) ||
        parcela.ubicacion.toLowerCase().includes(value) ||
        parcela.estado.toLowerCase().includes(value)
    );
  }, [parcelas, search]);

  const loadParcelas = async () => {
    try {
      setLoading(true);
      setError("");

      const response = await axiosClient.get<Parcela[]>("/Parcelas");
      setParcelas(response.data);
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadParcelas();
  }, []);

  const resetForm = () => {
    setForm(initialForm);
    setEditingId(null);
  };

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;

    setForm((prev) => ({
      ...prev,
      [name]: value,
    }));
  };

  const validateForm = () => {
    if (!form.nombre.trim()) {
      setError("El nombre de la parcela es obligatorio.");
      return false;
    }

    if (!form.ubicacion.trim()) {
      setError("La ubicación de la parcela es obligatoria.");
      return false;
    }

    const superficie = Number(form.superficieHa);

    if (!superficie || superficie <= 0) {
      setError("La superficie debe ser mayor a cero.");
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
      superficieHa: Number(form.superficieHa),
      ubicacion: form.ubicacion.trim(),
    };

    try {
      setSaving(true);

      if (editingId) {
        await axiosClient.put(`/Parcelas/${editingId}`, payload);
        setSuccess("Parcela actualizada correctamente.");
      } else {
        await axiosClient.post("/Parcelas", payload);
        setSuccess("Parcela registrada correctamente.");
      }

      resetForm();
      await loadParcelas();
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  const handleEdit = (parcela: Parcela) => {
    setEditingId(parcela.id);

    setForm({
      nombre: parcela.nombre,
      superficieHa: String(parcela.superficieHa),
      ubicacion: parcela.ubicacion,
    });

    setError("");
    setSuccess("");
  };

  const handleDelete = async (id: string) => {
    const confirmDelete = window.confirm(
      "¿Estás seguro de eliminar esta parcela?"
    );

    if (!confirmDelete) return;

    try {
      setError("");
      setSuccess("");

      await axiosClient.delete(`/Parcelas/${id}`);

      setSuccess("Parcela eliminada correctamente.");
      await loadParcelas();
    } catch (err) {
      setError(getErrorMessage(err));
    }
  };

  return (
    <div className="module-page">
      <div className="module-header">
        <div>
          <span className="module-badge">Módulo territorial</span>
          <h2>Gestión de Parcelas</h2>
          <p>
            Registra, consulta y administra los terrenos productivos del sistema.
          </p>
        </div>

        <div className="module-counter">
          <strong>{parcelas.length}</strong>
          <span>parcelas registradas</span>
        </div>
      </div>

      {(success || error) && (
        <div className={success ? "alert success" : "alert error"}>
          {success || error}
        </div>
      )}

      <div className="module-grid">
        <section className="form-card">
          <h3>{editingId ? "Editar parcela" : "Registrar nueva parcela"}</h3>
          <p>
            Complete los datos de la parcela para poder asociarla posteriormente
            a una siembra.
          </p>

          <form onSubmit={handleSubmit}>
            <label>Nombre de la parcela</label>
            <input
              name="nombre"
              value={form.nombre}
              onChange={handleChange}
              placeholder="Ejemplo: Parcela Norte"
            />

            <label>Superficie en hectáreas</label>
            <input
              name="superficieHa"
              type="number"
              step="0.01"
              min="0"
              value={form.superficieHa}
              onChange={handleChange}
              placeholder="Ejemplo: 2.5"
            />

            <label>Ubicación</label>
            <input
              name="ubicacion"
              value={form.ubicacion}
              onChange={handleChange}
              placeholder="Ejemplo: Comunidad San Miguel"
            />

            <div className="form-actions">
              <button type="submit" disabled={saving}>
                {saving
                  ? "Guardando..."
                  : editingId
                  ? "Actualizar parcela"
                  : "Registrar parcela"}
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
              <h3>Listado de parcelas</h3>
              <p>Consulta el estado, ubicación y superficie de cada parcela.</p>
            </div>

            <input
              className="search-input"
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              placeholder="Buscar parcela..."
            />
          </div>

          {loading ? (
            <div className="empty-state">Cargando parcelas...</div>
          ) : filteredParcelas.length === 0 ? (
            <div className="empty-state">
              No se encontraron parcelas registradas.
            </div>
          ) : (
            <div className="table-wrapper">
              <table className="data-table">
                <thead>
                  <tr>
                    <th>Nombre</th>
                    <th>Ubicación</th>
                    <th>Superficie</th>
                    <th>Estado</th>
                    <th>Responsable</th>
                    <th>Fecha registro</th>
                    <th>Acciones</th>
                  </tr>
                </thead>

                <tbody>
                  {filteredParcelas.map((parcela) => (
                    <tr key={parcela.id}>
                      <td>
                        <strong>{parcela.nombre}</strong>
                      </td>
                      <td>{parcela.ubicacion}</td>
                      <td>{parcela.superficieHa} ha</td>
                      <td>
                        <span
                          className={
                            parcela.estado === "Disponible"
                              ? "status-badge available"
                              : "status-badge occupied"
                          }
                        >
                          {parcela.estado}
                        </span>
                      </td>
                      <td>{parcela.usuarioNombre || "Sin responsable"}</td>
                      <td>
                        {new Date(parcela.createdAt).toLocaleDateString()}
                      </td>
                      <td>
                        <div className="table-actions">
                          <button
                            className="edit-button"
                            onClick={() => handleEdit(parcela)}
                          >
                            Editar
                          </button>

                          <button
                            className="delete-button"
                            onClick={() => handleDelete(parcela.id)}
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
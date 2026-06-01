import { useEffect, useMemo, useState } from "react";
import axios from "axios";
import axiosClient from "../api/axiosClient";

type Cultivo = {
  id: string;
  nombre: string;
  diasEstimadosCosecha: number;
};

type Parcela = {
  id: string;
  nombre: string;
  estado: string;
};

type Siembra = {
  id: string;
  parcelaId: string;
  parcelaNombre: string;
  cultivoId: string;
  cultivoNombre: string;
  usuarioId: string;
  usuarioNombre: string;
  fechaInicio: string;
  fechaEstimadaCosecha: string;
  estadoId: number;
  estadoNombre: string;
  motivoCancelacion: string | null;
  createdAt: string;
};

type SiembraForm = {
  parcelaId: string;
  cultivoId: string;
  fechaInicio: string;
};

const initialForm: SiembraForm = {
  parcelaId: "",
  cultivoId: "",
  fechaInicio: "",
};

function getErrorMessage(error: unknown) {
  if (axios.isAxiosError(error)) {
    const data = error.response?.data as { mensaje?: string } | undefined;
    return data?.mensaje || "Ocurrió un error al procesar la solicitud.";
  }

  return "Ocurrió un error inesperado.";
}

export default function SiembrasPage() {
  const [siembras, setSiembras] = useState<Siembra[]>([]);
  const [cultivos, setCultivos] = useState<Cultivo[]>([]);
  const [parcelas, setParcelas] = useState<Parcela[]>([]);

  const [form, setForm] = useState<SiembraForm>(initialForm);
  const [editingId, setEditingId] = useState<string | null>(null);
  const [search, setSearch] = useState("");

  const [loading, setLoading] = useState(false);
  const [saving, setSaving] = useState(false);

  const [success, setSuccess] = useState("");
  const [error, setError] = useState("");

  const filteredSiembras = useMemo(() => {
    const value = search.toLowerCase().trim();

    if (!value) return siembras;

    return siembras.filter(
      (siembra) =>
        siembra.parcelaNombre.toLowerCase().includes(value) ||
        siembra.cultivoNombre.toLowerCase().includes(value) ||
        siembra.estadoNombre.toLowerCase().includes(value)
    );
  }, [siembras, search]);

  const loadData = async () => {
    try {
      setLoading(true);
      setError("");

      const [siembrasRes, cultivosRes, parcelasRes] = await Promise.all([
        axiosClient.get<Siembra[]>("/Siembras"),
        axiosClient.get<Cultivo[]>("/Cultivos"),
        axiosClient.get<Parcela[]>("/Parcelas"),
      ]);

      setSiembras(siembrasRes.data);
      setCultivos(cultivosRes.data);
      setParcelas(parcelasRes.data);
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
    if (!form.parcelaId) {
      setError("Debe seleccionar una parcela.");
      return false;
    }

    if (!form.cultivoId) {
      setError("Debe seleccionar un cultivo.");
      return false;
    }

    if (!form.fechaInicio) {
      setError("Debe seleccionar la fecha de inicio.");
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
      parcelaId: form.parcelaId,
      cultivoId: form.cultivoId,
      fechaInicio: form.fechaInicio,
    };

    try {
      setSaving(true);

      if (editingId) {
        await axiosClient.put(`/Siembras/${editingId}`, payload);
        setSuccess("Siembra actualizada correctamente.");
      } else {
        await axiosClient.post("/Siembras", payload);
        setSuccess("Siembra registrada correctamente.");
      }

      resetForm();
      await loadData();
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  const handleEdit = (siembra: Siembra) => {
    if (siembra.estadoId !== 1) {
      setError("Solo se pueden editar siembras activas.");
      return;
    }

    setEditingId(siembra.id);

    setForm({
      parcelaId: siembra.parcelaId,
      cultivoId: siembra.cultivoId,
      fechaInicio: siembra.fechaInicio,
    });

    setSuccess("");
    setError("");
  };

  const handleCancel = async (id: string) => {
    const motivo = window.prompt("Ingrese el motivo de cancelación:");

    if (motivo === null) return;

    try {
      setError("");
      setSuccess("");

      await axiosClient.put(`/Siembras/${id}/cancelar`, {
        motivoCancelacion: motivo,
      });

      setSuccess("Siembra cancelada correctamente.");
      await loadData();
    } catch (err) {
      setError(getErrorMessage(err));
    }
  };

  const handleDelete = async (id: string) => {
    const confirmDelete = window.confirm(
      "¿Estás seguro de eliminar esta siembra?"
    );

    if (!confirmDelete) return;

    try {
      setError("");
      setSuccess("");

      await axiosClient.delete(`/Siembras/${id}`);

      setSuccess("Siembra eliminada correctamente.");
      await loadData();
    } catch (err) {
      setError(getErrorMessage(err));
    }
  };

  const getEstadoClass = (estado: string) => {
    const normalized = estado.toLowerCase();

    if (normalized.includes("activa")) return "status-badge active";
    if (normalized.includes("cosechada")) return "status-badge available";
    if (normalized.includes("cancelada")) return "status-badge cancelled";

    return "status-badge occupied";
  };

  return (
    <div className="module-page">
      <div className="module-header">
        <div>
          <span className="module-badge">Módulo productivo</span>
          <h2>Gestión de Siembras</h2>
          <p>
            Registra el inicio del ciclo productivo y calcula automáticamente la
            fecha estimada de cosecha.
          </p>
        </div>

        <div className="module-counter">
          <strong>{siembras.length}</strong>
          <span>siembras registradas</span>
        </div>
      </div>

      {(success || error) && (
        <div className={success ? "alert success" : "alert error"}>
          {success || error}
        </div>
      )}

      <div className="module-grid">
        <section className="form-card">
          <h3>{editingId ? "Editar siembra" : "Registrar nueva siembra"}</h3>
          <p>
            Seleccione una parcela disponible, el cultivo y la fecha de inicio.
          </p>

          <form onSubmit={handleSubmit}>
            <label>Parcela</label>
            <select
              name="parcelaId"
              value={form.parcelaId}
              onChange={handleChange}
            >
              <option value="">Seleccione una parcela</option>
              {parcelas.map((parcela) => (
                <option key={parcela.id} value={parcela.id}>
                  {parcela.nombre} - {parcela.estado}
                </option>
              ))}
            </select>

            <label>Cultivo</label>
            <select
              name="cultivoId"
              value={form.cultivoId}
              onChange={handleChange}
            >
              <option value="">Seleccione un cultivo</option>
              {cultivos.map((cultivo) => (
                <option key={cultivo.id} value={cultivo.id}>
                  {cultivo.nombre} ({cultivo.diasEstimadosCosecha} días)
                </option>
              ))}
            </select>

            <label>Fecha de inicio</label>
            <input
              name="fechaInicio"
              type="date"
              value={form.fechaInicio}
              onChange={handleChange}
            />

            <div className="form-actions">
              <button type="submit" disabled={saving}>
                {saving
                  ? "Guardando..."
                  : editingId
                  ? "Actualizar siembra"
                  : "Registrar siembra"}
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
              <h3>Listado de siembras</h3>
              <p>Consulta el estado y seguimiento de cada siembra.</p>
            </div>

            <input
              className="search-input"
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              placeholder="Buscar siembra..."
            />
          </div>

          {loading ? (
            <div className="empty-state">Cargando siembras...</div>
          ) : filteredSiembras.length === 0 ? (
            <div className="empty-state">
              No se encontraron siembras registradas.
            </div>
          ) : (
            <div className="table-wrapper">
              <table className="data-table">
                <thead>
                  <tr>
                    <th>Parcela</th>
                    <th>Cultivo</th>
                    <th>Inicio</th>
                    <th>Cosecha estimada</th>
                    <th>Estado</th>
                    <th>Responsable</th>
                    <th>Acciones</th>
                  </tr>
                </thead>

                <tbody>
                  {filteredSiembras.map((siembra) => (
                    <tr key={siembra.id}>
                      <td>
                        <strong>{siembra.parcelaNombre}</strong>
                      </td>
                      <td>{siembra.cultivoNombre}</td>
                      <td>
                        {new Date(siembra.fechaInicio).toLocaleDateString()}
                      </td>
                      <td>
                        {new Date(
                          siembra.fechaEstimadaCosecha
                        ).toLocaleDateString()}
                      </td>
                      <td>
                        <span className={getEstadoClass(siembra.estadoNombre)}>
                          {siembra.estadoNombre}
                        </span>
                      </td>
                      <td>{siembra.usuarioNombre}</td>
                      <td>
                        <div className="table-actions">
                          <button
                            className="edit-button"
                            onClick={() => handleEdit(siembra)}
                          >
                            Editar
                          </button>

                          {siembra.estadoId === 1 && (
                            <button
                              className="warning-button"
                              onClick={() => handleCancel(siembra.id)}
                            >
                              Cancelar
                            </button>
                          )}

                          <button
                            className="delete-button"
                            onClick={() => handleDelete(siembra.id)}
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
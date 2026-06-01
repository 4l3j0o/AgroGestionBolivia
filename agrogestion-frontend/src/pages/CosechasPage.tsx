import { useEffect, useMemo, useState } from "react";
import axios from "axios";
import axiosClient from "../api/axiosClient";

type Siembra = {
  id: string;
  parcelaId: string;
  parcelaNombre: string;
  cultivoId: string;
  cultivoNombre: string;
  fechaInicio: string;
  fechaEstimadaCosecha: string;
  estadoId: number;
  estadoNombre: string;
};

type Cosecha = {
  id: string;
  siembraId: string;
  parcelaId: string;
  parcelaNombre: string;
  cultivoId: string;
  cultivoNombre: string;
  fechaInicioSiembra: string;
  fechaEstimadaCosecha: string;
  fecha: string;
  estadoSiembra: string;
  createdAt: string;
};

type CosechaForm = {
  siembraId: string;
  fecha: string;
};

const initialForm: CosechaForm = {
  siembraId: "",
  fecha: "",
};

function getErrorMessage(error: unknown) {
  if (axios.isAxiosError(error)) {
    const data = error.response?.data as { mensaje?: string } | undefined;
    return data?.mensaje || "Ocurrió un error al procesar la solicitud.";
  }

  return "Ocurrió un error inesperado.";
}

function formatDate(date: string) {
  if (!date) return "-";

  const cleanDate = date.substring(0, 10);
  const [year, month, day] = cleanDate.split("-");

  return `${day}/${month}/${year}`;
}

export default function CosechasPage() {
  const [cosechas, setCosechas] = useState<Cosecha[]>([]);
  const [siembras, setSiembras] = useState<Siembra[]>([]);

  const [form, setForm] = useState<CosechaForm>(initialForm);
  const [editingId, setEditingId] = useState<string | null>(null);
  const [search, setSearch] = useState("");

  const [loading, setLoading] = useState(false);
  const [saving, setSaving] = useState(false);

  const [success, setSuccess] = useState("");
  const [error, setError] = useState("");

  const siembrasActivas = useMemo(() => {
    return siembras.filter((siembra) => siembra.estadoId === 1);
  }, [siembras]);

  const filteredCosechas = useMemo(() => {
    const value = search.toLowerCase().trim();

    if (!value) return cosechas;

    return cosechas.filter(
      (cosecha) =>
        cosecha.parcelaNombre.toLowerCase().includes(value) ||
        cosecha.cultivoNombre.toLowerCase().includes(value) ||
        cosecha.estadoSiembra.toLowerCase().includes(value)
    );
  }, [cosechas, search]);

  const selectedSiembra = useMemo(() => {
    return siembras.find((siembra) => siembra.id === form.siembraId);
  }, [siembras, form.siembraId]);

  const loadData = async () => {
    try {
      setLoading(true);
      setError("");

      const [cosechasRes, siembrasRes] = await Promise.all([
        axiosClient.get<Cosecha[]>("/Cosechas"),
        axiosClient.get<Siembra[]>("/Siembras"),
      ]);

      setCosechas(cosechasRes.data);
      setSiembras(siembrasRes.data);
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
    if (!editingId && !form.siembraId) {
      setError("Debe seleccionar una siembra activa.");
      return false;
    }

    if (!form.fecha) {
      setError("Debe seleccionar la fecha de cosecha.");
      return false;
    }

    if (!editingId && selectedSiembra) {
      if (form.fecha < selectedSiembra.fechaEstimadaCosecha.substring(0, 10)) {
        setError(
          "La fecha de cosecha debe ser igual o posterior a la fecha estimada."
        );
        return false;
      }
    }

    return true;
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    setError("");
    setSuccess("");

    if (!validateForm()) return;

    try {
      setSaving(true);

      if (editingId) {
        await axiosClient.put(`/Cosechas/${editingId}`, {
          fecha: form.fecha,
        });

        setSuccess("Cosecha actualizada correctamente.");
      } else {
        await axiosClient.post("/Cosechas", {
          siembraId: form.siembraId,
          fecha: form.fecha,
        });

        setSuccess("Cosecha registrada correctamente.");
      }

      resetForm();
      await loadData();
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  const handleEdit = (cosecha: Cosecha) => {
    setEditingId(cosecha.id);

    setForm({
      siembraId: cosecha.siembraId,
      fecha: cosecha.fecha.substring(0, 10),
    });

    setSuccess("");
    setError("");
  };

  const handleDelete = async (id: string) => {
    const confirmDelete = window.confirm(
      "¿Estás seguro de eliminar esta cosecha?"
    );

    if (!confirmDelete) return;

    try {
      setError("");
      setSuccess("");

      await axiosClient.delete(`/Cosechas/${id}`);

      setSuccess("Cosecha eliminada correctamente.");
      await loadData();
    } catch (err) {
      setError(getErrorMessage(err));
    }
  };

  return (
    <div className="module-page">
      <div className="module-header">
        <div>
          <span className="module-badge">Módulo de producción</span>
          <h2>Registro de Cosechas</h2>
          <p>
            Registra el cierre del ciclo productivo y cambia la siembra al
            estado cosechada.
          </p>
        </div>

        <div className="module-counter">
          <strong>{cosechas.length}</strong>
          <span>cosechas registradas</span>
        </div>
      </div>

      {(success || error) && (
        <div className={success ? "alert success" : "alert error"}>
          {success || error}
        </div>
      )}

      <div className="module-grid">
        <section className="form-card">
          <h3>{editingId ? "Editar cosecha" : "Registrar nueva cosecha"}</h3>
          <p>
            Seleccione una siembra activa y registre la fecha en la que se
            realizó la cosecha.
          </p>

          <form onSubmit={handleSubmit}>
            <label>Siembra activa</label>
            <select
              name="siembraId"
              value={form.siembraId}
              onChange={handleChange}
              disabled={!!editingId}
            >
              <option value="">Seleccione una siembra</option>

              {siembrasActivas.map((siembra) => (
                <option key={siembra.id} value={siembra.id}>
                  {siembra.parcelaNombre} - {siembra.cultivoNombre} | Estimada:
                  {" "}
                  {formatDate(siembra.fechaEstimadaCosecha)}
                </option>
              ))}
            </select>

            {selectedSiembra && !editingId && (
              <div className="info-box">
                <strong>Fecha estimada de cosecha:</strong>{" "}
                {formatDate(selectedSiembra.fechaEstimadaCosecha)}
              </div>
            )}

            <label>Fecha de cosecha</label>
            <input
              name="fecha"
              type="date"
              value={form.fecha}
              onChange={handleChange}
            />

            <div className="form-actions">
              <button type="submit" disabled={saving}>
                {saving
                  ? "Guardando..."
                  : editingId
                  ? "Actualizar cosecha"
                  : "Registrar cosecha"}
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
              <h3>Historial de cosechas</h3>
              <p>Consulta las cosechas registradas por parcela y cultivo.</p>
            </div>

            <input
              className="search-input"
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              placeholder="Buscar cosecha..."
            />
          </div>

          {loading ? (
            <div className="empty-state">Cargando cosechas...</div>
          ) : filteredCosechas.length === 0 ? (
            <div className="empty-state">
              No se encontraron cosechas registradas.
            </div>
          ) : (
            <div className="table-wrapper">
              <table className="data-table">
                <thead>
                  <tr>
                    <th>Parcela</th>
                    <th>Cultivo</th>
                    <th>Inicio siembra</th>
                    <th>Fecha estimada</th>
                    <th>Fecha cosecha</th>
                    <th>Estado</th>
                    <th>Acciones</th>
                  </tr>
                </thead>

                <tbody>
                  {filteredCosechas.map((cosecha) => (
                    <tr key={cosecha.id}>
                      <td>
                        <strong>{cosecha.parcelaNombre}</strong>
                      </td>
                      <td>{cosecha.cultivoNombre}</td>
                      <td>{formatDate(cosecha.fechaInicioSiembra)}</td>
                      <td>{formatDate(cosecha.fechaEstimadaCosecha)}</td>
                      <td>{formatDate(cosecha.fecha)}</td>
                      <td>
                        <span className="status-badge available">
                          {cosecha.estadoSiembra}
                        </span>
                      </td>
                      <td>
                        <div className="table-actions">
                          <button
                            className="edit-button"
                            onClick={() => handleEdit(cosecha)}
                          >
                            Editar
                          </button>

                          <button
                            className="delete-button"
                            onClick={() => handleDelete(cosecha.id)}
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
import { useEffect, useMemo, useState } from "react";
import axios from "axios";
import axiosClient from "../api/axiosClient";

type Riego = {
  id: string;
  siembraId: string;
  parcelaNombre: string;
  cultivoNombre: string;
  fecha: string;
  duracionMinutos: number;
  metodoId: number;
  metodoNombre: string;
  createdAt: string;
};

type Siembra = {
  id: string;
  parcelaNombre: string;
  cultivoNombre: string;
  estadoId: number;
  estadoNombre: string;
};

type MetodoRiego = {
  id: number;
  nombre: string;
};

type RiegoForm = {
  siembraId: string;
  fecha: string;
  duracionMinutos: string;
  metodoId: string;
};

const initialForm: RiegoForm = {
  siembraId: "",
  fecha: "",
  duracionMinutos: "",
  metodoId: "",
};

function getErrorMessage(error: unknown) {
  if (axios.isAxiosError(error)) {
    const data = error.response?.data as { mensaje?: string } | undefined;
    return data?.mensaje || "Ocurrió un error al procesar la solicitud.";
  }

  return "Ocurrió un error inesperado.";
}

export default function RiegosPage() {
  const [riegos, setRiegos] = useState<Riego[]>([]);
  const [siembras, setSiembras] = useState<Siembra[]>([]);
  const [metodos, setMetodos] = useState<MetodoRiego[]>([]);

  const [form, setForm] = useState<RiegoForm>(initialForm);
  const [editingId, setEditingId] = useState<string | null>(null);
  const [search, setSearch] = useState("");

  const [loading, setLoading] = useState(false);
  const [saving, setSaving] = useState(false);

  const [success, setSuccess] = useState("");
  const [error, setError] = useState("");

  const siembrasActivas = useMemo(() => {
    return siembras.filter((siembra) => siembra.estadoId === 1);
  }, [siembras]);

  const filteredRiegos = useMemo(() => {
    const value = search.toLowerCase().trim();

    if (!value) return riegos;

    return riegos.filter(
      (riego) =>
        riego.parcelaNombre.toLowerCase().includes(value) ||
        riego.cultivoNombre.toLowerCase().includes(value) ||
        riego.metodoNombre.toLowerCase().includes(value)
    );
  }, [riegos, search]);

  const loadData = async () => {
    try {
      setLoading(true);
      setError("");

      const [riegosRes, siembrasRes, metodosRes] = await Promise.all([
        axiosClient.get<Riego[]>("/Riegos"),
        axiosClient.get<Siembra[]>("/Siembras"),
        axiosClient.get<MetodoRiego[]>("/Catalogos/metodos-riego"),
      ]);

      setRiegos(riegosRes.data);
      setSiembras(siembrasRes.data);
      setMetodos(metodosRes.data);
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
      setError("Debe seleccionar la fecha del riego.");
      return false;
    }

    if (new Date(form.fecha) > new Date()) {
      setError("La fecha de riego no puede ser futura.");
      return false;
    }

    const duracion = Number(form.duracionMinutos);

    if (!duracion || duracion <= 0) {
      setError("La duración del riego debe ser mayor a cero.");
      return false;
    }

    if (!form.metodoId) {
      setError("Debe seleccionar un método de riego.");
      return false;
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
        await axiosClient.put(`/Riegos/${editingId}`, {
          fecha: form.fecha,
          duracionMinutos: Number(form.duracionMinutos),
          metodoId: Number(form.metodoId),
        });

        setSuccess("Riego actualizado correctamente.");
      } else {
        await axiosClient.post("/Riegos", {
          siembraId: form.siembraId,
          fecha: form.fecha,
          duracionMinutos: Number(form.duracionMinutos),
          metodoId: Number(form.metodoId),
        });

        setSuccess("Riego registrado correctamente.");
      }

      resetForm();
      await loadData();
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  const handleEdit = (riego: Riego) => {
    setEditingId(riego.id);

    setForm({
      siembraId: riego.siembraId,
      fecha: riego.fecha,
      duracionMinutos: String(riego.duracionMinutos),
      metodoId: String(riego.metodoId),
    });

    setSuccess("");
    setError("");
  };

  const handleDelete = async (id: string) => {
    const confirmDelete = window.confirm(
      "¿Estás seguro de eliminar este riego?"
    );

    if (!confirmDelete) return;

    try {
      setError("");
      setSuccess("");

      await axiosClient.delete(`/Riegos/${id}`);

      setSuccess("Riego eliminado correctamente.");
      await loadData();
    } catch (err) {
      setError(getErrorMessage(err));
    }
  };

  return (
    <div className="module-page">
      <div className="module-header">
        <div>
          <span className="module-badge">Módulo hídrico</span>
          <h2>Registro de Riegos</h2>
          <p>
            Controla los riegos realizados por siembra activa, registrando
            fecha, duración y método utilizado.
          </p>
        </div>

        <div className="module-counter">
          <strong>{riegos.length}</strong>
          <span>riegos registrados</span>
        </div>
      </div>

      {(success || error) && (
        <div className={success ? "alert success" : "alert error"}>
          {success || error}
        </div>
      )}

      <div className="module-grid">
        <section className="form-card">
          <h3>{editingId ? "Editar riego" : "Registrar nuevo riego"}</h3>
          <p>
            Seleccione una siembra activa y registre los datos del riego
            realizado.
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
                  {siembra.parcelaNombre} - {siembra.cultivoNombre}
                </option>
              ))}
            </select>

            <label>Fecha de riego</label>
            <input
              name="fecha"
              type="date"
              value={form.fecha}
              onChange={handleChange}
            />

            <label>Duración en minutos</label>
            <input
              name="duracionMinutos"
              type="number"
              min="1"
              value={form.duracionMinutos}
              onChange={handleChange}
              placeholder="Ejemplo: 45"
            />

            <label>Método de riego</label>
            <select
              name="metodoId"
              value={form.metodoId}
              onChange={handleChange}
            >
              <option value="">Seleccione un método</option>
              {metodos.map((metodo) => (
                <option key={metodo.id} value={metodo.id}>
                  {metodo.nombre}
                </option>
              ))}
            </select>

            <div className="form-actions">
              <button type="submit" disabled={saving}>
                {saving
                  ? "Guardando..."
                  : editingId
                  ? "Actualizar riego"
                  : "Registrar riego"}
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
              <h3>Historial de riegos</h3>
              <p>Consulta los riegos registrados por parcela y cultivo.</p>
            </div>

            <input
              className="search-input"
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              placeholder="Buscar riego..."
            />
          </div>

          {loading ? (
            <div className="empty-state">Cargando riegos...</div>
          ) : filteredRiegos.length === 0 ? (
            <div className="empty-state">
              No se encontraron riegos registrados.
            </div>
          ) : (
            <div className="table-wrapper">
              <table className="data-table">
                <thead>
                  <tr>
                    <th>Parcela</th>
                    <th>Cultivo</th>
                    <th>Fecha</th>
                    <th>Duración</th>
                    <th>Método</th>
                    <th>Fecha registro</th>
                    <th>Acciones</th>
                  </tr>
                </thead>

                <tbody>
                  {filteredRiegos.map((riego) => (
                    <tr key={riego.id}>
                      <td>
                        <strong>{riego.parcelaNombre}</strong>
                      </td>
                      <td>{riego.cultivoNombre}</td>
                      <td>{new Date(riego.fecha).toLocaleDateString()}</td>
                      <td>{riego.duracionMinutos} min</td>
                      <td>{riego.metodoNombre}</td>
                      <td>
                        {new Date(riego.createdAt).toLocaleDateString()}
                      </td>
                      <td>
                        <div className="table-actions">
                          <button
                            className="edit-button"
                            onClick={() => handleEdit(riego)}
                          >
                            Editar
                          </button>

                          <button
                            className="delete-button"
                            onClick={() => handleDelete(riego.id)}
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
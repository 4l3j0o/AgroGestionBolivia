import { useEffect, useMemo, useState } from "react";
import axios from "axios";
import axiosClient from "../api/axiosClient";

type Cosecha = {
  id: string;
  siembraId: string;
  parcelaNombre: string;
  cultivoNombre: string;
  fecha: string;
};

type UnidadMedida = {
  id: number;
  nombre: string;
  abreviatura: string;
};

type ProductoCosecha = {
  id: string;
  cosechaId: string;
  siembraId: string;
  cultivoNombre: string;
  unidadMedidaId: number;
  unidadMedidaNombre: string;
  unidadMedidaAbreviatura: string;
  cantidad: number;
  cantidadVendida: number;
  stockDisponible: number;
  descripcion: string | null;
  createdAt: string;
};

type ProductoForm = {
  cosechaId: string;
  unidadMedidaId: string;
  cantidad: string;
  descripcion: string;
};

const initialForm: ProductoForm = {
  cosechaId: "",
  unidadMedidaId: "",
  cantidad: "",
  descripcion: "",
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

export default function ProductosCosechaPage() {
  const [productos, setProductos] = useState<ProductoCosecha[]>([]);
  const [cosechas, setCosechas] = useState<Cosecha[]>([]);
  const [unidades, setUnidades] = useState<UnidadMedida[]>([]);

  const [form, setForm] = useState<ProductoForm>(initialForm);
  const [editingId, setEditingId] = useState<string | null>(null);
  const [search, setSearch] = useState("");

  const [loading, setLoading] = useState(false);
  const [saving, setSaving] = useState(false);

  const [success, setSuccess] = useState("");
  const [error, setError] = useState("");

  const filteredProductos = useMemo(() => {
    const value = search.toLowerCase().trim();

    if (!value) return productos;

    return productos.filter(
      (producto) =>
        producto.cultivoNombre.toLowerCase().includes(value) ||
        producto.descripcion?.toLowerCase().includes(value) ||
        producto.unidadMedidaNombre.toLowerCase().includes(value)
    );
  }, [productos, search]);

  const loadData = async () => {
    try {
      setLoading(true);
      setError("");

      const [productosRes, cosechasRes, unidadesRes] = await Promise.all([
        axiosClient.get<ProductoCosecha[]>("/productos-cosecha"),
        axiosClient.get<Cosecha[]>("/Cosechas"),
        axiosClient.get<UnidadMedida[]>("/Catalogos/unidades-medida"),
      ]);

      setProductos(productosRes.data);
      setCosechas(cosechasRes.data);
      setUnidades(unidadesRes.data);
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
    e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement>
  ) => {
    const { name, value } = e.target;

    setForm((prev) => ({
      ...prev,
      [name]: value,
    }));
  };

  const validateForm = () => {
    if (!editingId && !form.cosechaId) {
      setError("Debe seleccionar una cosecha.");
      return false;
    }

    if (!form.unidadMedidaId) {
      setError("Debe seleccionar una unidad de medida.");
      return false;
    }

    const cantidad = Number(form.cantidad);

    if (!cantidad || cantidad <= 0) {
      setError("La cantidad cosechada debe ser mayor a cero.");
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
        await axiosClient.put(`/productos-cosecha/${editingId}`, {
          unidadMedidaId: Number(form.unidadMedidaId),
          cantidad: Number(form.cantidad),
          descripcion: form.descripcion.trim() || null,
        });

        setSuccess("Producto cosechado actualizado correctamente.");
      } else {
        await axiosClient.post("/productos-cosecha", {
          cosechaId: form.cosechaId,
          unidadMedidaId: Number(form.unidadMedidaId),
          cantidad: Number(form.cantidad),
          descripcion: form.descripcion.trim() || null,
        });

        setSuccess("Producto cosechado registrado correctamente.");
      }

      resetForm();
      await loadData();
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  const handleEdit = (producto: ProductoCosecha) => {
    setEditingId(producto.id);

    setForm({
      cosechaId: producto.cosechaId,
      unidadMedidaId: String(producto.unidadMedidaId),
      cantidad: String(producto.cantidad),
      descripcion: producto.descripcion || "",
    });

    setSuccess("");
    setError("");
  };

  const handleDelete = async (id: string) => {
    const confirmDelete = window.confirm(
      "¿Estás seguro de eliminar este producto cosechado?"
    );

    if (!confirmDelete) return;

    try {
      setError("");
      setSuccess("");

      await axiosClient.delete(`/productos-cosecha/${id}`);

      setSuccess("Producto cosechado eliminado correctamente.");
      await loadData();
    } catch (err) {
      setError(getErrorMessage(err));
    }
  };

  const getStockClass = (stock: number) => {
    if (stock > 0) return "status-badge available";
    return "status-badge cancelled";
  };

  return (
    <div className="module-page">
      <div className="module-header">
        <div>
          <span className="module-badge">Módulo de stock</span>
          <h2>Productos Cosechados</h2>
          <p>
            Registra la cantidad obtenida de cada cosecha y controla el stock
            disponible para ventas.
          </p>
        </div>

        <div className="module-counter">
          <strong>{productos.length}</strong>
          <span>productos registrados</span>
        </div>
      </div>

      {(success || error) && (
        <div className={success ? "alert success" : "alert error"}>
          {success || error}
        </div>
      )}

      <div className="module-grid">
        <section className="form-card">
          <h3>
            {editingId
              ? "Editar producto cosechado"
              : "Registrar producto cosechado"}
          </h3>
          <p>
            Seleccione la cosecha, unidad de medida y cantidad total obtenida.
          </p>

          <form onSubmit={handleSubmit}>
            <label>Cosecha</label>
            <select
              name="cosechaId"
              value={form.cosechaId}
              onChange={handleChange}
              disabled={!!editingId}
            >
              <option value="">Seleccione una cosecha</option>
              {cosechas.map((cosecha) => (
                <option key={cosecha.id} value={cosecha.id}>
                  {cosecha.parcelaNombre} - {cosecha.cultivoNombre} |{" "}
                  {formatDate(cosecha.fecha)}
                </option>
              ))}
            </select>

            <label>Unidad de medida</label>
            <select
              name="unidadMedidaId"
              value={form.unidadMedidaId}
              onChange={handleChange}
            >
              <option value="">Seleccione una unidad</option>
              {unidades.map((unidad) => (
                <option key={unidad.id} value={unidad.id}>
                  {unidad.nombre} ({unidad.abreviatura})
                </option>
              ))}
            </select>

            <label>Cantidad cosechada</label>
            <input
              name="cantidad"
              type="number"
              step="0.01"
              min="0"
              value={form.cantidad}
              onChange={handleChange}
              placeholder="Ejemplo: 500"
            />

            <label>Descripción</label>
            <textarea
              name="descripcion"
              value={form.descripcion}
              onChange={handleChange}
              rows={4}
              placeholder="Ejemplo: Producción cosechada de papa"
            />

            <div className="form-actions">
              <button type="submit" disabled={saving}>
                {saving
                  ? "Guardando..."
                  : editingId
                  ? "Actualizar producto"
                  : "Registrar producto"}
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
              <h3>Stock de productos cosechados</h3>
              <p>Consulta cantidad cosechada, vendida y disponible.</p>
            </div>

            <input
              className="search-input"
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              placeholder="Buscar producto..."
            />
          </div>

          {loading ? (
            <div className="empty-state">Cargando productos cosechados...</div>
          ) : filteredProductos.length === 0 ? (
            <div className="empty-state">
              No se encontraron productos cosechados registrados.
            </div>
          ) : (
            <div className="table-wrapper">
              <table className="data-table">
                <thead>
                  <tr>
                    <th>Cultivo</th>
                    <th>Descripción</th>
                    <th>Cantidad</th>
                    <th>Vendida</th>
                    <th>Stock</th>
                    <th>Unidad</th>
                    <th>Fecha registro</th>
                    <th>Acciones</th>
                  </tr>
                </thead>

                <tbody>
                  {filteredProductos.map((producto) => (
                    <tr key={producto.id}>
                      <td>
                        <strong>{producto.cultivoNombre}</strong>
                      </td>
                      <td>{producto.descripcion || "Sin descripción"}</td>
                      <td>{producto.cantidad}</td>
                      <td>{producto.cantidadVendida}</td>
                      <td>
                        <span className={getStockClass(producto.stockDisponible)}>
                          {producto.stockDisponible}
                        </span>
                      </td>
                      <td>{producto.unidadMedidaAbreviatura}</td>
                      <td>
                        {new Date(producto.createdAt).toLocaleDateString()}
                      </td>
                      <td>
                        <div className="table-actions">
                          <button
                            className="edit-button"
                            onClick={() => handleEdit(producto)}
                          >
                            Editar
                          </button>

                          <button
                            className="delete-button"
                            onClick={() => handleDelete(producto.id)}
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
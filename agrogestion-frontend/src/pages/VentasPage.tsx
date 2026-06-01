import { useEffect, useMemo, useState } from "react";
import axios from "axios";
import axiosClient from "../api/axiosClient";

type Producto = {
  id: string;
  cultivoNombre: string;
  descripcion?: string;
  unidadMedidaId: number;
  unidadMedidaNombre: string;
  unidadMedidaAbreviatura: string;
  cantidad: number;
  cantidadVendida: number;
  stockDisponible: number;
  cantidadKg: number;
  cantidadVendidaKg: number;
  stockDisponibleKg: number;
};

type UnidadMedida = {
  id: number;
  nombre: string;
  abreviatura: string;
};

type Venta = {
  id: string;
  comprador: string;
  fecha: string;
  totalVenta: number;
};

function getErrorMessage(error: unknown) {
  if (axios.isAxiosError(error)) {
    const data = error.response?.data as { mensaje?: string } | undefined;
    return data?.mensaje || "Ocurrió un error al procesar la solicitud.";
  }

  return "Ocurrió un error inesperado.";
}

function convertirDesdeKg(cantidadKg: number, abreviatura: string) {
  switch (abreviatura.toLowerCase()) {
    case "kg":
      return cantidadKg;
    case "t":
      return cantidadKg / 1000;
    case "qq":
      return cantidadKg / 46;
    default:
      return cantidadKg;
  }
}

export default function VentasPage() {
  const [ventas, setVentas] = useState<Venta[]>([]);
  const [productos, setProductos] = useState<Producto[]>([]);
  const [unidades, setUnidades] = useState<UnidadMedida[]>([]);

  const [comprador, setComprador] = useState("");
  const [productoId, setProductoId] = useState("");
  const [unidadMedidaId, setUnidadMedidaId] = useState("1");
  const [cantidad, setCantidad] = useState("");
  const [precioUnitario, setPrecioUnitario] = useState("");

  const [success, setSuccess] = useState("");
  const [error, setError] = useState("");
  const [saving, setSaving] = useState(false);

  const loadData = async () => {
    try {
      const [ventasRes, productosRes, unidadesRes] = await Promise.all([
        axiosClient.get<Venta[]>("/Ventas"),
        axiosClient.get<Producto[]>("/productos-cosecha"),
        axiosClient.get<UnidadMedida[]>("/Catalogos/unidades-medida"),
      ]);

      setVentas(ventasRes.data);
      setProductos(productosRes.data);
      setUnidades(unidadesRes.data);
    } catch (err) {
      setError(getErrorMessage(err));
    }
  };

  useEffect(() => {
    loadData();
  }, []);

  const productoSeleccionado = useMemo(() => {
    return productos.find((p) => p.id === productoId) ?? null;
  }, [productos, productoId]);

  const unidadSeleccionada = useMemo(() => {
    return unidades.find((u) => u.id === Number(unidadMedidaId)) ?? null;
  }, [unidades, unidadMedidaId]);

  const stockDisponibleEnUnidadSeleccionada = useMemo(() => {
    if (!productoSeleccionado || !unidadSeleccionada) return 0;
    return convertirDesdeKg(
      productoSeleccionado.stockDisponibleKg,
      unidadSeleccionada.abreviatura
    );
  }, [productoSeleccionado, unidadSeleccionada]);

  const registrarVenta = async (e: React.FormEvent) => {
    e.preventDefault();
    setSuccess("");
    setError("");

    if (!comprador.trim()) {
      setError("Debe ingresar el nombre del comprador.");
      return;
    }

    if (!productoId) {
      setError("Debe seleccionar un producto.");
      return;
    }

    if (!unidadMedidaId) {
      setError("Debe seleccionar una unidad de medida.");
      return;
    }

    if (!cantidad || Number(cantidad) <= 0) {
      setError("La cantidad debe ser mayor a cero.");
      return;
    }

    if (!precioUnitario || Number(precioUnitario) <= 0) {
      setError("El precio unitario debe ser mayor a cero.");
      return;
    }

    try {
      setSaving(true);

      await axiosClient.post("/Ventas", {
        comprador,
        fecha: new Date().toISOString().split("T")[0],
        detalles: [
          {
            productoCosechaId: productoId,
            unidadMedidaId: Number(unidadMedidaId),
            cantidad: Number(cantidad),
            precioUnitario: Number(precioUnitario),
          },
        ],
      });

      setComprador("");
      setProductoId("");
      setUnidadMedidaId("1");
      setCantidad("");
      setPrecioUnitario("");

      setSuccess("Venta registrada correctamente.");
      await loadData();
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="module-page">
      <div className="module-header">
        <div>
          <span className="module-badge">Módulo comercial</span>
          <h2>Gestión de Ventas</h2>
          <p>Registro de ventas de productos cosechados.</p>
        </div>
      </div>

      {(success || error) && (
        <div className={success ? "alert success" : "alert error"}>
          {success || error}
        </div>
      )}

      <div className="module-grid">
        <section className="form-card">
          <h3>Registrar Venta</h3>

          <form onSubmit={registrarVenta}>
            <label>Comprador</label>
            <input
              value={comprador}
              onChange={(e) => setComprador(e.target.value)}
              placeholder="Nombre del comprador"
            />

            <label>Producto</label>
            <select
              value={productoId}
              onChange={(e) => setProductoId(e.target.value)}
            >
              <option value="">Seleccione</option>

              {productos
                .filter((p) => p.stockDisponibleKg > 0)
                .map((p) => (
                  <option key={p.id} value={p.id}>
                    {p.cultivoNombre} - {p.descripcion || "Sin descripción"} | Stock:{" "}
                    {p.stockDisponible} {p.unidadMedidaAbreviatura}
                  </option>
                ))}
            </select>

            {productoSeleccionado && (
              <div className="info-box">
                <strong>Stock actual:</strong> {productoSeleccionado.stockDisponible}{" "}
                {productoSeleccionado.unidadMedidaAbreviatura}
                {" | "}
                <strong>Equivale a:</strong> {productoSeleccionado.stockDisponibleKg} kg
              </div>
            )}

            <label>Unidad de venta</label>
            <select
              value={unidadMedidaId}
              onChange={(e) => setUnidadMedidaId(e.target.value)}
            >
              {unidades.map((unidad) => (
                <option key={unidad.id} value={unidad.id}>
                  {unidad.nombre} ({unidad.abreviatura})
                </option>
              ))}
            </select>

            {productoSeleccionado && unidadSeleccionada && (
              <div className="info-box">
                <strong>Disponible para vender en {unidadSeleccionada.abreviatura}:</strong>{" "}
                {stockDisponibleEnUnidadSeleccionada.toFixed(2)} {unidadSeleccionada.abreviatura}
              </div>
            )}

            <label>Cantidad</label>
            <input
              type="number"
              step="0.01"
              value={cantidad}
              onChange={(e) => setCantidad(e.target.value)}
            />

            <label>Precio Unitario</label>
            <input
              type="number"
              step="0.01"
              value={precioUnitario}
              onChange={(e) => setPrecioUnitario(e.target.value)}
            />

            <button type="submit" disabled={saving}>
              {saving ? "Registrando..." : "Registrar Venta"}
            </button>
          </form>
        </section>

        <section className="table-card">
          <h3>Historial de Ventas</h3>

          <table className="data-table">
            <thead>
              <tr>
                <th>Comprador</th>
                <th>Fecha</th>
                <th>Total</th>
              </tr>
            </thead>

            <tbody>
              {ventas.map((venta) => (
                <tr key={venta.id}>
                  <td>{venta.comprador}</td>
                  <td>{new Date(venta.fecha).toLocaleDateString()}</td>
                  <td>Bs {venta.totalVenta}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </section>
      </div>
    </div>
  );
}
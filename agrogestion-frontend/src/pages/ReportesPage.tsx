import { useEffect, useState } from "react";
import axios from "axios";
import axiosClient from "../api/axiosClient";

type Dashboard = {
  totalParcelas: number;
  totalCultivos: number;
  siembrasActivas: number;
  totalCosechas: number;
  totalVentas: number;
  ingresosTotales: number;
  productosConStock: number;
};

type ProduccionPorCultivo = {
  cultivoId: string;
  cultivoNombre: string;
  cantidadTotal: number;
};

type VentasPorCultivo = {
  cultivoId: string;
  cultivoNombre: string;
  cantidadVendida: number;
  ingresoTotal: number;
};

type Parcela = {
  id: string;
  nombre: string;
  ubicacion: string;
  superficieHa: number;
  estado: string;
};

type HistorialSiembra = {
  siembraId: string;
  cultivoNombre: string;
  fechaInicio: string;
  fechaEstimadaCosecha: string;
  estado: string;
  motivoCancelacion: string | null;
  totalRiegos: number;
  fechaCosecha: string | null;
  cantidadCosechada: number;
};

type HistorialParcela = {
  parcelaId: string;
  parcelaNombre: string;
  ubicacion: string;
  superficieHa: number;
  siembras: HistorialSiembra[];
};

function getErrorMessage(error: unknown) {
  if (axios.isAxiosError(error)) {
    const data = error.response?.data as { mensaje?: string } | undefined;
    return data?.mensaje || "Ocurrió un error al cargar los reportes.";
  }

  return "Ocurrió un error inesperado.";
}

function formatDate(date: string | null) {
  if (!date) return "-";

  const cleanDate = date.substring(0, 10);
  const [year, month, day] = cleanDate.split("-");

  return `${day}/${month}/${year}`;
}

export default function ReportesPage() {
  const [dashboard, setDashboard] = useState<Dashboard | null>(null);
  const [produccion, setProduccion] = useState<ProduccionPorCultivo[]>([]);
  const [ventasCultivo, setVentasCultivo] = useState<VentasPorCultivo[]>([]);
  const [parcelas, setParcelas] = useState<Parcela[]>([]);
  const [parcelaId, setParcelaId] = useState("");
  const [historial, setHistorial] = useState<HistorialParcela | null>(null);

  const [loading, setLoading] = useState(false);
  const [loadingHistorial, setLoadingHistorial] = useState(false);
  const [error, setError] = useState("");

  const loadReportes = async () => {
    try {
      setLoading(true);
      setError("");

      const [dashboardRes, produccionRes, ventasRes, parcelasRes] =
        await Promise.all([
          axiosClient.get<Dashboard>("/Reportes/dashboard"),
          axiosClient.get<ProduccionPorCultivo[]>(
            "/Reportes/produccion-por-cultivo"
          ),
          axiosClient.get<VentasPorCultivo[]>("/Reportes/ventas-por-cultivo"),
          axiosClient.get<Parcela[]>("/Parcelas"),
        ]);

      setDashboard(dashboardRes.data);
      setProduccion(produccionRes.data);
      setVentasCultivo(ventasRes.data);
      setParcelas(parcelasRes.data);
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setLoading(false);
    }
  };

  const loadHistorialParcela = async () => {
    if (!parcelaId) {
      setError("Seleccione una parcela para consultar el historial.");
      return;
    }

    try {
      setLoadingHistorial(true);
      setError("");

      const response = await axiosClient.get<HistorialParcela>(
        `/Reportes/historial-parcela/${parcelaId}`
      );

      setHistorial(response.data);
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setLoadingHistorial(false);
    }
  };

  useEffect(() => {
    loadReportes();
  }, []);

  return (
    <div className="module-page">
      <div className="module-header">
        <div>
          <span className="module-badge">Módulo analítico</span>
          <h2>Reportes e Historial</h2>
          <p>
            Visualiza indicadores generales, producción, ingresos e historial
            productivo por parcela.
          </p>
        </div>
      </div>

      {error && <div className="alert error">{error}</div>}

      {loading ? (
        <div className="empty-state">Cargando reportes...</div>
      ) : (
        <>
          <div className="report-cards">
            <div className="report-card">
              <span>Parcelas</span>
              <strong>{dashboard?.totalParcelas ?? 0}</strong>
            </div>

            <div className="report-card">
              <span>Cultivos</span>
              <strong>{dashboard?.totalCultivos ?? 0}</strong>
            </div>

            <div className="report-card">
              <span>Siembras activas</span>
              <strong>{dashboard?.siembrasActivas ?? 0}</strong>
            </div>

            <div className="report-card">
              <span>Cosechas</span>
              <strong>{dashboard?.totalCosechas ?? 0}</strong>
            </div>

            <div className="report-card">
              <span>Ventas</span>
              <strong>{dashboard?.totalVentas ?? 0}</strong>
            </div>

            <div className="report-card">
              <span>Ingresos totales</span>
              <strong>Bs {dashboard?.ingresosTotales ?? 0}</strong>
            </div>

            <div className="report-card">
              <span>Productos con stock</span>
              <strong>{dashboard?.productosConStock ?? 0}</strong>
            </div>
          </div>

          <div className="reports-grid">
            <section className="table-card">
              <h3>Producción por cultivo</h3>
              <p>Cantidad total cosechada agrupada por tipo de cultivo.</p>

              {produccion.length === 0 ? (
                <div className="empty-state">No hay producción registrada.</div>
              ) : (
                <table className="data-table">
                  <thead>
                    <tr>
                      <th>Cultivo</th>
                      <th>Cantidad total</th>
                    </tr>
                  </thead>

                  <tbody>
                    {produccion.map((item) => (
                      <tr key={item.cultivoId}>
                        <td>
                          <strong>{item.cultivoNombre}</strong>
                        </td>
                        <td>{item.cantidadTotal}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              )}
            </section>

            <section className="table-card">
              <h3>Ventas por cultivo</h3>
              <p>Ingresos y cantidad vendida agrupados por cultivo.</p>

              {ventasCultivo.length === 0 ? (
                <div className="empty-state">No hay ventas registradas.</div>
              ) : (
                <table className="data-table">
                  <thead>
                    <tr>
                      <th>Cultivo</th>
                      <th>Cantidad vendida</th>
                      <th>Ingreso total</th>
                    </tr>
                  </thead>

                  <tbody>
                    {ventasCultivo.map((item) => (
                      <tr key={item.cultivoId}>
                        <td>
                          <strong>{item.cultivoNombre}</strong>
                        </td>
                        <td>{item.cantidadVendida}</td>
                        <td>Bs {item.ingresoTotal}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              )}
            </section>
          </div>

          <section className="table-card historial-card">
            <div className="table-header">
              <div>
                <h3>Historial por parcela</h3>
                <p>
                  Consulta siembras, riegos, cosechas y cantidades obtenidas por
                  parcela.
                </p>
              </div>

              <div className="historial-actions">
                <select
                  value={parcelaId}
                  onChange={(e) => setParcelaId(e.target.value)}
                >
                  <option value="">Seleccione una parcela</option>
                  {parcelas.map((parcela) => (
                    <option key={parcela.id} value={parcela.id}>
                      {parcela.nombre} - {parcela.estado}
                    </option>
                  ))}
                </select>

                <button onClick={loadHistorialParcela}>
                  {loadingHistorial ? "Consultando..." : "Consultar"}
                </button>
              </div>
            </div>

            {historial && (
              <>
                <div className="info-box">
                  <strong>{historial.parcelaNombre}</strong> |{" "}
                  {historial.ubicacion} | {historial.superficieHa} ha
                </div>

                {historial.siembras.length === 0 ? (
                  <div className="empty-state">
                    Esta parcela no tiene historial de siembras.
                  </div>
                ) : (
                  <div className="table-wrapper">
                    <table className="data-table">
                      <thead>
                        <tr>
                          <th>Cultivo</th>
                          <th>Inicio</th>
                          <th>Cosecha estimada</th>
                          <th>Estado</th>
                          <th>Riegos</th>
                          <th>Fecha cosecha</th>
                          <th>Cantidad cosechada</th>
                        </tr>
                      </thead>

                      <tbody>
                        {historial.siembras.map((siembra) => (
                          <tr key={siembra.siembraId}>
                            <td>
                              <strong>{siembra.cultivoNombre}</strong>
                            </td>
                            <td>{formatDate(siembra.fechaInicio)}</td>
                            <td>{formatDate(siembra.fechaEstimadaCosecha)}</td>
                            <td>
                              <span className="status-badge active">
                                {siembra.estado}
                              </span>
                            </td>
                            <td>{siembra.totalRiegos}</td>
                            <td>{formatDate(siembra.fechaCosecha)}</td>
                            <td>{siembra.cantidadCosechada}</td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                )}
              </>
            )}
          </section>
        </>
      )}
    </div>
  );
}
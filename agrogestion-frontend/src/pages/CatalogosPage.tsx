import { useEffect, useState } from "react";
import axios from "axios";
import axiosClient from "../api/axiosClient";

type Catalogo = {
  id: number;
  nombre: string;
};

type UnidadMedida = {
  id: number;
  nombre: string;
  abreviatura: string;
};

function getErrorMessage(error: unknown) {
  if (axios.isAxiosError(error)) {
    const data = error.response?.data as { mensaje?: string } | undefined;
    return data?.mensaje || "Ocurrió un error al cargar catálogos.";
  }

  return "Ocurrió un error inesperado.";
}

export default function CatalogosPage() {
  const [roles, setRoles] = useState<Catalogo[]>([]);
  const [estados, setEstados] = useState<Catalogo[]>([]);
  const [metodos, setMetodos] = useState<Catalogo[]>([]);
  const [unidades, setUnidades] = useState<UnidadMedida[]>([]);

  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  const loadCatalogos = async () => {
    try {
      setLoading(true);
      setError("");

      const [rolesRes, estadosRes, metodosRes, unidadesRes] =
        await Promise.all([
          axiosClient.get<Catalogo[]>("/Catalogos/roles"),
          axiosClient.get<Catalogo[]>("/Catalogos/estados-siembra"),
          axiosClient.get<Catalogo[]>("/Catalogos/metodos-riego"),
          axiosClient.get<UnidadMedida[]>("/Catalogos/unidades-medida"),
        ]);

      setRoles(rolesRes.data);
      setEstados(estadosRes.data);
      setMetodos(metodosRes.data);
      setUnidades(unidadesRes.data);
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadCatalogos();
  }, []);

  return (
    <div className="module-page">
      <div className="module-header">
        <div>
          <span className="module-badge">Datos del sistema</span>
          <h2>Catálogos</h2>
          <p>
            Consulta los valores base utilizados por el sistema: roles, estados,
            métodos de riego y unidades de medida.
          </p>
        </div>
      </div>

      {error && <div className="alert error">{error}</div>}

      {loading ? (
        <div className="empty-state">Cargando catálogos...</div>
      ) : (
        <div className="catalogos-grid">
          <CatalogoCard title="Roles del sistema" items={roles} />
          <CatalogoCard title="Estados de siembra" items={estados} />
          <CatalogoCard title="Métodos de riego" items={metodos} />

          <section className="table-card">
            <h3>Unidades de medida</h3>
            <p>Unidades utilizadas para registrar productos cosechados.</p>

            {unidades.length === 0 ? (
              <div className="empty-state">No hay unidades registradas.</div>
            ) : (
              <table className="data-table">
                <thead>
                  <tr>
                    <th>ID</th>
                    <th>Nombre</th>
                    <th>Abreviatura</th>
                  </tr>
                </thead>

                <tbody>
                  {unidades.map((unidad) => (
                    <tr key={unidad.id}>
                      <td>{unidad.id}</td>
                      <td>
                        <strong>{unidad.nombre}</strong>
                      </td>
                      <td>{unidad.abreviatura}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            )}
          </section>
        </div>
      )}
    </div>
  );
}

function CatalogoCard({
  title,
  items,
}: {
  title: string;
  items: Catalogo[];
}) {
  return (
    <section className="table-card">
      <h3>{title}</h3>
      <p>Listado de valores disponibles.</p>

      {items.length === 0 ? (
        <div className="empty-state">No hay datos registrados.</div>
      ) : (
        <table className="data-table">
          <thead>
            <tr>
              <th>ID</th>
              <th>Nombre</th>
            </tr>
          </thead>

          <tbody>
            {items.map((item) => (
              <tr key={item.id}>
                <td>{item.id}</td>
                <td>
                  <strong>{item.nombre}</strong>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </section>
  );
}
import { createContext, useContext, useEffect, useState } from "react";
import axiosClient from "../api/axiosClient";

type User = {
  usuarioId: string;
  nombre: string;
  correo: string;
  rol: string;
};

type RegisterData = {
  nombre: string;
  correo: string;
  password: string;
  rolId: number;
};

type AuthContextType = {
  user: User | null;
  token: string | null;
  login: (correo: string, password: string) => Promise<void>;
  register: (data: RegisterData) => Promise<void>;
  logout: () => void;
  isAuthenticated: boolean;
};

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [user, setUser] = useState<User | null>(null);
  const [token, setToken] = useState<string | null>(localStorage.getItem("token"));

  useEffect(() => {
    const savedUser = localStorage.getItem("user");
    if (savedUser) {
      setUser(JSON.parse(savedUser));
    }
  }, []);

  const saveAuthData = (data: any) => {
    const userData: User = {
      usuarioId: data.usuarioId,
      nombre: data.nombre,
      correo: data.correo,
      rol: data.rol,
    };

    localStorage.setItem("token", data.token);
    localStorage.setItem("user", JSON.stringify(userData));

    setToken(data.token);
    setUser(userData);
  };

  const login = async (correo: string, password: string) => {
    const response = await axiosClient.post("/Auth/login", {
      correo,
      password,
    });

    saveAuthData(response.data);
  };

  const register = async (data: RegisterData) => {
    const response = await axiosClient.post("/Auth/register", data);
    saveAuthData(response.data);
  };

  const logout = () => {
    localStorage.removeItem("token");
    localStorage.removeItem("user");
    setToken(null);
    setUser(null);
  };

  return (
    <AuthContext.Provider
      value={{
        user,
        token,
        login,
        register,
        logout,
        isAuthenticated: !!token,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const context = useContext(AuthContext);

  if (!context) {
    throw new Error("useAuth debe usarse dentro de AuthProvider");
  }

  return context;
}
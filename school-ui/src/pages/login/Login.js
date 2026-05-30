import { useState } from "react";
import { useNavigate } from "react-router-dom";
import api from "../../services/api";
import LoginView from "./View";
import "./Login.css";

function Login() {
  const [phone, setPhone] = useState("");
  const [password, setPassword] = useState("");
  const navigate = useNavigate();

  const handleLogin = async () => {
    try {
      const res = await api.post("/Auth/login", {
        phone: phone.trim(),
        password: password.trim()
      });

      const token = res.data.token;

      if (!token) {
        alert("Login failed");
        return;
      }

      localStorage.setItem("token", token);
      localStorage.setItem("user", JSON.stringify(res.data.user));

      navigate("/students");
    } catch (err) {
      alert("Login error");
    }
  };

  return (
    <LoginView
      phone={phone}
      password={password}
      setPhone={setPhone}
      setPassword={setPassword}
      handleLogin={handleLogin}
    />
  );
}

export default Login;
// src/components/Auth/Login.jsx
import React, { useState } from "react";
import { login } from "./AuthService";

function Login() {
    const [credentials, setCredentials] = useState({
        email: "",
        password: ""
    });

    const handleChange = (e) => {
        setCredentials({ ...credentials, [e.target.name]: e.target.value });
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        try {
            const res = await login(credentials);
            alert("Login Success");
            console.log("JWT:", res.data.token);
            localStorage.setItem("token", res.data.token);
        } catch (err) {
            console.error(err);
            alert("Login failed");
        }
    };

    return (
        <form onSubmit={handleSubmit}>
            <h2>Login</h2>
            <input name="email" placeholder="Email" type="email" onChange={handleChange} /><br />
            <input name="password" placeholder="Password" type="password" onChange={handleChange} /><br />
            <button type="submit">Login</button>
        </form>
    );
}

export default Login;

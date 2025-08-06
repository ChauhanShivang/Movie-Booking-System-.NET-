// src/components/Auth/Register.jsx
import React, { useState } from "react";
import { register } from "./AuthService";

function Register() {
    const [formData, setFormData] = useState({
        name: "",
        email: "",
        password: "",
        role: "User"  // or "Admin"
    });

    const handleChange = (e) => {
        setFormData({ ...formData, [e.target.name]: e.target.value });
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        try {
            const res = await register(formData);
            alert("Registered Successfully");
            console.log(res.data);
        } catch (err) {
            console.error(err);
            alert("Registration failed");
        }
    };

    return (
        <form onSubmit={handleSubmit}>
            <h2>Register</h2>
            <input name="name" placeholder="Name" onChange={handleChange} /><br />
            <input name="email" placeholder="Email" type="email" onChange={handleChange} /><br />
            <input name="password" placeholder="Password" type="password" onChange={handleChange} /><br />
            <select name="role" onChange={handleChange}>
                <option value="User">User</option>
                <option value="Admin">Admin</option>
            </select><br />
            <button type="submit">Register</button>
        </form>
    );
}

export default Register;

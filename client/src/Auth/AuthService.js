// src/components/Auth/AuthService.js
import axios from 'axios';

const API_URL = "http://localhost:5143/api/Auth/";

const register = async (user) => {
    return axios.post(API_URL + "Register", user);
};

const login = async (user) => {
    return axios.post(API_URL + "Login", user);
};

export { register, login };

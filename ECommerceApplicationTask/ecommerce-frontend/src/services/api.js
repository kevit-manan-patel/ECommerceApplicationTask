
import axios from "axios";

const api = axios.create({
    baseURL: "https://localhost:7054",
    headers: {
        "Content-Type": "application/json",
    },
});

console.log("API BASE URL:", api.defaults.baseURL);

export default api;

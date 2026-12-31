
import api from "./api";

export const getAllProducts = async () => {
    const response = await api.get("/api/product");

    // Handle both direct array response and nested structure
    return Array.isArray(response.data) ? response.data : (response.data?.data || []);
};

export const getProductById = async (id) => {
    const response = await api.get(`/api/product/${id}`);

    return response.data;
};

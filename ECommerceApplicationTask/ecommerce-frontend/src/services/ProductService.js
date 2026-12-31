import api from "./api";

export const getAllProducts = async () => {
    try {
        const response = await api.get("/api/Product");

        
    console.
log("STATUS:", response.status);
    console.log("RAW RESPONSE:", response.data);
    console.log("IS ARRAY:", Array.isArray(response.data));

    if (!Array.isArray(response.data)) {
        throw new Error("API did not return an array. Check RAW RESPONSE.");
    }

    return response.data;

} catch (error) {
    console.error("GET PRODUCTS ERROR:", error);
    throw error;
}

    };

    export const getProductById = async (id) => {
        const response = await api.get(`/api/Product/${id}`);
        return response.data;
    };

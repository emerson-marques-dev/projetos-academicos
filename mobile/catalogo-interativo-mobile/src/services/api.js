import axios from 'axios';

const api = axios.create({
  baseURL: 'https://dummyjson.com',
  timeout: 10000,
});

// Busca produtos por categoria
export const getProductsByCategory = async (category) => {
  try {
    const response = await api.get(`/products/category/${category}`);
    return response.data.products;
  } catch (error) {
    console.error(`Erro ao buscar categoria ${category}:`, error.message);
    throw error;
  }
};

// Busca detalhes de um produto pelo ID
export const getProductById = async (id) => {
  try {
    const response = await api.get(`/products/${id}`);
    return response.data;
  } catch (error) {
    console.error(`Erro ao buscar produto ${id}:`, error.message);
    throw error;
  }
};

export default api;

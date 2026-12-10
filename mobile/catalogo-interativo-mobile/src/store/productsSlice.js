import { createSlice, createAsyncThunk } from '@reduxjs/toolkit';
import { getProductsByCategory } from '../services/api';

// Categorias masculinas e femininas
export const MALE_CATEGORIES = ['mens-shirts', 'mens-shoes', 'mens-watches'];
export const FEMALE_CATEGORIES = ['womens-bags', 'womens-dresses', 'womens-jewellery', 'womens-shoes', 'womens-watches'];

// Thunk para buscar produtos masculinos
export const fetchMaleProducts = createAsyncThunk(
  'products/fetchMale',
  async (_, { rejectWithValue }) => {
    try {
      const promises = MALE_CATEGORIES.map((cat) => getProductsByCategory(cat));
      const results = await Promise.all(promises);
      return results.flat();
    } catch (error) {
      return rejectWithValue(error.message);
    }
  }
);

// Thunk para buscar produtos femininos
export const fetchFemaleProducts = createAsyncThunk(
  'products/fetchFemale',
  async (_, { rejectWithValue }) => {
    try {
      const promises = FEMALE_CATEGORIES.map((cat) => getProductsByCategory(cat));
      const results = await Promise.all(promises);
      return results.flat();
    } catch (error) {
      return rejectWithValue(error.message);
    }
  }
);

const productsSlice = createSlice({
  name: 'products',
  initialState: {
    maleProducts: [],
    femaleProducts: [],
    loadingMale: false,
    loadingFemale: false,
    errorMale: null,
    errorFemale: null,
  },
  reducers: {
    clearProducts: (state) => {
      state.maleProducts = [];
      state.femaleProducts = [];
      state.errorMale = null;
      state.errorFemale = null;
    },
  },
  extraReducers: (builder) => {
    builder
      // Produtos Masculinos
      .addCase(fetchMaleProducts.pending, (state) => {
        state.loadingMale = true;
        state.errorMale = null;
      })
      .addCase(fetchMaleProducts.fulfilled, (state, action) => {
        state.loadingMale = false;
        state.maleProducts = action.payload;
      })
      .addCase(fetchMaleProducts.rejected, (state, action) => {
        state.loadingMale = false;
        state.errorMale = action.payload;
      })
      // Produtos Femininos
      .addCase(fetchFemaleProducts.pending, (state) => {
        state.loadingFemale = true;
        state.errorFemale = null;
      })
      .addCase(fetchFemaleProducts.fulfilled, (state, action) => {
        state.loadingFemale = false;
        state.femaleProducts = action.payload;
      })
      .addCase(fetchFemaleProducts.rejected, (state, action) => {
        state.loadingFemale = false;
        state.errorFemale = action.payload;
      });
  },
});

export const { clearProducts } = productsSlice.actions;
export default productsSlice.reducer;

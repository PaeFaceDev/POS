import { create } from 'zustand';
import { Product } from '@/lib/api';

interface ProductStore {
  products: Product[];
  filteredProducts: Product[];
  searchQuery: string;
  setProducts: (products: Product[]) => void;
  setSearchQuery: (query: string) => void;
  updateProduct: (product: Product) => void;
}

export const useProductStore = create<ProductStore>((set, get) => ({
  products: [],
  filteredProducts: [],
  searchQuery: '',
  setProducts: (products) => {
    set({ products, filteredProducts: products });
  },
  setSearchQuery: (query) => {
    set({ searchQuery: query });
    const filtered = get().products.filter(
      (product) =>
        product.name.toLowerCase().includes(query.toLowerCase()) ||
        product.sku.toLowerCase().includes(query.toLowerCase())
    );
    set({ filteredProducts: filtered });
  },
  updateProduct: (product) => {
    set((state) => ({
      products: state.products.map((p) => (p.id === product.id ? product : p)),
      filteredProducts: state.filteredProducts.map((p) =>
        p.id === product.id ? product : p
      ),
    }));
  },
}));

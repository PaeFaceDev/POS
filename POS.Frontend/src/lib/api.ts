import axios from "axios";

const API_URL = process.env.NEXT_PUBLIC_API_URL || "http://localhost:5000";

const api = axios.create({
  baseURL: API_URL,
  headers: {
    "Content-Type": "application/json",
  },
});

export interface Product {
  id: string;
  name: string;
  description: string;
  sku: string;
  price: {
    amount: number;
    currency: string;
  };
  stockQuantity: number;
  barcode?: string;
  imageUrl?: string;
  lowStockThreshold: number;
  isActive: boolean;
  categoryId?: string;
  categoryName?: string;
  createdAt: string;
  updatedAt: string | null;
}

export interface OrderItem {
  productId: string;
  productName: string;
  quantity: number;
  unitPrice: number;
  totalPrice: number;
}

export interface Order {
  id: string;
  orderNumber: string;
  orderDate: string;
  status: string;
  subtotal: number;
  taxAmount: number;
  discountAmount: number;
  totalAmount: number;
  currency: string;
  taxRate: number;
  customerId?: string;
  customerName?: string;
  employeeId?: string;
  employeeName?: string;
  shiftId?: string;
  promotionId?: string;
  promotionName?: string;
  notes?: string;
  orderItems: OrderItem[];
  payments: Payment[];
  createdAt: string;
  updatedAt: string | null;
}

export interface Payment {
  id: string;
  orderId: string;
  method: string;
  amount: number;
  change: number;
  referenceNumber?: string;
  cardLast4Digits?: string;
  approvalCode?: string;
  status: string;
  createdAt: string;
}

export interface PaginatedResponse<T> {
  data: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export const productApi = {
  getAll: async (page = 1, pageSize = 20) => {
    const response = await api.get<PaginatedResponse<Product>>(
      `/api/products?page=${page}&pageSize=${pageSize}`
    );
    return response.data;
  },
  getById: async (id: string) => {
    const response = await api.get<Product>(`/api/products/${id}`);
    return response.data;
  },
  create: async (data: Omit<Product, "id" | "createdAt" | "updatedAt">) => {
    const response = await api.post<{ id: string }>("/api/products", data);
    return response.data;
  },
  update: async (id: string, data: Partial<Product>) => {
    const response = await api.put(`/api/products/${id}`, data);
    return response.data;
  },
  delete: async (id: string) => {
    const response = await api.delete(`/api/products/${id}`);
    return response.data;
  },
};

export const orderApi = {
  getAll: async (page = 1, pageSize = 20) => {
    const response = await api.get<PaginatedResponse<Order>>(
      `/api/orders?page=${page}&pageSize=${pageSize}`
    );
    return response.data;
  },
  getById: async (id: string) => {
    const response = await api.get<Order>(`/api/orders/${id}`);
    return response.data;
  },
  create: async (data: Omit<Order, "id" | "createdAt" | "updatedAt">) => {
    const response = await api.post<{ id: string }>("/api/orders", data);
    return response.data;
  },
  updateStatus: async (id: string, status: string) => {
    const response = await api.patch(`/api/orders/${id}/status`, { status });
    return response.data;
  },
};

export default api;

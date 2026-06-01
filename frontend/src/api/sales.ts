import request from './request'

// ===== Query Params =====
export interface CustomerQuery {
  page?: number
  pageSize?: number
  keyword?: string
  level?: number
}

export interface SalesOrderQuery {
  page?: number
  pageSize?: number
  keyword?: string
  customerId?: number
  status?: number
}

// ===== Customer =====
export interface CustomerItem {
  id: number
  code: string
  name: string
  contactPerson?: string
  phone?: string
  address?: string
  level: number
  levelName?: string
  remark?: string
  createdAt: string
}

export interface CreateCustomerParams {
  code: string
  name: string
  contactPerson?: string
  phone?: string
  address?: string
  level: number
  remark?: string
}

export interface UpdateCustomerParams extends CreateCustomerParams {}

export function getCustomers(query: CustomerQuery) {
  return request.get<any, { items: CustomerItem[]; total: number; page: number; pageSize: number }>('/customers', { params: query })
}

export function getCustomer(id: number) {
  return request.get<any, CustomerItem>(`/customers/${id}`)
}

export function createCustomer(params: CreateCustomerParams) {
  return request.post('/customers', params)
}

export function updateCustomer(id: number, params: UpdateCustomerParams) {
  return request.put(`/customers/${id}`, params)
}

export function deleteCustomer(id: number) {
  return request.delete(`/customers/${id}`)
}

// ===== Sales Order Item =====
export interface SalesOrderItemRecord {
  id: number
  salesOrderId: number
  productSKUId: number
  skuName?: string
  quantity: number
  unitPrice: number
  amount: number
}

export interface CreateSalesItemParams {
  productSKUId: number
  quantity: number
  unitPrice: number
}

// ===== Sales Order =====
export interface SalesOrderRecord {
  id: number
  orderNo: string
  customerId: number
  customerName?: string
  totalAmount: number
  status: number
  statusName?: string
  deliveryDate?: string
  remark?: string
  items: SalesOrderItemRecord[]
  createdAt: string
}

export interface CreateSalesOrderParams {
  customerId: number
  deliveryDate?: string
  remark?: string
}

export interface UpdateSalesOrderParams {
  customerId: number
  deliveryDate?: string
  remark?: string
}

export function getSalesOrders(query: SalesOrderQuery) {
  return request.get<any, { items: SalesOrderRecord[]; total: number; page: number; pageSize: number }>('/sales-orders', { params: query })
}

export function getSalesOrder(id: number) {
  return request.get<any, SalesOrderRecord>(`/sales-orders/${id}`)
}

export function createSalesOrder(params: CreateSalesOrderParams) {
  return request.post<any, SalesOrderRecord>('/sales-orders', params)
}

export function updateSalesOrder(id: number, params: UpdateSalesOrderParams) {
  return request.put(`/sales-orders/${id}`, params)
}

export function deleteSalesOrder(id: number) {
  return request.delete(`/sales-orders/${id}`)
}

export function confirmSalesOrder(id: number) {
  return request.post(`/sales-orders/${id}/confirm`)
}

export function shipSalesOrder(id: number) {
  return request.post(`/sales-orders/${id}/ship`)
}

export function completeSalesOrder(id: number) {
  return request.post(`/sales-orders/${id}/complete`)
}

export function createSalesItem(orderId: number, params: CreateSalesItemParams) {
  return request.post<any, SalesOrderItemRecord>(`/sales-orders/${orderId}/items`, params)
}

export function deleteSalesItem(itemId: number) {
  return request.delete(`/sales-orders/items/${itemId}`)
}

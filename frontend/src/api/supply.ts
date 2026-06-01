import request from './request'

// ===== Query Params =====
export interface SupplierQuery {
  page?: number
  pageSize?: number
  keyword?: string
  type?: number
  status?: number
}

export interface MaterialQuery {
  page?: number
  pageSize?: number
  keyword?: string
  category?: number
}

export interface PurchaseOrderQuery {
  page?: number
  pageSize?: number
  keyword?: string
  supplierId?: number
  status?: number
}

// ===== Supplier =====
export interface SupplierItem {
  id: number
  code: string
  name: string
  contactPerson?: string
  phone?: string
  address?: string
  type: number
  typeName?: string
  status: number
  statusName?: string
  remark?: string
  ratings: SupplierRatingItem[]
  ratingCount: number
  createdAt: string
}

export interface SupplierRatingItem {
  id: number
  supplierId: number
  qualityScore: number
  deliveryScore: number
  serviceScore: number
  content?: string
  ratingDate: string
  createdAt: string
}

export interface CreateSupplierParams {
  code: string
  name: string
  contactPerson?: string
  phone?: string
  address?: string
  type: number
  remark?: string
}

export interface UpdateSupplierParams extends CreateSupplierParams {
  status: number
}

export interface CreateRatingParams {
  qualityScore: number
  deliveryScore: number
  serviceScore: number
  content?: string
}

export function getSuppliers(query: SupplierQuery) {
  return request.get<any, { items: SupplierItem[]; total: number; page: number; pageSize: number }>('/suppliers', { params: query })
}

export function getSupplier(id: number) {
  return request.get<any, SupplierItem>(`/suppliers/${id}`)
}

export function createSupplier(params: CreateSupplierParams) {
  return request.post('/suppliers', params)
}

export function updateSupplier(id: number, params: UpdateSupplierParams) {
  return request.put(`/suppliers/${id}`, params)
}

export function deleteSupplier(id: number) {
  return request.delete(`/suppliers/${id}`)
}

export function createRating(supplierId: number, params: CreateRatingParams) {
  return request.post<any, SupplierRatingItem>(`/suppliers/${supplierId}/ratings`, params)
}

export function deleteRating(ratingId: number) {
  return request.delete(`/suppliers/ratings/${ratingId}`)
}

// ===== Material =====
export interface MaterialItem {
  id: number
  code: string
  name: string
  category: number
  categoryName?: string
  spec?: string
  unit?: string
  referencePrice?: number
  remark?: string
  createdAt: string
}

export interface CreateMaterialParams {
  code: string
  name: string
  category: number
  spec?: string
  unit?: string
  referencePrice?: number
  remark?: string
}

export interface UpdateMaterialParams extends CreateMaterialParams {}

export function getMaterials(query: MaterialQuery) {
  return request.get<any, { items: MaterialItem[]; total: number; page: number; pageSize: number }>('/materials', { params: query })
}

export function createMaterial(params: CreateMaterialParams) {
  return request.post('/materials', params)
}

export function updateMaterial(id: number, params: UpdateMaterialParams) {
  return request.put(`/materials/${id}`, params)
}

export function deleteMaterial(id: number) {
  return request.delete(`/materials/${id}`)
}

// ===== Purchase Order =====
export interface PurchaseOrderItem {
  id: number
  purchaseOrderId: number
  productSKUId?: number
  skuName?: string
  materialId?: number
  materialName?: string
  quantity: number
  unitPrice: number
  amount: number
  receivedQuantity: number
  createdAt: string
}

export interface PurchaseOrderRecord {
  id: number
  orderNo: string
  supplierId: number
  supplierName?: string
  type: number
  typeName?: string
  totalAmount: number
  status: number
  statusName?: string
  deliveryDate?: string
  remark?: string
  items: PurchaseOrderItem[]
  createdAt: string
}

export interface CreatePurchaseOrderParams {
  supplierId: number
  type: number
  deliveryDate?: string
  remark?: string
}

export interface UpdatePurchaseOrderParams {
  supplierId: number
  deliveryDate?: string
  remark?: string
}

export interface CreateOrderItemParams {
  productSKUId?: number
  materialId?: number
  quantity: number
  unitPrice: number
}

export interface ReceiveItemParams {
  itemId: number
  receivedQuantity: number
}

export function getPurchaseOrders(query: PurchaseOrderQuery) {
  return request.get<any, { items: PurchaseOrderRecord[]; total: number; page: number; pageSize: number }>('/purchase-orders', { params: query })
}

export function getPurchaseOrder(id: number) {
  return request.get<any, PurchaseOrderRecord>(`/purchase-orders/${id}`)
}

export function createPurchaseOrder(params: CreatePurchaseOrderParams) {
  return request.post<any, PurchaseOrderRecord>('/purchase-orders', params)
}

export function updatePurchaseOrder(id: number, params: UpdatePurchaseOrderParams) {
  return request.put(`/purchase-orders/${id}`, params)
}

export function deletePurchaseOrder(id: number) {
  return request.delete(`/purchase-orders/${id}`)
}

export function createOrderItem(orderId: number, params: CreateOrderItemParams) {
  return request.post<any, PurchaseOrderItem>(`/purchase-orders/${orderId}/items`, params)
}

export function deleteOrderItem(itemId: number) {
  return request.delete(`/purchase-orders/items/${itemId}`)
}

export function submitPurchaseOrder(id: number) {
  return request.post(`/purchase-orders/${id}/submit`)
}

export function receivePurchaseOrder(id: number, items: ReceiveItemParams[]) {
  return request.post(`/purchase-orders/${id}/receive`, { items })
}

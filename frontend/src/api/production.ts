import request from './request'

// ===== Query Params =====
export interface WorkshopQuery {
  page?: number
  pageSize?: number
  keyword?: string
}

export interface ProductionOrderQuery {
  page?: number
  pageSize?: number
  keyword?: string
  workshopId?: number
  status?: number
}

// ===== Workshop =====
export interface WorkshopItem {
  id: number
  name: string
  manager?: string
  type?: string
  address?: string
  remark?: string
  createdAt: string
}

export interface CreateWorkshopParams {
  name: string
  manager?: string
  type?: string
  address?: string
  remark?: string
}

export interface UpdateWorkshopParams extends CreateWorkshopParams {}

export function getWorkshops(query: WorkshopQuery) {
  return request.get<any, { items: WorkshopItem[]; total: number; page: number; pageSize: number }>('/workshops', { params: query })
}

export function createWorkshop(params: CreateWorkshopParams) {
  return request.post('/workshops', params)
}

export function updateWorkshop(id: number, params: UpdateWorkshopParams) {
  return request.put(`/workshops/${id}`, params)
}

export function deleteWorkshop(id: number) {
  return request.delete(`/workshops/${id}`)
}

// ===== Production Step =====
export interface ProductionStepItem {
  id: number
  name: string
  sortOrder: number
  standardHours: number
  description?: string
  createdAt: string
}

export interface CreateStepParams {
  name: string
  sortOrder: number
  standardHours: number
  description?: string
}

export interface UpdateStepParams extends CreateStepParams {}

export function getSteps() {
  return request.get<any, ProductionStepItem[]>('/production-steps')
}

export function createStep(params: CreateStepParams) {
  return request.post('/production-steps', params)
}

export function updateStep(id: number, params: UpdateStepParams) {
  return request.put(`/production-steps/${id}`, params)
}

export function deleteStep(id: number) {
  return request.delete(`/production-steps/${id}`)
}

// ===== Production Progress =====
export interface ProductionProgressItem {
  id: number
  productionOrderId: number
  productionStepId: number
  stepName?: string
  completedQty: number
  operatorId?: number
  operatorName?: string
  createdAt: string
}

export interface CreateProgressParams {
  productionStepId: number
  completedQty: number
  operatorId?: number
}

// ===== Production Order =====
export interface ProductionOrderItem {
  id: number
  orderNo: string
  productSKUId: number
  skuName?: string
  workshopId: number
  workshopName?: string
  quantity: number
  producedQty: number
  defectQty: number
  planDate?: string
  status: number
  statusName?: string
  remark?: string
  progresses: ProductionProgressItem[]
  createdAt: string
}

export interface CreateProductionOrderParams {
  productSKUId: number
  workshopId: number
  quantity: number
  planDate?: string
  remark?: string
}

export interface UpdateProductionOrderParams {
  workshopId: number
  quantity: number
  planDate?: string
  remark?: string
}

export function getProductionOrders(query: ProductionOrderQuery) {
  return request.get<any, { items: ProductionOrderItem[]; total: number; page: number; pageSize: number }>('/production-orders', { params: query })
}

export function getProductionOrder(id: number) {
  return request.get<any, ProductionOrderItem>(`/production-orders/${id}`)
}

export function createProductionOrder(params: CreateProductionOrderParams) {
  return request.post<any, ProductionOrderItem>('/production-orders', params)
}

export function updateProductionOrder(id: number, params: UpdateProductionOrderParams) {
  return request.put(`/production-orders/${id}`, params)
}

export function deleteProductionOrder(id: number) {
  return request.delete(`/production-orders/${id}`)
}

export function startProductionOrder(id: number) {
  return request.post(`/production-orders/${id}/start`)
}

export function completeProductionOrder(id: number) {
  return request.post(`/production-orders/${id}/complete`)
}

export function recordProgress(orderId: number, params: CreateProgressParams) {
  return request.post(`/production-orders/${orderId}/progress`, params)
}

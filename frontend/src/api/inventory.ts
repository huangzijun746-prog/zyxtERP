import request from './request'

// ===== Types =====

export interface InventoryQuery {
  page?: number
  pageSize?: number
  warehouseId?: number
  categoryId?: number
  keyword?: string
  lowStockOnly?: boolean
}

export interface InventoryItem {
  id: number
  warehouseId: number
  warehouseName?: string
  productSKUId: number
  skuCode?: string
  productCode?: string
  productName?: string
  colorName?: string
  sizeName?: string
  categoryName?: string
  quantity: number
  lockedQuantity: number
  availableQuantity: number
  minStock?: number
  isLowStock: boolean
  createdAt: string
}

export interface TransactionQuery {
  page?: number
  pageSize?: number
  warehouseId?: number
  skuId?: number
  type?: number
  startDate?: string
  endDate?: string
}

export interface TransactionItem {
  id: number
  warehouseId: number
  warehouseName?: string
  productSKUId: number
  skuCode?: string
  productName?: string
  colorName?: string
  sizeName?: string
  type: number
  typeName?: string
  quantity: number
  beforeQuantity: number
  afterQuantity: number
  referenceNo?: string
  remark?: string
  createdAt: string
}

export interface StockInParams {
  warehouseId: number
  productSKUId: number
  quantity: number
  referenceNo?: string
  remark?: string
}

export interface StockOutParams {
  warehouseId: number
  productSKUId: number
  quantity: number
  referenceNo?: string
  remark?: string
}

export interface TransferParams {
  fromWarehouseId: number
  toWarehouseId: number
  productSKUId: number
  quantity: number
  remark?: string
}

export interface CheckItem {
  id: number
  checkId: number
  productSKUId: number
  skuCode?: string
  productName?: string
  colorName?: string
  sizeName?: string
  bookQuantity: number
  actualQuantity: number
  difference: number
  remark?: string
}

export interface CheckRecord {
  id: number
  checkNo: string
  warehouseId: number
  warehouseName?: string
  status: number
  statusName?: string
  remark?: string
  completedAt?: string
  items: CheckItem[]
  createdAt: string
}

export interface CheckQuery {
  page?: number
  pageSize?: number
  warehouseId?: number
  status?: number
}

export interface CreateCheckParams {
  warehouseId: number
  remark?: string
}

export interface CreateCheckItemParams {
  productSKUId: number
  bookQuantity: number
  actualQuantity: number
  remark?: string
}

export interface WarehouseItem {
  id: number
  name: string
  code?: string
  address?: string
  type: number
  typeName?: string
  createdAt: string
}

export interface CreateWarehouseParams {
  name: string
  code?: string
  address?: string
  type: number
}

export interface UpdateWarehouseParams extends CreateWarehouseParams {}

// ===== Inventory API =====

export function getStockList(query: InventoryQuery) {
  return request.get<any, { items: InventoryItem[]; total: number; page: number; pageSize: number }>('/inventory/stock', { params: query })
}

export function getStockDetail(warehouseId: number, skuId: number) {
  return request.get<any, InventoryItem>(`/inventory/stock/${warehouseId}/${skuId}`)
}

// Transactions
export function getTransactions(query: TransactionQuery) {
  return request.get<any, { items: TransactionItem[]; total: number; page: number; pageSize: number }>('/inventory/transactions', { params: query })
}

export function stockIn(params: StockInParams) {
  return request.post('/inventory/stock-in', params)
}

export function stockOut(params: StockOutParams) {
  return request.post('/inventory/stock-out', params)
}

export function transfer(params: TransferParams) {
  return request.post('/inventory/transfer', params)
}

// Checks
export function getChecks(query: CheckQuery) {
  return request.get<any, { items: CheckRecord[]; total: number; page: number; pageSize: number }>('/inventory/checks', { params: query })
}

export function getCheck(id: number) {
  return request.get<any, CheckRecord>(`/inventory/checks/${id}`)
}

export function createCheck(params: CreateCheckParams) {
  return request.post('/inventory/checks', params)
}

export function addCheckItem(checkId: number, params: CreateCheckItemParams) {
  return request.post(`/inventory/checks/${checkId}/items`, params)
}

export function completeCheck(checkId: number) {
  return request.post(`/inventory/checks/${checkId}/complete`)
}

// Warehouses
export function getWarehouses(query?: { page?: number; pageSize?: number; keyword?: string }) {
  return request.get<any, { items: WarehouseItem[]; total: number; page: number; pageSize: number }>('/warehouses', { params: query })
}

export function createWarehouse(params: CreateWarehouseParams) {
  return request.post('/warehouses', params)
}

export function updateWarehouse(id: number, params: UpdateWarehouseParams) {
  return request.put(`/warehouses/${id}`, params)
}

export function deleteWarehouse(id: number) {
  return request.delete(`/warehouses/${id}`)
}

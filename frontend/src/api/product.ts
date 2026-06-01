import request from './request'

// ===== Types =====

export interface ProductQuery {
  page?: number
  pageSize?: number
  keyword?: string
  categoryId?: number
  season?: number
  style?: number
  status?: number
}

export interface ProductItem {
  id: number
  code: string
  name: string
  categoryId: number
  categoryName?: string
  brand?: string
  season: number
  seasonName?: string
  style: number
  styleName?: string
  material?: string
  tagPrice?: number
  images?: string
  description?: string
  status: number
  statusName?: string
  skus: SKUItem[]
  createdAt: string
}

export interface SKUItem {
  id: number
  productId: number
  colorId: number
  colorName?: string
  colorHex?: string
  sizeId: number
  sizeName?: string
  barcode?: string
  skuCode?: string
  retailPrice: number
  costPrice?: number
  createdAt: string
}

export interface CreateProductParams {
  code: string
  name: string
  categoryId: number
  brand?: string
  season: number
  style: number
  material?: string
  tagPrice?: number
  images?: string
  description?: string
}

export interface UpdateProductParams extends CreateProductParams {}

export interface CreateSKUParams {
  productId: number
  colorId: number
  sizeId: number
  barcode?: string
  skuCode?: string
  retailPrice: number
  costPrice?: number
}

export interface CategoryItem {
  id: number
  name: string
  code?: string
  parentId?: number
  sort: number
  description?: string
  children: CategoryItem[]
  productCount: number
  createdAt: string
}

export interface CreateCategoryParams {
  name: string
  code?: string
  parentId?: number
  sort: number
  description?: string
}

export interface UpdateCategoryParams extends CreateCategoryParams {}

export interface ColorItem {
  id: number
  name: string
  hexCode?: string
  sort: number
  createdAt: string
}

export interface CreateColorParams {
  name: string
  hexCode?: string
  sort: number
}

export interface UpdateColorParams extends CreateColorParams {}

export interface SizeItem {
  id: number
  name: string
  sort: number
  sizeGroup?: string
  createdAt: string
}

export interface CreateSizeParams {
  name: string
  sort: number
  sizeGroup?: string
}

export interface UpdateSizeParams extends CreateSizeParams {}

// ===== Product API =====

export function getProducts(query: ProductQuery) {
  return request.get<any, { items: ProductItem[]; total: number; page: number; pageSize: number }>('/products', { params: query })
}

export function getProduct(id: number) {
  return request.get<any, ProductItem>(`/products/${id}`)
}

export function createProduct(params: CreateProductParams) {
  return request.post('/products', params)
}

export function updateProduct(id: number, params: UpdateProductParams) {
  return request.put(`/products/${id}`, params)
}

export function deleteProduct(id: number) {
  return request.delete(`/products/${id}`)
}

// SKU
export function getSKUs(productId: number) {
  return request.get<any, SKUItem[]>(`/products/${productId}/skus`)
}

export function createSKU(params: CreateSKUParams) {
  return request.post('/product-skus', params)
}

export function deleteSKU(skuId: number) {
  return request.delete(`/product-skus/${skuId}`)
}

// Category
export function getCategories() {
  return request.get<any, CategoryItem[]>('/categories')
}

export function createCategory(params: CreateCategoryParams) {
  return request.post('/categories', params)
}

export function updateCategory(id: number, params: UpdateCategoryParams) {
  return request.put(`/categories/${id}`, params)
}

export function deleteCategory(id: number) {
  return request.delete(`/categories/${id}`)
}

// Color
export function getColors(query?: { page?: number; pageSize?: number; keyword?: string }) {
  return request.get<any, { items: ColorItem[]; total: number }>('/colors', { params: query })
}

export function createColor(params: CreateColorParams) {
  return request.post('/colors', params)
}

export function updateColor(id: number, params: UpdateColorParams) {
  return request.put(`/colors/${id}`, params)
}

export function deleteColor(id: number) {
  return request.delete(`/colors/${id}`)
}

// Size
export function getSizes(query?: { page?: number; pageSize?: number; keyword?: string }) {
  return request.get<any, { items: SizeItem[]; total: number }>('/sizes', { params: query })
}

export function createSize(params: CreateSizeParams) {
  return request.post('/sizes', params)
}

export function updateSize(id: number, params: UpdateSizeParams) {
  return request.put(`/sizes/${id}`, params)
}

export function deleteSize(id: number) {
  return request.delete(`/sizes/${id}`)
}

// Upload
export function uploadImage(file: File) {
  const formData = new FormData()
  formData.append('file', file)
  return request.post<any, string>('/products/upload-image', formData, {
    headers: { 'Content-Type': 'multipart/form-data' }
  })
}

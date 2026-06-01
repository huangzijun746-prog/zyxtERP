import request from './request'

// ===== Query =====
export interface DesignDraftQuery {
  page?: number
  pageSize?: number
  keyword?: string
  season?: number
  status?: number
}

// ===== Sample =====
export interface SampleItem {
  id: number
  designDraftId: number
  images?: string
  sizeName?: string
  material?: string
  comments?: string
  status: number
  statusName?: string
  createdAt: string
}

export interface CreateSampleParams {
  images?: string
  sizeName?: string
  material?: string
  comments?: string
}

export interface UpdateSampleStatusParams {
  status: number
}

// ===== Design Draft =====
export interface DesignDraftItem {
  id: number
  styleNo: string
  name: string
  designerId: number
  designerName?: string
  season: number
  seasonName?: string
  series?: string
  images?: string
  description?: string
  status: number
  statusName?: string
  remark?: string
  samples: SampleItem[]
  createdAt: string
}

export interface CreateDesignDraftParams {
  styleNo: string
  name: string
  designerId: number
  season: number
  series?: string
  images?: string
  description?: string
  remark?: string
}

export interface UpdateDesignDraftParams extends CreateDesignDraftParams {}

// ===== Design Draft APIs =====
export function getDesignDrafts(query: DesignDraftQuery) {
  return request.get<any, { items: DesignDraftItem[]; total: number; page: number; pageSize: number }>('/designs', { params: query })
}

export function getDesignDraft(id: number) {
  return request.get<any, DesignDraftItem>(`/designs/${id}`)
}

export function createDesignDraft(params: CreateDesignDraftParams) {
  return request.post<any, DesignDraftItem>('/designs', params)
}

export function updateDesignDraft(id: number, params: UpdateDesignDraftParams) {
  return request.put(`/designs/${id}`, params)
}

export function deleteDesignDraft(id: number) {
  return request.delete(`/designs/${id}`)
}

// Status transitions
export function submitForReview(id: number) {
  return request.post(`/designs/${id}/submit`)
}

export function approveDraft(id: number) {
  return request.post(`/designs/${id}/approve`)
}

export function markSampled(id: number) {
  return request.post(`/designs/${id}/sample`)
}

export function markInProduction(id: number) {
  return request.post(`/designs/${id}/produce`)
}

// ===== Sample APIs =====
export function createSample(draftId: number, params: CreateSampleParams) {
  return request.post<any, SampleItem>(`/designs/${draftId}/samples`, params)
}

export function updateSampleStatus(sampleId: number, params: UpdateSampleStatusParams) {
  return request.put(`/designs/samples/${sampleId}/status`, params)
}

export function deleteSample(sampleId: number) {
  return request.delete(`/designs/samples/${sampleId}`)
}

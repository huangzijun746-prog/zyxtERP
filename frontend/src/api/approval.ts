import request from './request'

export interface ApprovalItem {
  id: number
  title: string
  type: number
  content?: string
  applicantId: number
  applicantName?: string
  applicantAvatar?: string
  departmentId: number
  departmentName?: string
  status: number
  currentStep: number
  totalSteps: number
  submittedAt: string
  completedAt?: string
  remark?: string
  attachments?: string
  steps: ApprovalStep[]
  records: ApprovalRecord[]
  createdAt: string
}

export interface ApprovalStep {
  id: number
  approvalId: number
  stepOrder: number
  approverId: number
  approverName?: string
  approverAvatar?: string
  status: number
  comment?: string
  operatedAt?: string
  transferToId?: number
  transferToName?: string
}

export interface ApprovalRecord {
  id: number
  approvalId: number
  stepOrder: number
  operatorId: number
  operatorName?: string
  operatorAvatar?: string
  action: number
  comment?: string
  operatedAt: string
}

export interface ApprovalQuery {
  page?: number
  pageSize?: number
  keyword?: string
  status?: number
  type?: number
  applicantId?: number
  departmentId?: number
  pending?: boolean
}

export interface PageResult<T> {
  items: T[]
  total: number
  page: number
  pageSize: number
  totalPages: number
}

export interface CreateApprovalParams {
  title: string
  type: number
  content?: string
  departmentId: number
  remark?: string
  attachments?: string
  steps: { stepOrder: number; approverId: number }[]
}

export function getApprovalList(query: ApprovalQuery) {
  return request.get<any, PageResult<ApprovalItem>>('/approvals', { params: query })
}

export function getApproval(id: number) {
  return request.get<any, ApprovalItem>(`/approvals/${id}`)
}

export function createApproval(params: CreateApprovalParams) {
  return request.post('/approvals', params)
}

export function approveApproval(id: number, comment?: string) {
  return request.put(`/approvals/${id}/approve`, { comment })
}

export function rejectApproval(id: number, comment?: string) {
  return request.put(`/approvals/${id}/reject`, { comment })
}

export function transferApproval(id: number, transferToId: number, comment?: string) {
  return request.put(`/approvals/${id}/transfer`, { transferToId, comment })
}

export function getPendingApprovals(query?: ApprovalQuery) {
  return request.get<any, PageResult<ApprovalItem>>('/approvals/pending', { params: query })
}

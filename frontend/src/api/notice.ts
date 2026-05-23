import request from './request'

export interface NoticeItem {
  id: number
  title: string
  content: string
  summary?: string
  publisherId: number
  publisherName?: string
  type: number
  level: number
  publishScope: number
  isTop: boolean
  topExpireAt?: string
  publishedAt?: string
  attachments?: string
  readerCount: number
  readCount: number
  createdAt: string
}

export interface NoticeReader {
  userId: number
  username?: string
  avatar?: string
  readAt?: string
}

export interface NoticeQuery {
  page?: number
  pageSize?: number
  keyword?: string
  type?: number
  level?: number
  isTop?: boolean
  startDate?: string
  endDate?: string
}

export interface CreateNoticeParams {
  title: string
  content: string
  summary?: string
  type?: number
  level?: number
  publishScope: number
  isTop?: boolean
  topExpireAt?: string
  attachments?: string
  scopes?: { targetType: number; targetId: number }[]
}

export interface PageResult<T> {
  items: T[]
  total: number
  page: number
  pageSize: number
  totalPages: number
}

export function getNoticeList(query: NoticeQuery) {
  return request.get<any, PageResult<NoticeItem>>('/notices', { params: query })
}

export function getNotice(id: number) {
  return request.get<any, NoticeItem>(`/notices/${id}`)
}

export function createNotice(params: CreateNoticeParams) {
  return request.post('/notices', params)
}

export function updateNotice(id: number, params: Partial<CreateNoticeParams>) {
  return request.put(`/notices/${id}`, params)
}

export function deleteNotice(id: number) {
  return request.delete(`/notices/${id}`)
}

export function markAsRead(id: number) {
  return request.put(`/notices/${id}/read`)
}

export function getNoticeReaders(id: number) {
  return request.get<any, NoticeReader[]>(`/notices/${id}/readers`)
}

export function getUnreadNotices() {
  return request.get<any, NoticeItem[]>('/notices/unread')
}

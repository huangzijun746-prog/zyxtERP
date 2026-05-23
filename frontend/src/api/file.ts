import request from './request'

export interface FileItem {
  id: number
  fileName: string
  storedName: string
  fileSize: number
  contentType?: string
  extension?: string
  folderId?: number
  folderName?: string
  uploaderId: number
  uploaderName?: string
  isPublic: boolean
  downloadCount: number
  md5Hash?: string
  versionCount: number
  fileSizeDisplay?: string
  createdAt: string
}

export interface FileVersionItem {
  id: number
  versionNumber: number
  fileSize: number
  uploaderId: number
  uploaderName?: string
  comment?: string
  fileSizeDisplay?: string
  createdAt: string
}

export interface FolderItem {
  id: number
  name: string
  parentId?: number
  ownerType: number
  ownerId: number
  fileCount: number
  children: FolderItem[]
  createdAt: string
}

export interface FileQuery {
  page?: number
  pageSize?: number
  keyword?: string
  folderId?: number
}

export interface FolderQuery {
  parentId?: number
  ownerType?: number
  ownerId?: number
}

export interface PageResult<T> {
  items: T[]
  total: number
  page: number
  pageSize: number
  totalPages: number
}

export function getFileList(query: FileQuery) {
  return request.get<any, PageResult<FileItem>>('/files', { params: query })
}

export function getFileInfo(id: number) {
  return request.get<any, FileItem>(`/files/${id}`)
}

export function uploadFile(file: File, folderId?: number) {
  const formData = new FormData()
  formData.append('file', file)
  return request.post(`/files/upload?folderId=${folderId || ''}`, formData, {
    headers: { 'Content-Type': 'multipart/form-data' },
  })
}

export function uploadChunk(
  chunk: Blob,
  fileName: string,
  uploadId: string,
  chunkIndex: number,
  totalChunks: number,
  folderId?: number
) {
  const formData = new FormData()
  formData.append('chunk', chunk)
  formData.append('fileName', fileName)
  formData.append('uploadId', uploadId)
  formData.append('chunkIndex', String(chunkIndex))
  formData.append('totalChunks', String(totalChunks))
  if (folderId) formData.append('folderId', String(folderId))
  return request.post('/files/upload/chunk', formData, {
    headers: { 'Content-Type': 'multipart/form-data' },
  })
}

export function getDownloadUrl(id: number) {
  return `/api/v1/files/${id}/download`
}

export function getPreviewUrl(id: number) {
  return `/api/v1/files/${id}/preview`
}

export function deleteFile(id: number) {
  return request.delete(`/files/${id}`)
}

export function getFileVersions(id: number) {
  return request.get<any, FileVersionItem[]>(`/files/${id}/versions`)
}

export function getFolders(query: FolderQuery) {
  return request.get<any, FolderItem[]>('/files/folders', { params: query })
}

export function createFolder(params: { name: string; parentId?: number; ownerType: number; ownerId: number }) {
  return request.post('/files/folders', params)
}

export function updateFolder(id: number, params: { name: string }) {
  return request.put(`/files/folders/${id}`, params)
}

export function deleteFolder(id: number) {
  return request.delete(`/files/folders/${id}`)
}

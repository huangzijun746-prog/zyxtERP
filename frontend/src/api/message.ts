import request from './request'

export interface MessageItem {
  id: number
  senderId: number
  senderName: string
  senderAvatar?: string
  receiverId?: number
  receiverName?: string
  content: string
  contentType: string
  isRead: boolean
  readAt?: string
  sentAt: string
}

export interface Conversation {
  peerId: number
  peerName: string
  peerAvatar?: string
  lastMessage?: string
  lastMessageAt: string
  unreadCount: number
}

export function sendMessage(data: { receiverId?: number; content: string; contentType?: string }) {
  return request.post<any, MessageItem>('/messages', data)
}

export function getConversation(peerId: number, page = 1, pageSize = 50) {
  return request.get('/messages/conversation/' + peerId, { params: { page, pageSize } })
}

export function getConversations() {
  return request.get<any, Conversation[]>('/messages/conversations')
}

export function markRead(messageId: number) {
  return request.put(`/messages/${messageId}/read`)
}

export function getUnreadCount() {
  return request.get<any, number>('/messages/unread-count')
}

<template>
  <div class="chat-page">
    <div class="chat-container">
      <!-- Sidebar: conversations -->
      <div class="chat-sidebar">
        <div class="sidebar-header">
          <h3>消息</h3>
        </div>
        <div class="conversation-list">
          <div
            v-for="conv in conversations"
            :key="conv.peerId"
            class="conv-item"
            :class="{ active: activePeerId === conv.peerId }"
            @click="openConversation(conv.peerId)"
          >
            <el-avatar :size="40">{{ conv.peerName.charAt(0) }}</el-avatar>
            <div class="conv-info">
              <div class="conv-name">
                {{ conv.peerName }}
                <el-badge v-if="conv.unreadCount > 0" :value="conv.unreadCount" class="unread-badge" />
              </div>
              <div class="conv-last">{{ conv.lastMessage || '暂无消息' }}</div>
            </div>
            <div class="conv-time">{{ formatShort(conv.lastMessageAt) }}</div>
          </div>
          <el-empty v-if="!conversations.length" description="暂无会话" :image-size="60" />
        </div>
      </div>

      <!-- Main chat area -->
      <div class="chat-main">
        <template v-if="activePeerId">
          <div class="chat-header">
            <span>{{ activePeerName }}</span>
            <el-tag v-if="isPeerOnline" type="success" size="small" effect="dark">在线</el-tag>
            <el-tag v-else type="info" size="small">离线</el-tag>
          </div>
          <div class="chat-messages" ref="msgContainerRef">
            <div
              v-for="msg in messages"
              :key="msg.id"
              class="msg-item"
              :class="{ 'msg-self': msg.senderId === userId }"
            >
              <el-avatar :size="32">{{ msg.senderName.charAt(0) }}</el-avatar>
              <div class="msg-bubble">
                <div class="msg-sender">{{ msg.senderId === userId ? '我' : msg.senderName }}</div>
                <div class="msg-text" v-if="msg.contentType === 'Text'">{{ msg.content }}</div>
                <div class="msg-text dim" v-else-if="msg.contentType === 'Image'">[图片]</div>
                <div class="msg-text dim" v-else-if="msg.contentType === 'File'">[文件]</div>
                <div class="msg-text system" v-else>{{ msg.content }}</div>
                <div class="msg-time">{{ formatShort(msg.sentAt) }}</div>
              </div>
            </div>
          </div>
          <div class="chat-input-area">
            <el-input
              v-model="inputText"
              type="textarea"
              :rows="3"
              placeholder="输入消息..."
              @keydown.enter.exact.prevent="sendMsg"
            />
            <div class="input-actions">
              <span class="typing-hint" v-if="isPeerTyping">对方正在输入...</span>
              <el-button type="primary" :disabled="!inputText.trim()" @click="sendMsg">发送</el-button>
            </div>
          </div>
        </template>
        <el-empty v-else description="选择一个会话开始聊天" :image-size="80" class="no-chat" />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, nextTick, onMounted, onUnmounted } from 'vue'
import { getConversations, getConversation, sendMessage, markRead, type MessageItem, type Conversation } from '@/api/message'
import * as signalR from '@microsoft/signalr'

interface ChatMessage {
  id: number
  senderId: number
  senderName: string
  senderAvatar?: string
  receiverId?: number
  content: string
  contentType: string
  isRead: boolean
  sentAt: string
}

const userId = ref(1)
const conversations = ref<Conversation[]>([])
const messages = ref<ChatMessage[]>([])
const activePeerId = ref<number | null>(null)
const activePeerName = ref('')
const inputText = ref('')
const msgContainerRef = ref<HTMLDivElement>()
const isPeerOnline = ref(false)
const isPeerTyping = ref(false)
let typingTimer: ReturnType<typeof setTimeout> | null = null

let connection: signalR.HubConnection | null = null

onMounted(async () => {
  const convs = await getConversations()
  conversations.value = convs
  await initSignalR()
})

onUnmounted(() => {
  connection?.stop()
})

async function initSignalR() {
  const token = localStorage.getItem('access_token')
  connection = new signalR.HubConnectionBuilder()
    .withUrl('/hubs/chat', { accessTokenFactory: () => token || '' })
    .withAutomaticReconnect()
    .build()

  connection.on('ReceiveMessage', (msg: ChatMessage) => {
    if (activePeerId.value === msg.senderId) {
      messages.value.push(msg)
      scrollToBottom()
      connection?.invoke('MarkRead', msg.id)
    }
    refreshConversations()
  })

  connection.on('MessageSent', (msg: ChatMessage) => {
    messages.value.push(msg)
    scrollToBottom()
  })

  connection.on('UserOnline', (uid: number) => {
    if (uid === activePeerId.value) isPeerOnline.value = true
  })

  connection.on('UserOffline', (uid: number) => {
    if (uid === activePeerId.value) isPeerOnline.value = false
  })

  connection.on('UserTyping', (uid: number) => {
    if (uid === activePeerId.value) {
      isPeerTyping.value = true
      if (typingTimer) clearTimeout(typingTimer)
      typingTimer = setTimeout(() => { isPeerTyping.value = false }, 2000)
    }
  })

  connection.on('MessageRead', (msgId: number) => {
    const msg = messages.value.find(m => m.id === msgId)
    if (msg) msg.isRead = true
  })

  try { await connection.start() } catch { /* fallback to HTTP */ }
}

async function openConversation(peerId: number) {
  activePeerId.value = peerId
  const conv = conversations.value.find(c => c.peerId === peerId)
  activePeerName.value = conv?.peerName || ''

  const result = await getConversation(peerId)
  messages.value = result.items || []

  // Mark unread as read
  const unreadMsgs = messages.value.filter(m => m.senderId === peerId && !m.isRead)
  for (const m of unreadMsgs) {
    await markRead(m.id)
    m.isRead = true
    connection?.invoke('MarkRead', m.id)
  }

  await nextTick()
  scrollToBottom()
  refreshConversations()
}

async function sendMsg() {
  const text = inputText.value.trim()
  if (!text || !activePeerId.value) return
  inputText.value = ''

  if (connection?.state === signalR.HubConnectionState.Connected) {
    await connection.invoke('SendMessage', activePeerId.value, text)
  } else {
    const msg = await sendMessage({ receiverId: activePeerId.value, content: text })
    messages.value.push(msg as any)
    scrollToBottom()
  }
}

async function refreshConversations() {
  conversations.value = await getConversations()
}

function scrollToBottom() {
  nextTick(() => {
    if (msgContainerRef.value) {
      msgContainerRef.value.scrollTop = msgContainerRef.value.scrollHeight
    }
  })
}

function formatShort(t: string) {
  if (!t) return ''
  const d = new Date(t)
  const now = new Date()
  if (d.toDateString() === now.toDateString()) {
    return d.toLocaleTimeString('zh-CN', { hour: '2-digit', minute: '2-digit' })
  }
  return `${d.getMonth() + 1}/${d.getDate()} ${d.toLocaleTimeString('zh-CN', { hour: '2-digit', minute: '2-digit' })}`
}
</script>

<style lang="scss" scoped>
.chat-page {
  height: calc(100vh - 120px);
}

.chat-container {
  display: flex;
  height: 100%;
  background: #fff;
  border-radius: 8px;
  overflow: hidden;
  box-shadow: 0 2px 12px rgba(0,0,0,0.06);
}

.chat-sidebar {
  width: 300px;
  border-right: 1px solid #ebeef5;
  display: flex;
  flex-direction: column;
  .sidebar-header {
    padding: 16px;
    border-bottom: 1px solid #ebeef5;
    h3 { margin: 0; font-size: 16px; }
  }
}

.conversation-list {
  flex: 1;
  overflow-y: auto;
}
.conv-item {
  display: flex;
  align-items: center;
  padding: 12px 16px;
  cursor: pointer;
  gap: 12px;
  border-bottom: 1px solid #f5f5f5;
  &:hover { background: #f5f7fa; }
  &.active { background: #ecf5ff; }
  .conv-info {
    flex: 1; min-width: 0;
    .conv-name { font-weight: 500; display: flex; align-items: center; gap: 4px; }
    .conv-last { font-size: 12px; color: #909399; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
  }
  .conv-time { font-size: 11px; color: #c0c4cc; white-space: nowrap; }
}
.unread-badge { margin-left: 4px; }

.chat-main {
  flex: 1;
  display: flex;
  flex-direction: column;
  .chat-header {
    padding: 16px;
    border-bottom: 1px solid #ebeef5;
    font-weight: 600;
    display: flex;
    align-items: center;
    gap: 8px;
  }
}

.chat-messages {
  flex: 1;
  overflow-y: auto;
  padding: 16px;
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.msg-item {
  display: flex;
  gap: 10px;
  align-items: flex-start;
  max-width: 70%;
  &.msg-self {
    flex-direction: row-reverse;
    align-self: flex-end;
    .msg-bubble { background: #409EFF; color: #fff; }
    .msg-sender { text-align: right; }
    .msg-time { color: rgba(255,255,255,0.7); }
  }
}

.msg-bubble {
  background: #f0f2f5;
  border-radius: 8px;
  padding: 8px 12px;
  min-width: 60px;
  .msg-sender { font-size: 12px; color: #909399; margin-bottom: 4px; }
  .msg-text { font-size: 14px; word-break: break-all; }
  .msg-text.dim { color: #909399; font-style: italic; }
  .msg-text.system { color: #909399; font-size: 12px; }
  .msg-time { font-size: 10px; color: #c0c4cc; margin-top: 4px; text-align: right; }
}

.chat-input-area {
  padding: 12px 16px;
  border-top: 1px solid #ebeef5;
  .input-actions {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-top: 8px;
    .typing-hint { font-size: 12px; color: #909399; font-style: italic; }
  }
}

.no-chat {
  margin: auto;
}
</style>

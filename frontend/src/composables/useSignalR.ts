import { ref, onUnmounted } from 'vue'
import * as signalR from '@microsoft/signalr'

export function useSignalR(hubPath: string) {
  const connected = ref(false)
  const connection = ref<signalR.HubConnection | null>(null)

  async function connect(handlers?: Record<string, (...args: any[]) => void>) {
    const token = localStorage.getItem('access_token')
    connection.value = new signalR.HubConnectionBuilder()
      .withUrl(hubPath, { accessTokenFactory: () => token || '' })
      .withAutomaticReconnect()
      .build()

    if (handlers) {
      for (const [method, handler] of Object.entries(handlers)) {
        connection.value.on(method, handler)
      }
    }

    connection.value.onreconnecting(() => { connected.value = false })
    connection.value.onreconnected(() => { connected.value = true })

    try {
      await connection.value.start()
      connected.value = true
    } catch {
      connected.value = false
    }
  }

  async function invoke(method: string, ...args: any[]) {
    if (connection.value?.state === signalR.HubConnectionState.Connected) {
      return connection.value.invoke(method, ...args)
    }
    return null
  }

  function on(method: string, handler: (...args: any[]) => void) {
    connection.value?.on(method, handler)
  }

  function off(method: string) {
    connection.value?.off(method)
  }

  async function disconnect() {
    if (connection.value) {
      await connection.value.stop()
      connected.value = false
    }
  }

  onUnmounted(() => {
    disconnect()
  })

  return { connected, connection, connect, invoke, on, off, disconnect }
}

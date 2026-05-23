import { ref, onUnmounted } from 'vue'

export function useFullscreen() {
  const isFullscreen = ref(false)

  function handler() {
    isFullscreen.value = !!document.fullscreenElement
  }

  document.addEventListener('fullscreenchange', handler)

  async function toggle() {
    if (!document.fullscreenElement) {
      await document.documentElement.requestFullscreen()
    } else {
      await document.exitFullscreen()
    }
  }

  onUnmounted(() => {
    document.removeEventListener('fullscreenchange', handler)
  })

  return { isFullscreen, toggle }
}

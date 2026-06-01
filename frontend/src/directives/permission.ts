import type { Directive, DirectiveBinding } from 'vue'
import { usePermissionStore } from '@/stores/permission'

function check(el: HTMLElement, binding: DirectiveBinding) {
  const codes = binding.value
  if (!codes) return

  const store = usePermissionStore()
  const required = Array.isArray(codes) ? codes : [codes]

  const has = required.every((c: string) => store.hasPermission(c))
  if (!has) {
    el.parentNode?.removeChild(el)
  }
}

export const vPermission: Directive = {
  mounted(el, binding) {
    check(el, binding)
  },
}

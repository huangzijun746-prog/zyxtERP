import type { RouteRecordRaw } from 'vue-router'
import type { MenuInfo } from '@/types/entities'

// Map backend component path → Vue component (lazy import)
const modules: Record<string, () => Promise<any>> = {
  // Dashboard
  'dashboard/index': () => import('@/views/dashboard/DashboardView.vue'),
  'dashboard/DashboardView.vue': () => import('@/views/dashboard/DashboardView.vue'),

  // Organization
  'organization/departments/index': () => import('@/views/organization/DepartmentView.vue'),
  'organization/employees/index': () => import('@/views/organization/EmployeeView.vue'),
  'organization/contacts/index': () => import('@/views/organization/ContactsView.vue'),
  'organization/DepartmentView.vue': () => import('@/views/organization/DepartmentView.vue'),
  'organization/EmployeeView.vue': () => import('@/views/organization/EmployeeView.vue'),
  'organization/ContactsView.vue': () => import('@/views/organization/ContactsView.vue'),

  // Task
  'task/list/index.vue': () => import('@/views/task/list/index.vue'),
  'task/kanban/index.vue': () => import('@/views/task/kanban/index.vue'),
  'task/my-tasks/index.vue': () => import('@/views/task/my-tasks/index.vue'),
  'task/detail/index.vue': () => import('@/views/task/detail/index.vue'),

  // Approval
  'approval/list/index.vue': () => import('@/views/approval/list/index.vue'),
  'approval/pending/index.vue': () => import('@/views/approval/pending/index.vue'),
  'approval/detail/index.vue': () => import('@/views/approval/detail/index.vue'),

  // Notice
  'notice/list/index.vue': () => import('@/views/notice/list/index.vue'),
  'notice/publish/index.vue': () => import('@/views/notice/publish/index.vue'),
  'notice/detail/index.vue': () => import('@/views/notice/detail/index.vue'),

  // File
  'file/index.vue': () => import('@/views/file/index.vue'),

  // Log
  'log/operation/index.vue': () => import('@/views/log/operation/index.vue'),
  'log/login/index.vue': () => import('@/views/log/login/index.vue'),

  // Statistics
  'statistics/index.vue': () => import('@/views/statistics/index.vue'),

  // System
  'system/users/index.vue': () => import('@/views/system/users/index.vue'),
  'system/roles/index.vue': () => import('@/views/system/roles/index.vue'),
  'system/menus/index.vue': () => import('@/views/system/menus/index.vue'),

  // Attendance / Chat
  'attendance/index.vue': () => import('@/views/attendance/index.vue'),
  'chat/index.vue': () => import('@/views/chat/index.vue'),
}

function resolveComponent(componentPath?: string) {
  if (!componentPath) return undefined
  const normalized = componentPath.replace(/^\//, '')
  const candidates = [
    componentPath,
    normalized,
    `${normalized}.vue`,
    `${normalized}/index.vue`,
  ]
  for (const key of candidates) {
    if (modules[key]) return modules[key]
  }
  return undefined
}

export function menusToRoutes(menus: MenuInfo[]): RouteRecordRaw[] {
  const routes: RouteRecordRaw[] = []

  for (const menu of menus) {
    // Skip button-type menus
    if (menu.type === 'button') continue

    const route: RouteRecordRaw = {
      path: menu.path ?? '',
      name: menu.name,
      component: resolveComponent(menu.component),
      meta: {
        title: menu.name,
        icon: menu.icon,
        permission: menu.permission,
      },
      children: [],
    }

    if (menu.children?.length) {
      route.children = menusToRoutes(menu.children)
    }

    // Only add routes with valid component or children
    if (route.component || route.children?.length) {
      routes.push(route)
    }
  }

  return routes
}

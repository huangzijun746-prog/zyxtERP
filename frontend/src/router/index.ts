import { createRouter, createWebHistory, type RouteRecordRaw } from 'vue-router'
import { usePermissionStore } from '@/stores/permission'
import { menusToRoutes } from './dynamic'

const staticRoutes: RouteRecordRaw[] = [
  {
    path: '/',
    redirect: '/dashboard',
  },
  {
    path: '/auth',
    name: 'Auth',
    component: () => import('@/views/login/AuthView.vue'),
    meta: { title: '登录 / 注册' },
  },
  {
    path: '/',
    name: 'DefaultLayout',
    component: () => import('@/layouts/DefaultLayout.vue'),
    children: [
      {
        path: 'dashboard',
        name: 'Dashboard',
        component: () => import('@/views/dashboard/DashboardView.vue'),
        meta: { title: '工作台' },
      },
      // Organization
      {
        path: 'organization/departments',
        name: 'Departments',
        component: () => import('@/views/organization/DepartmentView.vue'),
        meta: { title: '部门管理' },
      },
      {
        path: 'organization/employees',
        name: 'Employees',
        component: () => import('@/views/organization/EmployeeView.vue'),
        meta: { title: '员工管理' },
      },
      {
        path: 'organization/contacts',
        name: 'Contacts',
        component: () => import('@/views/organization/ContactsView.vue'),
        meta: { title: '通讯录' },
      },
      // Approval
      {
        path: 'approval/list',
        name: 'ApprovalList',
        component: () => import('@/views/approval/list/index.vue'),
        meta: { title: '审批列表' },
      },
      {
        path: 'approval/pending',
        name: 'ApprovalPending',
        component: () => import('@/views/approval/pending/index.vue'),
        meta: { title: '待我审批' },
      },
      {
        path: 'approval/create',
        name: 'ApprovalCreate',
        component: () => import('@/views/approval/detail/index.vue'),
        meta: { title: '发起审批' },
      },
      {
        path: 'approval/detail/:id',
        name: 'ApprovalDetail',
        component: () => import('@/views/approval/detail/index.vue'),
        meta: { title: '审批详情' },
      },
      // Task
      {
        path: 'task/list',
        name: 'TaskList',
        component: () => import('@/views/task/list/index.vue'),
        meta: { title: '任务列表' },
      },
      {
        path: 'task/kanban',
        name: 'TaskKanban',
        component: () => import('@/views/task/kanban/index.vue'),
        meta: { title: '看板视图' },
      },
      {
        path: 'task/my-tasks',
        name: 'MyTasks',
        component: () => import('@/views/task/my-tasks/index.vue'),
        meta: { title: '我的任务' },
      },
      {
        path: 'task/detail/:id',
        name: 'TaskDetail',
        component: () => import('@/views/task/detail/index.vue'),
        meta: { title: '任务详情' },
      },
      // Notice
      {
        path: 'notice/list',
        name: 'NoticeList',
        component: () => import('@/views/notice/list/index.vue'),
        meta: { title: '公告列表' },
      },
      {
        path: 'notice/publish',
        name: 'NoticePublish',
        component: () => import('@/views/notice/publish/index.vue'),
        meta: { title: '发布公告' },
      },
      {
        path: 'notice/detail/:id',
        name: 'NoticeDetail',
        component: () => import('@/views/notice/detail/index.vue'),
        meta: { title: '公告详情' },
      },
      // File
      {
        path: 'file',
        name: 'FileShare',
        component: () => import('@/views/file/index.vue'),
        meta: { title: '文件共享' },
      },
      // Log
      {
        path: 'log/operation',
        name: 'OperationLog',
        component: () => import('@/views/log/operation/index.vue'),
        meta: { title: '操作日志' },
      },
      {
        path: 'log/login',
        name: 'LoginLog',
        component: () => import('@/views/log/login/index.vue'),
        meta: { title: '登录日志' },
      },
      // Attendance / Chat
      {
        path: 'attendance',
        name: 'Attendance',
        component: () => import('@/views/attendance/index.vue'),
        meta: { title: '考勤' },
      },
      {
        path: 'chat',
        name: 'Chat',
        component: () => import('@/views/chat/index.vue'),
        meta: { title: '消息' },
      },
      // Statistics
      {
        path: 'statistics/overview',
        name: 'Statistics',
        component: () => import('@/views/statistics/index.vue'),
        meta: { title: '数据统计' },
      },
      // Profile
      {
        path: 'profile',
        name: 'Profile',
        component: () => import('@/views/profile/index.vue'),
        meta: { title: '个人中心' },
      },
      // System
      {
        path: 'system/users',
        name: 'UserManage',
        component: () => import('@/views/system/users/index.vue'),
        meta: { title: '用户管理' },
      },
      {
        path: 'system/roles',
        name: 'RoleManage',
        component: () => import('@/views/system/roles/index.vue'),
        meta: { title: '角色管理' },
      },
      {
        path: 'system/menus',
        name: 'MenuManage',
        component: () => import('@/views/system/menus/index.vue'),
        meta: { title: '菜单管理' },
      },
      // Product
      {
        path: 'product/list',
        name: 'ProductList',
        component: () => import('@/views/product/ProductList.vue'),
        meta: { title: '商品列表' },
      },
      {
        path: 'product/detail/:id',
        name: 'ProductDetail',
        component: () => import('@/views/product/ProductDetail.vue'),
        meta: { title: '商品详情' },
      },
      {
        path: 'product/category',
        name: 'ProductCategories',
        component: () => import('@/views/product/CategoryView.vue'),
        meta: { title: '分类管理' },
      },
      {
        path: 'product/settings',
        name: 'ProductSettings',
        component: () => import('@/views/product/SettingsView.vue'),
        meta: { title: '颜色尺码' },
      },
      // Supply
      {
        path: 'supply/suppliers',
        name: 'SupplierList',
        component: () => import('@/views/supply/SupplierList.vue'),
        meta: { title: '供应商管理' },
      },
      {
        path: 'supply/supplier/:id',
        name: 'SupplierDetail',
        component: () => import('@/views/supply/SupplierDetail.vue'),
        meta: { title: '供应商详情' },
      },
      {
        path: 'supply/materials',
        name: 'MaterialList',
        component: () => import('@/views/supply/MaterialList.vue'),
        meta: { title: '物料管理' },
      },
      {
        path: 'supply/purchase/list',
        name: 'PurchaseList',
        component: () => import('@/views/supply/PurchaseList.vue'),
        meta: { title: '采购订单' },
      },
      {
        path: 'supply/purchase/:id',
        name: 'PurchaseDetail',
        component: () => import('@/views/supply/PurchaseDetail.vue'),
        meta: { title: '采购详情' },
      },
      // Production
      {
        path: 'production/orders',
        name: 'ProductionList',
        component: () => import('@/views/production/ProductionList.vue'),
        meta: { title: '生产工单' },
      },
      {
        path: 'production/order/:id',
        name: 'ProductionDetail',
        component: () => import('@/views/production/ProductionDetail.vue'),
        meta: { title: '工单详情' },
      },
      {
        path: 'production/workshops',
        name: 'WorkshopList',
        component: () => import('@/views/production/WorkshopList.vue'),
        meta: { title: '车间管理' },
      },
      // Sales
      {
        path: 'sales/customers',
        name: 'CustomerList',
        component: () => import('@/views/sales/CustomerList.vue'),
        meta: { title: '客户管理' },
      },
      {
        path: 'sales/orders',
        name: 'SalesList',
        component: () => import('@/views/sales/SalesList.vue'),
        meta: { title: '销售订单' },
      },
      {
        path: 'sales/order/:id',
        name: 'SalesDetail',
        component: () => import('@/views/sales/SalesDetail.vue'),
        meta: { title: '销售详情' },
      },
      // Design
      {
        path: 'design/drafts',
        name: 'DesignDraftList',
        component: () => import('@/views/design/DraftList.vue'),
        meta: { title: '设计稿' },
      },
      {
        path: 'design/draft/:id',
        name: 'DesignDraftDetail',
        component: () => import('@/views/design/DraftDetail.vue'),
        meta: { title: '设计稿详情' },
      },
      // Inventory
      {
        path: 'inventory/stock',
        name: 'StockView',
        component: () => import('@/views/inventory/StockView.vue'),
        meta: { title: '库存总览' },
      },
      {
        path: 'inventory/stock-in',
        name: 'StockIn',
        component: () => import('@/views/inventory/TransactionView.vue'),
        meta: { title: '入库管理' },
      },
      {
        path: 'inventory/stock-out',
        name: 'StockOut',
        component: () => import('@/views/inventory/TransactionView.vue'),
        meta: { title: '出库管理' },
      },
      {
        path: 'inventory/transfer',
        name: 'Transfer',
        component: () => import('@/views/inventory/TransactionView.vue'),
        meta: { title: '库存调拨' },
      },
      {
        path: 'inventory/check',
        name: 'CheckManage',
        component: () => import('@/views/inventory/CheckView.vue'),
        meta: { title: '盘点管理' },
      },
      {
        path: 'inventory/warehouse',
        name: 'WarehouseManage',
        component: () => import('@/views/inventory/WarehouseView.vue'),
        meta: { title: '仓库管理' },
      },
    ],
  },
]

const router = createRouter({
  history: createWebHistory(),
  routes: staticRoutes,
})

let dynamicAdded = false

export function addDynamicRoutes() {
  if (dynamicAdded) return

  const store = usePermissionStore()
  if (!store.menus.length) return

  const menuRoutes = menusToRoutes(store.menus)
  for (const route of menuRoutes) {
    if (router.hasRoute(route.name as string)) continue
    router.addRoute('DefaultLayout', route)
  }

  dynamicAdded = true
}

export function resetDynamicRoutes() {
  dynamicAdded = false
}

// Always-allowed paths (no menu required)
const alwaysAllowed = ['/dashboard', '/profile', '/']

function getAllMenuPaths(): { fullPaths: string[]; prefixes: string[] } {
  try {
    const raw = localStorage.getItem('user_info')
    if (!raw) return { fullPaths: [], prefixes: [] }
    const info = JSON.parse(raw)
    const menus = info.menus || []
    const fullPaths: string[] = []
    const prefixes: Set<string> = new Set()

    function walk(items: any[], parentPath: string) {
      for (const m of items) {
        const p = (m.path || '').replace(/^\/+|\/+$/g, '')
        if (m.type === 'Button') continue
        if (m.type === 'Directory') {
          const dirPath = parentPath ? `${parentPath}/${p}` : `/${p}`
          prefixes.add(dirPath)
          if (m.children?.length) walk(m.children, dirPath)
        } else if (m.type === 'Menu') {
          const full = parentPath ? `${parentPath}/${p}` : `/${p}`
          fullPaths.push(full)
        }
      }
    }
    walk(menus, '')
    return { fullPaths, prefixes: [...prefixes] }
  } catch { return { fullPaths: [], prefixes: [] } }
}

function isRouteAllowed(path: string): boolean {
  if (alwaysAllowed.includes(path)) return true
  const { fullPaths, prefixes } = getAllMenuPaths()
  if (!fullPaths.length && !prefixes.length) return true
  if (fullPaths.includes(path)) return true
  if (prefixes.includes(path)) return true
  if (prefixes.some(p => path.startsWith(p + '/'))) return true
  return false
}

// Auth guard
const whiteList = ['/auth']
router.beforeEach((to, _from, next) => {
  const token = localStorage.getItem('access_token')
  if (token) {
    if (to.path === '/auth') {
      next('/dashboard')
    } else {
      if (!dynamicAdded) {
        try { addDynamicRoutes() } catch { /* ignore */ }
      }
      if (isRouteAllowed(to.path)) {
        next()
      } else {
        next('/dashboard')
      }
    }
  } else {
    if (whiteList.includes(to.path)) {
      next()
    } else {
      next('/auth')
    }
  }
})

export default router

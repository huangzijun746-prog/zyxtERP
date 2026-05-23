import { createRouter, createWebHistory, type RouteRecordRaw } from 'vue-router'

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
    component: () => import('@/layouts/DefaultLayout.vue'),
    children: [
      {
        path: 'dashboard',
        name: 'Dashboard',
        component: () => import('@/views/dashboard/DashboardView.vue'),
        meta: { title: '工作台' },
      },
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
      // Task routes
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
        path: 'task/detail/create',
        name: 'TaskCreate',
        component: () => import('@/views/task/detail/index.vue'),
        meta: { title: '创建任务' },
      },
      {
        path: 'task/detail/:id',
        name: 'TaskDetail',
        component: () => import('@/views/task/detail/index.vue'),
        meta: { title: '任务详情' },
      },
      // Approval routes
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
      // Notice routes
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
        path: 'notice/publish/:id',
        name: 'NoticeEdit',
        component: () => import('@/views/notice/publish/index.vue'),
        meta: { title: '编辑公告' },
      },
      {
        path: 'notice/detail/:id',
        name: 'NoticeDetail',
        component: () => import('@/views/notice/detail/index.vue'),
        meta: { title: '公告详情' },
      },
      // File routes
      {
        path: 'file/manage',
        name: 'FileManage',
        component: () => import('@/views/file/index.vue'),
        meta: { title: '文件管理' },
      },
      // Log routes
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
      // Statistics routes
      {
        path: 'statistics/overview',
        name: 'Statistics',
        component: () => import('@/views/statistics/index.vue'),
        meta: { title: '数据统计' },
      },
      // Attendance routes
      {
        path: 'attendance',
        name: 'Attendance',
        component: () => import('@/views/attendance/index.vue'),
        meta: { title: '考勤打卡' },
      },
      // Chat routes
      {
        path: 'chat',
        name: 'Chat',
        component: () => import('@/views/chat/index.vue'),
        meta: { title: '即时通讯' },
      },
      // System routes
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
    ],
  },
]

const router = createRouter({
  history: createWebHistory(),
  routes: staticRoutes,
})

// Route guard
const whiteList = ['/auth']
router.beforeEach((to, _from, next) => {
  const token = localStorage.getItem('access_token')
  if (token) {
    if (to.path === '/auth') {
      next('/dashboard')
    } else {
      next()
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

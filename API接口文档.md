# 智能企业协同协作平台 — API 接口文档

## 一、接口规范

### 1.1 基础信息

| 项目 | 说明 |
|------|------|
| 协议 | HTTPS (开发环境 HTTP) |
| 域名 | `http://localhost:5000` (开发) |
| 前缀 | `/api/v1` |
| 认证 | Bearer Token (JWT) |
| 请求格式 | `application/json` |
| 文件上传 | `multipart/form-data` |
| 实时通信 | WebSocket (SignalR) |

### 1.2 统一响应体

所有接口返回如下 JSON 结构：

```json
{
  "code": 200,
  "message": "操作成功",
  "data": {},
  "timestamp": "2026-05-22T14:30:00Z"
}
```

**状态码规范**：

| code | 说明 |
|------|------|
| 200 | 成功 |
| 400 | 请求参数有误 |
| 401 | 未登录或 Token 过期 |
| 403 | 无权限访问 |
| 404 | 资源不存在 |
| 500 | 服务器内部错误 |

### 1.3 分页响应体

```json
{
  "code": 200,
  "message": "操作成功",
  "data": {
    "items": [],
    "total": 156,
    "page": 1,
    "pageSize": 20,
    "totalPages": 8
  },
  "timestamp": "2026-05-22T14:30:00Z"
}
```

### 1.4 请求头

```
Authorization: Bearer {access_token}
Content-Type: application/json
```

---

## 二、认证模块 `/api/v1/auth`

### 2.1 用户注册

**POST** `/api/v1/auth/register`

```
Body:
{
  "username": "zhangsan",
  "password": "Abc@123456",
  "confirmPassword": "Abc@123456",
  "email": "zhangsan@company.com",
  "phone": "13800138000"
}

Success 200:
{
  "code": 200,
  "message": "注册成功",
  "data": {
    "userId": 2,
    "username": "zhangsan"
  }
}

Error 400:
{
  "code": 400,
  "message": "用户名已存在"
}
```

**校验规则**：
- `username`：必填，4-20 字符，字母开头，字母数字下划线
- `password`：必填，8-20 字符，至少含大写字母、小写字母、数字
- `email`：选填，合法邮箱格式

### 2.2 用户登录

**POST** `/api/v1/auth/login`

```
Body:
{
  "username": "admin",
  "password": "admin123"
}

Success 200:
{
  "code": 200,
  "message": "登录成功",
  "data": {
    "accessToken": "eyJhbGciOiJIUzI1NiIs...",
    "refreshToken": "dGhpcyBpcyBhIHJlZnJl...",
    "expiresIn": 900,
    "user": {
      "id": 1,
      "username": "admin",
      "email": "admin@company.com",
      "avatar": "https://cdn.example.com/avatars/admin.png",
      "roles": ["admin"],
      "permissions": ["user:view", "user:create", "user:update", "user:delete", ...]
    }
  }
}

Error 400:
{
  "code": 400,
  "message": "用户名或密码错误"
}

Error 423:
{
  "code": 423,
  "message": "账户已被锁定，请30分钟后重试",
  "data": { "lockoutEnd": "2026-05-22T15:00:00Z" }
}
```

### 2.3 刷新令牌

**POST** `/api/v1/auth/refresh-token`

```
Body:
{
  "accessToken": "eyJhbGciOiJIUzI1NiIs...",
  "refreshToken": "dGhpcyBpcyBhIHJlZnJl..."
}

Success 200:
{
  "code": 200,
  "message": "令牌刷新成功",
  "data": {
    "accessToken": "eyJhbGciOiJIUzI1NiIs...",
    "refreshToken": "bmV3IHJlZnJlc2ggdG9r...",
    "expiresIn": 900
  }
}

Error 401:
{
  "code": 401,
  "message": "刷新令牌无效或已过期，请重新登录"
}
```

### 2.4 退出登录

**POST** `/api/v1/auth/logout`

```
Header: Authorization: Bearer {access_token}

Body:
{
  "refreshToken": "dGhpcyBpcyBhIHJlZnJl..."
}

Success 200:
{
  "code": 200,
  "message": "退出成功"
}
```

### 2.5 获取当前用户信息

**GET** `/api/v1/auth/current-user`

```
Header: Authorization: Bearer {access_token}

Success 200:
{
  "code": 200,
  "message": "操作成功",
  "data": {
    "id": 1,
    "username": "admin",
    "email": "admin@company.com",
    "phone": "13800138000",
    "avatar": "https://cdn.example.com/avatars/admin.png",
    "isActive": true,
    "employee": {
      "id": 1,
      "employeeNo": "EMP001",
      "name": "系统管理员",
      "departmentId": 1,
      "departmentName": "总公司",
      "position": "系统管理员"
    },
    "roles": ["admin"],
    "permissions": ["user:view", "user:create", ...]
  }
}
```

---

## 三、用户管理 `/api/v1/users`

> 权限要求：`user:view`、`user:create`、`user:update`、`user:delete`

### 3.1 用户列表

**GET** `/api/v1/users?page=1&pageSize=20&keyword=admin&status=1`

```
Success 200:
{
  "code": 200,
  "data": {
    "items": [
      {
        "id": 1,
        "username": "admin",
        "email": "admin@company.com",
        "phone": "13800138000",
        "avatar": "https://...",
        "isActive": true,
        "roles": ["超级管理员"],
        "lastLoginAt": "2026-05-22 09:30:00",
        "createdAt": "2026-01-01 00:00:00"
      }
    ],
    "total": 100,
    "page": 1,
    "pageSize": 20,
    "totalPages": 5
  }
}
```

### 3.2 用户详情

**GET** `/api/v1/users/{id}`

```
Success 200:
{
  "code": 200,
  "data": {
    "id": 1,
    "username": "admin",
    "email": "admin@company.com",
    "phone": "13800138000",
    "avatar": "https://...",
    "isActive": true,
    "employeeId": 1,
    "employeeName": "系统管理员",
    "roles": [
      { "id": 1, "name": "超级管理员", "code": "admin" }
    ],
    "createdAt": "2026-01-01T00:00:00Z",
    "updatedAt": "2026-05-22T09:00:00Z"
  }
}

Error 404:
{ "code": 404, "message": "用户不存在" }
```

### 3.3 创建用户

**POST** `/api/v1/users`

```
Body:
{
  "username": "lisi",
  "password": "Abc@123456",
  "email": "lisi@company.com",
  "phone": "13800138001",
  "roleIds": [2, 3],
  "employeeId": 5
}

Success 200:
{
  "code": 200,
  "message": "创建成功",
  "data": { "id": 3, "username": "lisi" }
}
```

### 3.4 更新用户

**PUT** `/api/v1/users/{id}`

```
Body:
{
  "email": "newemail@company.com",
  "phone": "13900139000",
  "isActive": true,
  "roleIds": [2]
}

Success 200:
{ "code": 200, "message": "更新成功" }
```

### 3.5 删除用户

**DELETE** `/api/v1/users/{id}`

```
Success 200:
{ "code": 200, "message": "删除成功" }

Error 400:
{ "code": 400, "message": "不能删除自己" }
```

> 软删除，仅标记 `IsDeleted = true`

### 3.6 重置密码

**PUT** `/api/v1/users/{id}/password`

```
Body:
{
  "newPassword": "NewPwd@123456"
}

Success 200:
{ "code": 200, "message": "密码重置成功" }
```

### 3.7 修改密码（当前用户）

**PUT** `/api/v1/auth/change-password`

```
Body:
{
  "oldPassword": "Abc@123456",
  "newPassword": "NewPwd@123456",
  "confirmPassword": "NewPwd@123456"
}

Success 200:
{ "code": 200, "message": "密码修改成功，请重新登录" }
```

---

## 四、部门管理 `/api/v1/departments`

> 权限要求：`dept:view`、`dept:create`、`dept:update`、`dept:delete`

### 4.1 部门树

**GET** `/api/v1/departments`

```
Success 200:
{
  "code": 200,
  "data": [
    {
      "id": 1,
      "name": "总公司",
      "code": "HQ",
      "managerId": 1,
      "managerName": "张三",
      "sort": 0,
      "employeeCount": 15,
      "children": [
        {
          "id": 2,
          "name": "技术部",
          "code": "TECH",
          "managerId": 5,
          "managerName": "李四",
          "sort": 1,
          "employeeCount": 8,
          "children": [
            {
              "id": 4,
              "name": "前端开发组",
              "code": "TECH-FE",
              "managerId": 8,
              "managerName": "王五",
              "sort": 0,
              "employeeCount": 3,
              "children": []
            },
            {
              "id": 5,
              "name": "后端开发组",
              "code": "TECH-BE",
              "managerId": 9,
              "managerName": "赵六",
              "sort": 1,
              "employeeCount": 3,
              "children": []
            }
          ]
        },
        {
          "id": 3,
          "name": "人事部",
          "code": "HR",
          "managerId": 6,
          "managerName": "孙七",
          "sort": 2,
          "employeeCount": 4,
          "children": []
        }
      ]
    }
  ]
}
```

### 4.2 部门详情

**GET** `/api/v1/departments/{id}`

```
Success 200:
{
  "code": 200,
  "data": {
    "id": 2,
    "name": "技术部",
    "code": "TECH",
    "parentId": 1,
    "parentName": "总公司",
    "managerId": 5,
    "managerName": "李四",
    "sort": 1,
    "level": 1,
    "path": "/1/2",
    "description": "负责产品研发与技术管理",
    "employeeCount": 8,
    "createdAt": "2026-01-01T00:00:00Z"
  }
}
```

### 4.3 创建部门

**POST** `/api/v1/departments`

```
Body:
{
  "name": "产品部",
  "code": "PD",
  "parentId": 1,
  "managerId": 10,
  "sort": 3,
  "description": "产品规划与设计"
}

Success 200:
{
  "code": 200,
  "message": "创建成功",
  "data": { "id": 6, "name": "产品部", "path": "/1/6" }
}

Error 400:
{ "code": 400, "message": "部门名称已存在" }
```

### 4.4 更新部门

**PUT** `/api/v1/departments/{id}`

```
Body:
{
  "name": "技术研发部",
  "managerId": 5,
  "sort": 1,
  "description": "更新后的描述"
}

Success 200:
{ "code": 200, "message": "更新成功" }
```

### 4.5 删除部门

**DELETE** `/api/v1/departments/{id}`

```
Success 200:
{ "code": 200, "message": "删除成功" }

Error 400:
{ "code": 400, "message": "该部门下存在子部门，无法删除" }

Error 400:
{ "code": 400, "message": "该部门下存在员工，无法删除" }
```

### 4.6 部门排序

**PUT** `/api/v1/departments/sort`

```
Body:
{
  "items": [
    { "id": 2, "sort": 2 },
    { "id": 3, "sort": 1 }
  ]
}

Success 200:
{ "code": 200, "message": "排序更新成功" }
```

### 4.7 部门下拉选项

**GET** `/api/v1/departments/options`

```
Success 200:
{
  "code": 200,
  "data": [
    { "value": 1, "label": "总公司", "children": [
      { "value": 2, "label": "技术部", "children": [...] }
    ]}
  ]
}
```

---

## 五、员工管理 `/api/v1/employees`

> 权限要求：`employee:view`、`employee:create`、`employee:update`、`employee:delete`

### 5.1 员工列表

**GET** `/api/v1/employees?page=1&pageSize=20&keyword=张&departmentId=2&status=1`

```
Success 200:
{
  "code": 200,
  "data": {
    "items": [
      {
        "id": 5,
        "employeeNo": "EMP005",
        "name": "张三",
        "gender": 1,
        "genderText": "男",
        "phone": "13800138005",
        "email": "zhangsan@company.com",
        "avatar": "https://...",
        "departmentId": 2,
        "departmentName": "技术部",
        "position": "高级工程师",
        "entryDate": "2025-01-15",
        "status": 1,
        "statusText": "在职"
      }
    ],
    "total": 50,
    "page": 1,
    "pageSize": 20,
    "totalPages": 3
  }
}
```

### 5.2 员工详情

**GET** `/api/v1/employees/{id}`

```
Success 200:
{
  "code": 200,
  "data": {
    "id": 5,
    "employeeNo": "EMP005",
    "name": "张三",
    "gender": 1,
    "birthday": "1995-06-15",
    "phone": "13800138005",
    "email": "zhangsan@company.com",
    "avatar": "https://...",
    "departmentId": 2,
    "departmentName": "技术部",
    "position": "高级工程师",
    "entryDate": "2025-01-15",
    "leaveDate": null,
    "status": 1,
    "statusText": "在职",
    "workYears": 1,
    "education": "本科",
    "emergencyContact": "张爸",
    "emergencyPhone": "13900139001",
    "userId": 5,
    "username": "zhangsan",
    "createdAt": "2025-01-15T09:00:00Z"
  }
}
```

### 5.3 创建员工

**POST** `/api/v1/employees`

```
Body:
{
  "employeeNo": "EMP100",
  "name": "陈八",
  "gender": 1,
  "phone": "13800138100",
  "email": "chenba@company.com",
  "departmentId": 2,
  "position": "前端工程师",
  "entryDate": "2026-05-22",
  "status": 2,
  "education": "硕士"
}

Success 200:
{
  "code": 200,
  "message": "创建成功",
  "data": { "id": 100 }
}

Error 400:
{ "code": 400, "message": "工号已存在" }
```

### 5.4 更新员工

**PUT** `/api/v1/employees/{id}`

```
Body:
{
  "name": "张三丰",
  "phone": "13900139000",
  "departmentId": 3,
  "position": "技术总监"
}

Success 200:
{ "code": 200, "message": "更新成功" }
```

### 5.5 删除员工

**DELETE** `/api/v1/employees/{id}`

```
Success 200:
{ "code": 200, "message": "删除成功" }

Error 400:
{ "code": 400, "message": "该员工关联了系统用户，请先删除用户账号" }
```

### 5.6 批量导入

**POST** `/api/v1/employees/import`

```
Content-Type: multipart/form-data

Form Data:
  file: employees.xlsx (Excel 文件)

Success 200:
{
  "code": 200,
  "message": "导入完成",
  "data": {
    "successCount": 45,
    "failCount": 2,
    "failDetails": [
      { "row": 12, "reason": "工号已存在" },
      { "row": 28, "reason": "部门不存在" }
    ]
  }
}
```

### 5.7 导出

**GET** `/api/v1/employees/export?departmentId=2&status=1`

返回 Excel 文件流。

### 5.8 通讯录

**GET** `/api/v1/employees/contacts?keyword=张`

```
Success 200:
{
  "code": 200,
  "data": [
    {
      "id": 1,
      "name": "总公司",
      "type": "department",
      "children": [
        {
          "id": 5,
          "name": "张三",
          "type": "employee",
          "avatar": "https://...",
          "position": "高级工程师",
          "phone": "13800138005",
          "email": "zhangsan@company.com",
          "departmentName": "技术部"
        }
      ]
    }
  ]
}
```

---

## 六、角色权限 `/api/v1/roles`

> 权限要求：`role:view`、`role:create`、`role:update`、`role:delete`

### 6.1 角色列表

**GET** `/api/v1/roles?page=1&pageSize=20&keyword=管理`

```
Success 200:
{
  "code": 200,
  "data": {
    "items": [
      {
        "id": 1,
        "name": "超级管理员",
        "code": "admin",
        "description": "拥有系统全部权限",
        "isSystem": true,
        "userCount": 1,
        "permissionCount": 25,
        "createdAt": "2026-01-01T00:00:00Z"
      },
      {
        "id": 2,
        "name": "部门经理",
        "code": "manager",
        "description": "部门管理权限",
        "isSystem": false,
        "userCount": 5,
        "permissionCount": 12,
        "createdAt": "2026-01-01T00:00:00Z"
      }
    ],
    "total": 4,
    "page": 1,
    "pageSize": 20,
    "totalPages": 1
  }
}
```

### 6.2 角色详情

**GET** `/api/v1/roles/{id}`

```
Success 200:
{
  "code": 200,
  "data": {
    "id": 1,
    "name": "超级管理员",
    "code": "admin",
    "description": "拥有系统全部权限",
    "isSystem": true,
    "permissionIds": [1, 2, 3, 4, 5, 6, 7, 8, ...],
    "menuIds": [1, 2, 3, 4, 5, 6, 7, 8, 9, ...],
    "users": [
      { "id": 1, "username": "admin", "employeeName": "超级管理员" }
    ]
  }
}
```

### 6.3 创建角色

**POST** `/api/v1/roles`

```
Body:
{
  "name": "普通员工",
  "code": "employee",
  "description": "普通员工基础权限",
  "permissionIds": [1, 9, 13, 17],
  "menuIds": [1, 31, 33, 5, 51, 6]
}

Success 200:
{ "code": 200, "message": "创建成功", "data": { "id": 5 } }

Error 400:
{ "code": 400, "message": "角色编码已存在" }
```

### 6.4 更新角色

**PUT** `/api/v1/roles/{id}`

```
Body:
{
  "name": "高级管理员",
  "description": "更新后的描述",
  "permissionIds": [1, 2, 3, 4, 5, 6, 7, 8, 9, 10],
  "menuIds": [1, 2, 3, 4, 5, 6, 7, 8, 9]
}

Success 200:
{ "code": 200, "message": "更新成功" }

Error 400:
{ "code": 400, "message": "系统内置角色不可编辑" }
```

### 6.5 删除角色

**DELETE** `/api/v1/roles/{id}`

```
Success 200:
{ "code": 200, "message": "删除成功" }

Error 400:
{ "code": 400, "message": "系统内置角色不可删除" }

Error 400:
{ "code": 400, "message": "该角色下有用户关联，无法删除" }
```

### 6.6 权限列表

**GET** `/api/v1/permissions`

```
Success 200:
{
  "code": 200,
  "data": [
    {
      "group": "用户管理",
      "permissions": [
        { "id": 1, "code": "user:view", "name": "查看用户" },
        { "id": 2, "code": "user:create", "name": "创建用户" },
        { "id": 3, "code": "user:update", "name": "编辑用户" },
        { "id": 4, "code": "user:delete", "name": "删除用户" }
      ]
    },
    {
      "group": "部门管理",
      "permissions": [
        { "id": 5, "code": "dept:view", "name": "查看部门" },
        { "id": 6, "code": "dept:create", "name": "创建部门" },
        ...
      ]
    }
  ]
}
```

### 6.7 菜单列表（动态路由用）

**GET** `/api/v1/menus`

```
Success 200:
{
  "code": 200,
  "data": [
    {
      "id": 1,
      "name": "工作台",
      "path": "/dashboard",
      "component": "dashboard/index",
      "icon": "HomeFilled",
      "sort": 1,
      "type": 1,
      "visible": true,
      "keepAlive": false,
      "permission": null,
      "children": []
    },
    {
      "id": 2,
      "name": "组织架构",
      "path": "/organization",
      "component": null,
      "icon": "OfficeBuilding",
      "sort": 2,
      "type": 0,
      "children": [
        {
          "id": 21,
          "name": "部门管理",
          "path": "departments",
          "component": "organization/departments/index",
          "icon": null,
          "type": 1,
          "permission": "dept:view",
          "children": []
        }
      ]
    }
  ]
}
```

> 后端根据当前用户角色返回可见菜单，前端据此生成动态路由。

---

## 七、任务管理 `/api/v1/tasks`

> 权限要求：`task:view`、`task:create`、`task:update`、`task:delete`

### 7.1 任务列表

**GET** `/api/v1/tasks?page=1&pageSize=20&keyword=部署&status=0&priority=2&assigneeId=5&departmentId=2&dueDateFrom=2026-05-01&dueDateTo=2026-05-31`

```
Success 200:
{
  "code": 200,
  "data": {
    "items": [
      {
        "id": 1,
        "title": "完成生产环境部署",
        "assigneeId": 5,
        "assigneeName": "张三",
        "assigneeAvatar": "https://...",
        "reporterId": 1,
        "reporterName": "管理员",
        "departmentName": "技术部",
        "priority": 2,
        "priorityText": "高",
        "status": 0,
        "statusText": "待办",
        "progress": 30,
        "dueDate": "2026-05-25",
        "tags": ["紧急", "生产"],
        "createdAt": "2026-05-20T10:00:00Z"
      }
    ],
    "total": 25,
    "page": 1,
    "pageSize": 20,
    "totalPages": 2
  }
}
```

### 7.2 任务详情

**GET** `/api/v1/tasks/{id}`

```
Success 200:
{
  "code": 200,
  "data": {
    "id": 1,
    "title": "完成生产环境部署",
    "description": "<p>需要完成以下工作：</p><ul><li>配置Nginx</li><li>部署后端API</li><li>部署前端</li></ul>",
    "assigneeId": 5,
    "assigneeName": "张三",
    "assigneeAvatar": "https://...",
    "reporterId": 1,
    "reporterName": "管理员",
    "departmentId": 2,
    "departmentName": "技术部",
    "priority": 2,
    "priorityText": "高",
    "status": 0,
    "statusText": "待办",
    "progress": 30,
    "startDate": "2026-05-20",
    "dueDate": "2026-05-25",
    "completedAt": null,
    "tags": ["紧急", "生产"],
    "parentTaskId": null,
    "subTasks": [
      {
        "id": 2,
        "title": "配置Nginx反向代理",
        "status": 0,
        "statusText": "待办",
        "assigneeName": "王五",
        "dueDate": "2026-05-22"
      }
    ],
    "comments": [
      {
        "id": 1,
        "userId": 1,
        "username": "admin",
        "avatar": "https://...",
        "content": "请优先处理，周五前完成",
        "createdAt": "2026-05-20T14:00:00Z"
      }
    ],
    "attachments": [
      {
        "id": 1,
        "fileName": "部署文档.docx",
        "fileSize": 204800,
        "createdAt": "2026-05-20T11:00:00Z"
      }
    ],
    "createdAt": "2026-05-20T10:00:00Z",
    "updatedAt": "2026-05-20T14:00:00Z"
  }
}
```

### 7.3 创建任务

**POST** `/api/v1/tasks`

```
Body:
{
  "title": "完成登录页面开发",
  "description": "<p>登录页面功能要求...</p>",
  "assigneeId": 8,
  "departmentId": 2,
  "priority": 2,
  "startDate": "2026-05-22",
  "dueDate": "2026-05-28",
  "tags": ["前端", "Vue"],
  "parentTaskId": null
}

Success 200:
{
  "code": 200,
  "message": "创建成功",
  "data": { "id": 3 }
}

Error 400:
{ "code": 400, "message": "任务标题不能为空" }
```

### 7.4 更新任务

**PUT** `/api/v1/tasks/{id}`

```
Body:
{
  "title": "完成登录页面开发（已更新）",
  "priority": 2,
  "dueDate": "2026-05-30",
  "assigneeId": 8
}

Success 200:
{ "code": 200, "message": "更新成功" }
```

### 7.5 删除任务

**DELETE** `/api/v1/tasks/{id}`

```
Success 200:
{ "code": 200, "message": "删除成功" }

Error 400:
{ "code": 400, "message": "存在子任务，请先删除子任务" }
```

### 7.6 更新任务状态

**PUT** `/api/v1/tasks/{id}/status`

```
Body:
{
  "status": 1,
  "progress": 50
}

Success 200:
{ "code": 200, "message": "状态更新成功" }
```

> 状态变更会通过 SignalR 实时通知责任人。

### 7.7 添加评论

**POST** `/api/v1/tasks/{id}/comments`

```
Body:
{
  "content": "收到，已经开始处理了",
  "parentId": 1
}

Success 200:
{
  "code": 200,
  "message": "评论成功",
  "data": { "id": 2 }
}
```

### 7.8 任务评论列表

**GET** `/api/v1/tasks/{id}/comments?page=1&pageSize=20`

```
Success 200:
{
  "code": 200,
  "data": {
    "items": [
      {
        "id": 1,
        "userId": 1,
        "username": "admin",
        "avatar": "https://...",
        "content": "请优先处理",
        "parentId": null,
        "replies": [
          {
            "id": 2,
            "userId": 5,
            "username": "zhangsan",
            "avatar": "https://...",
            "content": "好的，马上处理",
            "parentId": 1,
            "createdAt": "2026-05-20T14:30:00Z"
          }
        ],
        "createdAt": "2026-05-20T14:00:00Z"
      }
    ],
    "total": 5,
    "page": 1,
    "pageSize": 20,
    "totalPages": 1
  }
}
```

### 7.9 我的任务

**GET** `/api/v1/tasks/my-tasks?status=0&priority=2`

```
Success 200:
{
  "code": 200,
  "data": {
    "items": [...]
  }
}
```

> 自动使用当前登录用户作为过滤条件。

### 7.10 任务看板数据

**GET** `/api/v1/tasks/kanban?assigneeId=5`

```
Success 200:
{
  "code": 200,
  "data": {
    "columns": [
      {
        "status": 0,
        "title": "待办",
        "tasks": [
          { "id": 1, "title": "完成生产环境部署", "assigneeName": "张三", ... }
        ]
      },
      {
        "status": 1,
        "title": "进行中",
        "tasks": [...]
      },
      {
        "status": 2,
        "title": "已完成",
        "tasks": [...]
      }
    ]
  }
}
```

---

## 八、审批流程 `/api/v1/approvals`

> 权限要求：`approval:view`、`approval:approve`

### 8.1 审批列表

**GET** `/api/v1/approvals?page=1&pageSize=20&type=0&status=0&applicantId=5&keyword=请假`

```
Success 200:
{
  "code": 200,
  "data": {
    "items": [
      {
        "id": 1,
        "title": "张三的年假申请",
        "type": 0,
        "typeText": "请假",
        "applicantId": 5,
        "applicantName": "张三",
        "applicantAvatar": "https://...",
        "departmentName": "技术部",
        "status": 0,
        "statusText": "审批中",
        "currentStep": 2,
        "totalSteps": 3,
        "submittedAt": "2026-05-22T09:00:00Z"
      }
    ],
    "total": 12,
    "page": 1,
    "pageSize": 20,
    "totalPages": 1
  }
}
```

### 8.2 审批详情

**GET** `/api/v1/approvals/{id}`

```
Success 200:
{
  "code": 200,
  "data": {
    "id": 1,
    "title": "张三的年假申请",
    "type": 0,
    "typeText": "请假",
    "content": {
      "leaveType": "年假",
      "startDate": "2026-05-28",
      "endDate": "2026-05-30",
      "days": 3,
      "reason": "家庭事务"
    },
    "applicantId": 5,
    "applicantName": "张三",
    "applicantAvatar": "https://...",
    "departmentId": 2,
    "departmentName": "技术部",
    "status": 0,
    "statusText": "审批中",
    "currentStep": 2,
    "totalSteps": 3,
    "remark": "请尽快审批，已提前安排工作交接",
    "attachments": [
      { "fileName": "请假说明.docx", "fileSize": 15360 }
    ],
    "steps": [
      {
        "id": 1,
        "stepOrder": 1,
        "approverId": 6,
        "approverName": "李四",
        "approverAvatar": "https://...",
        "status": 1,
        "statusText": "已通过",
        "comment": "同意，工作已安排妥当",
        "operatedAt": "2026-05-22T09:30:00Z"
      },
      {
        "id": 2,
        "stepOrder": 2,
        "approverId": 1,
        "approverName": "管理员",
        "approverAvatar": "https://...",
        "status": 0,
        "statusText": "待审批",
        "comment": null,
        "operatedAt": null
      },
      {
        "id": 3,
        "stepOrder": 3,
        "approverId": 10,
        "approverName": "赵六",
        "approverAvatar": "https://...",
        "status": 0,
        "statusText": "待审批",
        "comment": null,
        "operatedAt": null
      }
    ],
    "records": [
      {
        "id": 1,
        "stepOrder": 1,
        "operatorId": 6,
        "operatorName": "李四",
        "action": 1,
        "actionText": "通过",
        "comment": "同意，工作已安排妥当",
        "operatedAt": "2026-05-22T09:30:00Z"
      },
      {
        "id": 2,
        "stepOrder": 0,
        "operatorId": 5,
        "operatorName": "张三",
        "action": 0,
        "actionText": "提交",
        "comment": null,
        "operatedAt": "2026-05-22T09:00:00Z"
      }
    ],
    "submittedAt": "2026-05-22T09:00:00Z"
  }
}
```

### 8.3 提交审批

**POST** `/api/v1/approvals`

```
Body:
{
  "title": "张三的年假申请",
  "type": 0,
  "content": {
    "leaveType": "年假",
    "startDate": "2026-05-28",
    "endDate": "2026-05-30",
    "days": 3,
    "reason": "家庭事务"
  },
  "approverIds": [6, 1, 10],
  "remark": "请尽快审批，已提前安排工作交接"
}

Success 200:
{
  "code": 200,
  "message": "提交成功",
  "data": { "id": 1 }
}

Error 400:
{ "code": 400, "message": "审批人不能为空" }
```

### 8.4 审批通过

**PUT** `/api/v1/approvals/{id}/approve`

```
Body:
{
  "comment": "同意，辛苦了"
}

Success 200:
{ "code": 200, "message": "审批通过" }

Error 400:
{ "code": 400, "message": "您不是当前审批步骤的审批人" }

Error 400:
{ "code": 400, "message": "该审批单已处理完成" }
```

> 最后一节点通过后，审批单整体状态变为"已通过"，并推送通知给申请人。

### 8.5 审批驳回

**PUT** `/api/v1/approvals/{id}/reject`

```
Body:
{
  "comment": "请假理由不充分，请补充说明"
}

Success 200:
{ "code": 200, "message": "已驳回" }
```

> 任一节点驳回，整个审批单状态变为"已驳回"，终止后续流程。

### 8.6 审批转交

**PUT** `/api/v1/approvals/{id}/transfer`

```
Body:
{
  "transferToId": 15,
  "comment": "我不在，转交给陈经理审批"
}

Success 200:
{ "code": 200, "message": "已转交" }
```

### 8.7 撤回审批

**PUT** `/api/v1/approvals/{id}/withdraw`

```
Success 200:
{ "code": 200, "message": "已撤回" }

Error 400:
{ "code": 400, "message": "只有第一步骤尚未审批时才可撤回" }
```

### 8.8 待审批列表

**GET** `/api/v1/approvals/pending?page=1&pageSize=20`

```
Success 200:
{
  "code": 200,
  "data": {
    "items": [
      {
        "id": 1,
        "title": "张三的年假申请",
        "typeText": "请假",
        "applicantName": "张三",
        "departmentName": "技术部",
        "currentStep": 2,
        "totalSteps": 3,
        "submittedAt": "2026-05-22T09:00:00Z"
      }
    ],
    "total": 5,
    "page": 1,
    "pageSize": 20,
    "totalPages": 1
  }
}
```

---

## 九、公告通知 `/api/v1/notices`

> 权限要求：`notice:view`、`notice:publish`

### 9.1 公告列表

**GET** `/api/v1/notices?page=1&pageSize=20&keyword=通知&type=1&level=1&publishScope=0`

```
Success 200:
{
  "code": 200,
  "data": {
    "items": [
      {
        "id": 1,
        "title": "关于五一劳动节放假安排的通知",
        "summary": "根据国务院办公厅通知精神，现将2026年劳动节放假安排通知...",
        "publisherId": 1,
        "publisherName": "管理员",
        "publisherAvatar": "https://...",
        "type": 1,
        "typeText": "公告",
        "level": 1,
        "levelText": "重要",
        "isTop": true,
        "publishScope": 0,
        "publishScopeText": "全公司",
        "readCount": 45,
        "totalCount": 50,
        "hasRead": false,
        "publishedAt": "2026-05-20T08:00:00Z"
      }
    ],
    "total": 20,
    "page": 1,
    "pageSize": 20,
    "totalPages": 1
  }
}
```

### 9.2 公告详情

**GET** `/api/v1/notices/{id}`

```
Success 200:
{
  "code": 200,
  "data": {
    "id": 1,
    "title": "关于五一劳动节放假安排的通知",
    "content": "<h2>放假通知</h2><p>各部门：</p><p>根据国务院办公厅通知精神...</p>",
    "summary": "2026年劳动节放假安排...",
    "publisherId": 1,
    "publisherName": "管理员",
    "publisherAvatar": "https://...",
    "type": 1,
    "typeText": "公告",
    "level": 1,
    "levelText": "重要",
    "isTop": true,
    "publishScope": 0,
    "publishScopeText": "全公司",
    "scopes": [],
    "readCount": 45,
    "totalCount": 50,
    "attachments": [
      { "fileName": "放假通知.pdf", "fileSize": 102400, "contentType": "application/pdf" }
    ],
    "publishedAt": "2026-05-20T08:00:00Z",
    "createdAt": "2026-05-20T07:00:00Z"
  }
}
```

> 调用此接口时，自动记录当前用户已读。

### 9.3 发布公告

**POST** `/api/v1/notices`

```
Body:
{
  "title": "关于新办公系统上线的通知",
  "content": "<h2>通知</h2><p>各部门请注意...</p>",
  "summary": "新办公系统即将上线",
  "type": 1,
  "level": 1,
  "isTop": false,
  "publishScope": 0,
  "scopes": [],
  "isDraft": false,
  "attachments": ["uuid-file-1", "uuid-file-2"]
}

Success 200:
{
  "code": 200,
  "message": "发布成功",
  "data": { "id": 2 }
}

Error 400:
{ "code": 400, "message": "公告标题和内容不能为空" }
```

### 9.4 编辑公告

**PUT** `/api/v1/notices/{id}`

```
Body:
{
  "title": "关于新办公系统上线的通知（更新）",
  "content": "<h2>通知（更新）</h2><p>补充说明...</p>",
  "level": 1
}

Success 200:
{ "code": 200, "message": "更新成功" }
```

### 9.5 删除公告

**DELETE** `/api/v1/notices/{id}`

```
Success 200:
{ "code": 200, "message": "删除成功" }
```

### 9.6 标记已读

**PUT** `/api/v1/notices/{id}/read`

```
Success 200:
{ "code": 200, "message": "已标记为已读" }
```

> 已读会自动记录。此接口用于手动标记。

### 9.7 已读/未读列表

**GET** `/api/v1/notices/{id}/readers?type=unread&page=1&pageSize=50`

```
Success 200:
{
  "code": 200,
  "data": {
    "items": [
      {
        "userId": 10,
        "employeeName": "赵六",
        "departmentName": "产品部",
        "readAt": null
      }
    ],
    "total": 5,
    "page": 1,
    "pageSize": 50,
    "totalPages": 1
  }
}
```

### 9.8 未读公告数

**GET** `/api/v1/notices/unread-count`

```
Success 200:
{
  "code": 200,
  "data": { "count": 3 }
}
```

---

## 十、文件管理 `/api/v1/files`

> 权限要求：`file:view`、`file:upload`、`file:delete`

### 10.1 文件列表

**GET** `/api/v1/files?folderId=1&keyword=报告&page=1&pageSize=20`

```
Success 200:
{
  "code": 200,
  "data": {
    "folders": [
      {
        "id": 2,
        "name": "技术文档",
        "fileCount": 5,
        "updatedAt": "2026-05-20T10:00:00Z"
      }
    ],
    "files": {
      "items": [
        {
          "id": 1,
          "fileName": "系统架构设计.doc",
          "fileSize": 1024000,
          "fileSizeText": "1.0 MB",
          "contentType": "application/msword",
          "extension": ".doc",
          "uploaderName": "管理员",
          "downloadCount": 15,
          "isPublic": true,
          "createdAt": "2026-05-15T09:00:00Z"
        }
      ],
      "total": 10,
      "page": 1,
      "pageSize": 20,
      "totalPages": 1
    }
  }
}
```

### 10.2 文件上传

**POST** `/api/v1/files/upload`

```
Content-Type: multipart/form-data

Form Data:
  file: 系统架构设计.docx (binary)
  folderId: 1
  isPublic: true

Success 200:
{
  "code": 200,
  "message": "上传成功",
  "data": {
    "id": 1,
    "fileName": "系统架构设计.docx",
    "filePath": "/uploads/files/a1b2c3d4.docx",
    "fileSize": 1024000,
    "contentType": "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
  }
}

Error 400:
{ "code": 400, "message": "文件大小不能超过100MB" }

Error 400:
{ "code": 400, "message": "不支持的文件类型: .exe" }
```

### 10.3 大文件分片上传

**POST** `/api/v1/files/upload/chunk`

```
Form Data:
  file: (binary chunk)
  chunkIndex: 0
  totalChunks: 5
  fileName: "大文件.zip"
  fileSize: 524288000
  identifier: "md5-hash-of-full-file"

Success 200:
{
  "code": 200,
  "data": { "uploaded": [0], "merged": false }
}
```

**POST** `/api/v1/files/upload/merge`

```
Body:
{
  "identifier": "md5-hash-of-full-file",
  "fileName": "大文件.zip",
  "totalChunks": 5,
  "folderId": 1
}

Success 200:
{
  "code": 200,
  "message": "上传成功",
  "data": { "id": 2, "fileName": "大文件.zip" }
}
```

### 10.4 文件下载

**GET** `/api/v1/files/{id}/download`

返回文件流，自动累加下载计数。

```
Response Headers:
  Content-Disposition: attachment; filename="系统架构设计.docx"
  Content-Type: application/vnd.openxmlformats-officedocument.wordprocessingml.document
```

### 10.5 文件预览

**GET** `/api/v1/files/{id}/preview`

- 图片：直接返回文件流
- PDF：返回 200 + 文件流，前端用 PDF.js 渲染
- Office 文档：返回在线预览 URL（可对接 Office Online / OnlyOffice）
- 其他：返回 415 Unsupported Media Type

```
Success 200:
{ "code": 200, "data": { "previewUrl": "/uploads/files/a1b2c3d4.docx?preview=1" } }
```

### 10.6 删除文件

**DELETE** `/api/v1/files/{id}`

```
Success 200:
{ "code": 200, "message": "删除成功" }
```

> 软删除，不删除物理文件。

### 10.7 创建文件夹

**POST** `/api/v1/folders`

```
Body:
{
  "name": "项目文档",
  "parentId": 1,
  "ownerType": 1,
  "ownerId": 2
}

Success 200:
{ "code": 200, "message": "创建成功", "data": { "id": 3 } }
```

### 10.8 更新文件夹

**PUT** `/api/v1/folders/{id}`

```
Body:
{
  "name": "项目文档（更新）"
}

Success 200:
{ "code": 200, "message": "更新成功" }
```

### 10.9 删除文件夹

**DELETE** `/api/v1/folders/{id}`

```
Success 200:
{ "code": 200, "message": "删除成功" }

Error 400:
{ "code": 400, "message": "文件夹下存在文件，请先删除文件" }
```

### 10.10 文件版本列表

**GET** `/api/v1/files/{id}/versions`

```
Success 200:
{
  "code": 200,
  "data": [
    {
      "id": 2,
      "versionNumber": 2,
      "fileSize": 1126400,
      "fileSizeText": "1.1 MB",
      "uploaderName": "李四",
      "comment": "补充了部署章节",
      "createdAt": "2026-05-20T16:00:00Z"
    },
    {
      "id": 1,
      "versionNumber": 1,
      "fileSize": 1024000,
      "fileSizeText": "1.0 MB",
      "uploaderName": "管理员",
      "comment": "初版",
      "createdAt": "2026-05-15T09:00:00Z"
    }
  ]
}
```

---

## 十一、操作日志 `/api/v1/logs`

> 权限要求：`log:view`

### 11.1 操作日志

**GET** `/api/v1/logs/operation?page=1&pageSize=20&userId=1&module=用户管理&action=Create&isSuccess=true&startTime=2026-05-01&endTime=2026-05-22`

```
Success 200:
{
  "code": 200,
  "data": {
    "items": [
      {
        "id": 1,
        "userId": 1,
        "username": "admin",
        "module": "用户管理",
        "action": "Create",
        "description": "创建用户：lisi",
        "targetType": "User",
        "targetId": 3,
        "requestUrl": "/api/v1/users",
        "requestMethod": "POST",
        "ipAddress": "192.168.1.100",
        "userAgent": "Mozilla/5.0 ...",
        "elapsedMs": 45,
        "isSuccess": true,
        "errorMessage": null,
        "createdAt": "2026-05-22T10:30:00Z"
      }
    ],
    "total": 500,
    "page": 1,
    "pageSize": 20,
    "totalPages": 25
  }
}
```

### 11.2 登录日志

**GET** `/api/v1/logs/login?page=1&pageSize=20&userId=1&isSuccess=true&startTime=2026-05-01&endTime=2026-05-22`

```
Success 200:
{
  "code": 200,
  "data": {
    "items": [
      {
        "id": 1,
        "userId": 1,
        "username": "admin",
        "loginType": 0,
        "loginTypeText": "登录",
        "isSuccess": true,
        "failReason": null,
        "ipAddress": "192.168.1.100",
        "userAgent": "Mozilla/5.0 ...",
        "location": "中国 北京",
        "createdAt": "2026-05-22T09:00:00Z"
      }
    ],
    "total": 128,
    "page": 1,
    "pageSize": 20,
    "totalPages": 7
  }
}
```

### 11.3 异常日志

**GET** `/api/v1/logs/exception?page=1&pageSize=20&startTime=2026-05-01&endTime=2026-05-22`

```
Success 200:
{
  "code": 200,
  "data": {
    "items": [
      {
        "id": 1,
        "message": "Object reference not set to an instance of an object.",
        "stackTrace": "at SmartCollaboration.API.Controllers...",
        "source": "SmartCollaboration.Application",
        "requestUrl": "/api/v1/users",
        "requestMethod": "POST",
        "userId": 1,
        "username": "admin",
        "createdAt": "2026-05-22T10:00:00Z"
      }
    ],
    "total": 3,
    "page": 1,
    "pageSize": 20,
    "totalPages": 1
  }
}
```

> 异常日志由 Serilog 写入文件，同时关键异常写入数据库。

---

## 十二、数据统计 `/api/v1/statistics`

> 权限要求：`statistics:view`

### 12.1 仪表盘

**GET** `/api/v1/statistics/dashboard`

```
Success 200:
{
  "code": 200,
  "data": {
    "summaryCards": {
      "employeeCount": 50,
      "departmentCount": 6,
      "activeTaskCount": 25,
      "pendingApprovalCount": 5,
      "unreadNoticeCount": 3
    },
    "taskTrend": [
      { "date": "2026-05-15", "created": 5, "completed": 3 },
      { "date": "2026-05-16", "created": 3, "completed": 4 },
      { "date": "2026-05-17", "created": 6, "completed": 2 },
      ...
    ],
    "taskDistribution": [
      { "status": "待办", "count": 15 },
      { "status": "进行中", "count": 8 },
      { "status": "已完成", "count": 30 },
      { "status": "已关闭", "count": 5 }
    ],
    "approvalEfficiency": {
      "avgHours": 4.5,
      "approvedCount": 12,
      "rejectedCount": 2,
      "pendingCount": 5
    }
  }
}
```

### 12.2 任务统计

**GET** `/api/v1/statistics/tasks?startTime=2026-05-01&endTime=2026-05-22&departmentId=2`

```
Success 200:
{
  "code": 200,
  "data": {
    "completionRate": 68.5,
    "overdueRate": 12.0,
    "avgCompletionDays": 3.2,
    "byPriority": [
      { "priority": "紧急", "count": 3 },
      { "priority": "高", "count": 12 },
      { "priority": "中", "count": 20 },
      { "priority": "低", "count": 5 }
    ],
    "byAssignee": [
      { "assigneeId": 5, "assigneeName": "张三", "completed": 8, "pending": 3, "completionRate": 72.7 },
      ...
    ],
    "byDepartment": [
      { "departmentId": 2, "departmentName": "技术部", "total": 25, "completed": 18, "completionRate": 72.0 },
      ...
    ]
  }
}
```

### 12.3 审批统计

**GET** `/api/v1/statistics/approvals?startTime=2026-05-01&endTime=2026-05-22`

```
Success 200:
{
  "code": 200,
  "data": {
    "totalCount": 30,
    "approvedCount": 22,
    "rejectedCount": 5,
    "pendingCount": 3,
    "approvalRate": 73.3,
    "byType": [
      { "type": "请假", "count": 12, "approved": 10, "rejected": 1, "pending": 1 },
      { "type": "报销", "count": 8, "approved": 6, "rejected": 2, "pending": 0 },
      { "type": "出差", "count": 5, "approved": 3, "rejected": 1, "pending": 1 },
      ...
    ],
    "avgDurationHours": 5.2
  }
}
```

### 12.4 组织概览

**GET** `/api/v1/statistics/org`

```
Success 200:
{
  "code": 200,
  "data": {
    "totalEmployees": 50,
    "activeEmployees": 45,
    "byDepartment": [
      { "departmentId": 2, "departmentName": "技术部", "count": 15, "percentage": 30.0 },
      { "departmentId": 3, "departmentName": "人事部", "count": 5, "percentage": 10.0 },
      ...
    ],
    "byPosition": [
      { "position": "工程师", "count": 20 },
      { "position": "经理", "count": 5 },
      ...
    ],
    "byEducation": [
      { "education": "本科", "count": 30 },
      { "education": "硕士", "count": 15 },
      { "education": "博士", "count": 2 },
      ...
    ],
    "byGender": {
      "male": 35,
      "female": 15
    }
  }
}
```

---

## 十三、实时通信 (SignalR) `/hubs`

### 13.1 通知推送 Hub

**连接地址**：`/hubs/notification`

**客户端事件**：

| 事件 | 方向 | 说明 |
|------|------|------|
| `ReceiveNotification` | Server→Client | 收到新通知 |
| `TaskStatusChanged` | Server→Client | 任务状态变更 |
| `ApprovalNotify` | Server→Client | 审批通知 |
| `NoticePublished` | Server→Client | 新公告发布 |
| `UnreadCount` | Server→Client | 未读消息数更新 |

**服务端发送示例** (C#)：

```csharp
// 向特定用户推送
await Clients.User(userId.ToString()).SendAsync("ReceiveNotification", new
{
    type = "approval",
    title = "您有一条新的审批待处理",
    content = "张三提交了请假申请",
    link = "/approval/pending",
    createdAt = DateTime.UtcNow
});

// 向所有用户广播(新公告)
await Clients.All.SendAsync("NoticePublished", new
{
    title = "关于五一劳动节放假安排的通知",
    publisherId = 1,
    publisherName = "管理员",
    publishedAt = DateTime.UtcNow
});
```

**前端接收示例** (Vue 3)：

```typescript
import * as signalR from '@microsoft/signalr'

const connection = new signalR.HubConnectionBuilder()
  .withUrl('http://localhost:5000/hubs/notification', {
    accessTokenFactory: () => token
  })
  .withAutomaticReconnect()
  .build()

connection.on('ReceiveNotification', (data) => {
  ElNotification({ title: data.title, message: data.content, type: 'info' })
})

connection.on('TaskStatusChanged', (data) => {
  taskStore.handleStatusChange(data)
})

connection.start()
```

### 13.2 即时通讯 Hub（可扩展）

**连接地址**：`/hubs/chat`

| 事件 | 方向 | 说明 |
|------|------|------|
| `SendMessage` | Client→Server | 发送消息 |
| `ReceiveMessage` | Server→Client | 接收消息 |
| `UserOnline` | Server→Client | 用户上线 |
| `UserOffline` | Server→Client | 用户下线 |
| `TypingIndicator` | Server→Client | 对方正在输入 |

---

## 十四、文件上传接口汇总

| 接口 | 方法 | 说明 |
|------|------|------|
| `/api/v1/files/upload` | POST | 普通文件上传 |
| `/api/v1/files/upload/chunk` | POST | 分片上传(单片) |
| `/api/v1/files/upload/merge` | POST | 分片合并 |
| `/api/v1/employees/import` | POST | Excel 导入员工 |
| `/api/v1/notices/{id}/attachments` | POST | 公告附件上传 |
| `/api/v1/tasks/{id}/attachments` | POST | 任务附件上传 |
| `/api/v1/users/{id}/avatar` | POST | 用户头像上传 |

**上传限制**：
- 单个文件最大 100MB（appsettings.json 配置）
- 允许扩展名：`.jpg`, `.jpeg`, `.png`, `.gif`, `.pdf`, `.doc`, `.docx`, `.xls`, `.xlsx`, `.ppt`, `.pptx`, `.zip`, `.rar`, `.txt`, `.csv`
- 分片上传每片最大 10MB

---

## 十五、错误码补充

| code | 说明 |
|------|------|
| 200 | 成功 |
| 400 | 参数校验失败 |
| 401 | 未认证 / Token 过期 |
| 403 | 无权限 |
| 404 | 资源不存在 |
| 409 | 数据冲突(如用户名重复) |
| 415 | 不支持的媒体类型 |
| 422 | 业务逻辑错误(如删除有子部门的部门) |
| 423 | 资源锁定(如账户锁定) |
| 429 | 请求过于频繁 |
| 500 | 服务器内部错误 |

---

## 十六、接口开发优先级

### Phase 1：基础框架（第1-2天）
```
✅ 项目骨架搭建
✅ 统一响应体、异常中间件
✅ JWT 认证  → /api/v1/auth/*
✅ 用户管理  → /api/v1/users/*
✅ 角色权限  → /api/v1/roles/*, /api/v1/permissions, /api/v1/menus
```

### Phase 2：核心业务（第3-5天）
```
✅ 部门管理  → /api/v1/departments/*
✅ 员工管理  → /api/v1/employees/*
✅ 任务管理  → /api/v1/tasks/*
```

### Phase 3：协同功能（第6-8天）
```
✅ 审批流程  → /api/v1/approvals/*
✅ 公告通知  → /api/v1/notices/*
✅ SignalR 通知推送
```

### Phase 4：辅助功能（第9-10天）
```
✅ 文件管理  → /api/v1/files/*
✅ 操作日志  → /api/v1/logs/*
✅ 数据统计  → /api/v1/statistics/*
```

### Phase 5：扩展功能（选做）
```
即时通讯 Hub
考勤管理
在线状态
```

---

*文档版本：v1.0 | 2026-05-22*

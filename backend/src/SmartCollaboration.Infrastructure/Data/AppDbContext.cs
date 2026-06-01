using Microsoft.EntityFrameworkCore;
using SmartCollaboration.Domain.Entities;

namespace SmartCollaboration.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Auth
    public DbSet<User> Users => Set<User>();
    public DbSet<UserToken> UserTokens => Set<UserToken>();

    // Organization
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Employee> Employees => Set<Employee>();

    // RBAC
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<Menu> Menus => Set<Menu>();
    public DbSet<RoleMenu> RoleMenus => Set<RoleMenu>();

    // Task
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<TaskComment> TaskComments => Set<TaskComment>();
    public DbSet<TaskAttachment> TaskAttachments => Set<TaskAttachment>();

    // Approval
    public DbSet<Approval> Approvals => Set<Approval>();
    public DbSet<ApprovalStep> ApprovalSteps => Set<ApprovalStep>();
    public DbSet<ApprovalRecord> ApprovalRecords => Set<ApprovalRecord>();

    // Notice
    public DbSet<Notice> Notices => Set<Notice>();
    public DbSet<NoticeScope> NoticeScopes => Set<NoticeScope>();
    public DbSet<NoticeReader> NoticeReaders => Set<NoticeReader>();

    // File
    public DbSet<Folder> Folders => Set<Folder>();
    public DbSet<FileEntity> Files => Set<FileEntity>();
    public DbSet<FileVersion> FileVersions => Set<FileVersion>();

    // Log
    public DbSet<OperationLog> OperationLogs => Set<OperationLog>();
    public DbSet<LoginLog> LoginLogs => Set<LoginLog>();

    // Message
    public DbSet<Message> Messages => Set<Message>();

    // Attendance
    public DbSet<Attendance> Attendances => Set<Attendance>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Global soft-delete filters
        modelBuilder.Entity<User>().HasQueryFilter(u => !u.IsDeleted);
        modelBuilder.Entity<Company>().HasQueryFilter(c => !c.IsDeleted);
        modelBuilder.Entity<Department>().HasQueryFilter(d => !d.IsDeleted);
        modelBuilder.Entity<Employee>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Role>().HasQueryFilter(r => !r.IsDeleted);
        modelBuilder.Entity<Menu>().HasQueryFilter(m => !m.IsDeleted);
        modelBuilder.Entity<TaskItem>().HasQueryFilter(t => !t.IsDeleted);
        modelBuilder.Entity<TaskComment>().HasQueryFilter(tc => !tc.IsDeleted);
        modelBuilder.Entity<TaskAttachment>().HasQueryFilter(ta => !ta.IsDeleted);
        modelBuilder.Entity<Approval>().HasQueryFilter(a => !a.IsDeleted);
        modelBuilder.Entity<Notice>().HasQueryFilter(n => !n.IsDeleted);
        modelBuilder.Entity<Folder>().HasQueryFilter(f => !f.IsDeleted);
        modelBuilder.Entity<FileEntity>().HasQueryFilter(f => !f.IsDeleted);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        // === Roles ===
        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, Name = "超级管理员", Code = "admin", Description = "系统超级管理员，拥有所有权限", IsSystem = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Role { Id = 2, Name = "人事", Code = "hr", Description = "人力资源管理", IsSystem = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Role { Id = 3, Name = "部门经理", Code = "manager", Description = "部门管理者", IsSystem = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Role { Id = 4, Name = "普通员工", Code = "employee", Description = "普通员工", IsSystem = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );

        // === Permissions ===
        modelBuilder.Entity<Permission>().HasData(
            new Permission { Id = 1, Code = "user:view", Name = "查看用户", Group = "用户管理" },
            new Permission { Id = 2, Code = "user:create", Name = "创建用户", Group = "用户管理" },
            new Permission { Id = 3, Code = "user:update", Name = "编辑用户", Group = "用户管理" },
            new Permission { Id = 4, Code = "user:delete", Name = "删除用户", Group = "用户管理" },
            new Permission { Id = 5, Code = "dept:view", Name = "查看部门", Group = "部门管理" },
            new Permission { Id = 6, Code = "dept:create", Name = "创建部门", Group = "部门管理" },
            new Permission { Id = 7, Code = "dept:update", Name = "编辑部门", Group = "部门管理" },
            new Permission { Id = 8, Code = "dept:delete", Name = "删除部门", Group = "部门管理" },
            new Permission { Id = 9, Code = "employee:view", Name = "查看员工", Group = "员工管理" },
            new Permission { Id = 10, Code = "employee:create", Name = "创建员工", Group = "员工管理" },
            new Permission { Id = 11, Code = "employee:update", Name = "编辑员工", Group = "员工管理" },
            new Permission { Id = 12, Code = "employee:delete", Name = "删除员工", Group = "员工管理" },
            new Permission { Id = 13, Code = "role:view", Name = "查看角色", Group = "角色管理" },
            new Permission { Id = 14, Code = "role:create", Name = "创建角色", Group = "角色管理" },
            new Permission { Id = 15, Code = "role:update", Name = "编辑角色", Group = "角色管理" },
            new Permission { Id = 16, Code = "role:delete", Name = "删除角色", Group = "角色管理" },
            new Permission { Id = 17, Code = "task:view", Name = "查看任务", Group = "任务管理" },
            new Permission { Id = 18, Code = "task:create", Name = "创建任务", Group = "任务管理" },
            new Permission { Id = 19, Code = "task:update", Name = "编辑任务", Group = "任务管理" },
            new Permission { Id = 20, Code = "task:delete", Name = "删除任务", Group = "任务管理" },
            new Permission { Id = 21, Code = "approval:view", Name = "查看审批", Group = "审批管理" },
            new Permission { Id = 22, Code = "approval:approve", Name = "审批操作", Group = "审批管理" },
            new Permission { Id = 23, Code = "notice:view", Name = "查看公告", Group = "公告管理" },
            new Permission { Id = 24, Code = "notice:publish", Name = "发布公告", Group = "公告管理" },
            new Permission { Id = 25, Code = "file:view", Name = "查看文件", Group = "文件管理" },
            new Permission { Id = 26, Code = "file:upload", Name = "上传文件", Group = "文件管理" },
            new Permission { Id = 27, Code = "file:delete", Name = "删除文件", Group = "文件管理" },
            new Permission { Id = 28, Code = "log:view", Name = "查看日志", Group = "日志管理" },
            new Permission { Id = 29, Code = "statistics:view", Name = "查看统计", Group = "数据统计" }
        );

        // === RolePermissions ===
        var rolePermissions = new List<RolePermission>();
        // Admin (RoleId=1): all permissions
        for (int i = 1; i <= 29; i++)
            rolePermissions.Add(new RolePermission { Id = i, RoleId = 1, PermissionId = i });
        
        // HR (RoleId=2): user/employee/dept management
        int[] hrPermissions = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12];
        foreach (var permId in hrPermissions)
            rolePermissions.Add(new RolePermission { Id = rolePermissions.Count + 1, RoleId = 2, PermissionId = permId });
        
        // Manager (RoleId=3): task, approval, notice, file management
        int[] managerPermissions = [17, 18, 19, 20, 21, 22, 23, 25, 26];
        foreach (var permId in managerPermissions)
            rolePermissions.Add(new RolePermission { Id = rolePermissions.Count + 1, RoleId = 3, PermissionId = permId });
        
        // Employee (RoleId=4): basic permissions for task, approval, notice, file
        int[] employeePermissions = [17, 18, 21, 23, 25, 26];
        foreach (var permId in employeePermissions)
            rolePermissions.Add(new RolePermission { Id = rolePermissions.Count + 1, RoleId = 4, PermissionId = permId });
        
        modelBuilder.Entity<RolePermission>().HasData(rolePermissions);

        // === Company ===
        modelBuilder.Entity<Company>().HasData(
            new Company { Id = 1, Name = "时尚服饰有限公司", ShortName = "FashionCo", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );

        // === Department ===
        modelBuilder.Entity<Department>().HasData(
            new Department { Id = 1, Name = "总公司", Code = "HQ", ParentId = null, CompanyId = 1, Level = 0, Path = "/1", Sort = 0, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );

        // === Employee ===
        modelBuilder.Entity<Employee>().HasData(
            new Employee { Id = 1, EmployeeNo = "E0001", Name = "系统管理员", Gender = Domain.Enums.Gender.Male, DepartmentId = 1, Position = "系统管理员", EntryDate = new DateOnly(2026, 1, 1), Status = Domain.Enums.EmployeeStatus.Active, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Employee { Id = 2, EmployeeNo = "E0002", Name = "普通用户", Gender = Domain.Enums.Gender.Female, DepartmentId = 1, Position = "普通员工", EntryDate = new DateOnly(2026, 1, 1), Status = Domain.Enums.EmployeeStatus.Active, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Employee { Id = 3, EmployeeNo = "E0003", Name = "管理员", Gender = Domain.Enums.Gender.Male, DepartmentId = 1, Position = "管理员", EntryDate = new DateOnly(2026, 1, 1), Status = Domain.Enums.EmployeeStatus.Active, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );

        // === User (password: admin123) ===
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Username = "admin", PasswordHash = "$2b$11$jupGJfpEp0ZEbG3d37NYoeTAFmX0byPiLcV5aXaMh2Tedkz2ym.VC", Email = "admin@company.com", IsActive = true, EmployeeId = 1, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 2, Username = "user", PasswordHash = "$2b$11$Yel7wtbli/sTTq47zwoZ2OiQWDD2v4MYTJn5ldV7fwLu7wa2O8bJS", Email = "user@company.com", Phone = "13800002222", IsActive = true, EmployeeId = 2, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 3, Username = "manager", PasswordHash = "$2b$11$jCgHRq81ckEe.ZG2MO36muJDkR6zeNrfpL7O4JPHpWtnrUgPKVCpC", Email = "manager@company.com", Phone = "13800003333", IsActive = true, EmployeeId = 3, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );

        // === UserRole ===
        modelBuilder.Entity<UserRole>().HasData(
            new UserRole { Id = 1, UserId = 1, RoleId = 1 },
            new UserRole { Id = 2, UserId = 2, RoleId = 4 },
            new UserRole { Id = 3, UserId = 3, RoleId = 2 }
        );

        // === Menus ===
        modelBuilder.Entity<Menu>().HasData(
            new Menu { Id = 1, ParentId = null, Name = "工作台", Path = "/dashboard", Component = "dashboard/index", Icon = "HomeFilled", Sort = 1, Type = Domain.Enums.MenuType.Menu, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 2, ParentId = null, Name = "组织架构", Path = "/organization", Icon = "OfficeBuilding", Sort = 2, Type = Domain.Enums.MenuType.Directory, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 3, ParentId = null, Name = "任务协同", Path = "/task", Icon = "List", Sort = 3, Type = Domain.Enums.MenuType.Directory, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 4, ParentId = null, Name = "审批中心", Path = "/approval", Icon = "DocumentChecked", Sort = 4, Type = Domain.Enums.MenuType.Directory, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 5, ParentId = null, Name = "公告通知", Path = "/notice", Icon = "Bell", Sort = 5, Type = Domain.Enums.MenuType.Directory, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 6, ParentId = null, Name = "文件共享", Path = "/file", Component = "file/index", Icon = "Folder", Sort = 6, Type = Domain.Enums.MenuType.Menu, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 7, ParentId = null, Name = "系统管理", Path = "/system", Icon = "Setting", Sort = 7, Type = Domain.Enums.MenuType.Directory, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 8, ParentId = null, Name = "操作日志", Path = "/log", Icon = "Document", Sort = 8, Type = Domain.Enums.MenuType.Directory, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 9, ParentId = null, Name = "数据统计", Path = "/statistics", Component = "statistics/index", Icon = "DataAnalysis", Sort = 9, Type = Domain.Enums.MenuType.Menu, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            // Level 2
            new Menu { Id = 21, ParentId = 2, Name = "部门管理", Path = "departments", Component = "organization/departments/index", Sort = 1, Type = Domain.Enums.MenuType.Menu, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 22, ParentId = 2, Name = "员工管理", Path = "employees", Component = "organization/employees/index", Sort = 2, Type = Domain.Enums.MenuType.Menu, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 23, ParentId = 2, Name = "通讯录", Path = "contacts", Component = "organization/contacts/index", Sort = 3, Type = Domain.Enums.MenuType.Menu, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 31, ParentId = 3, Name = "任务列表", Path = "list", Component = "task/list/index", Sort = 1, Type = Domain.Enums.MenuType.Menu, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 32, ParentId = 3, Name = "看板视图", Path = "kanban", Component = "task/kanban/index", Sort = 2, Type = Domain.Enums.MenuType.Menu, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 33, ParentId = 3, Name = "我的任务", Path = "my-tasks", Component = "task/my-tasks/index", Sort = 3, Type = Domain.Enums.MenuType.Menu, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 41, ParentId = 4, Name = "审批列表", Path = "list", Component = "approval/list/index", Sort = 1, Type = Domain.Enums.MenuType.Menu, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 42, ParentId = 4, Name = "待我审批", Path = "pending", Component = "approval/pending/index", Sort = 2, Type = Domain.Enums.MenuType.Menu, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 51, ParentId = 5, Name = "公告列表", Path = "list", Component = "notice/list/index", Sort = 1, Type = Domain.Enums.MenuType.Menu, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 52, ParentId = 5, Name = "发布公告", Path = "publish", Component = "notice/publish/index", Sort = 2, Type = Domain.Enums.MenuType.Menu, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 71, ParentId = 7, Name = "用户管理", Path = "users", Component = "system/users/index", Sort = 1, Type = Domain.Enums.MenuType.Menu, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 72, ParentId = 7, Name = "角色管理", Path = "roles", Component = "system/roles/index", Sort = 2, Type = Domain.Enums.MenuType.Menu, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 73, ParentId = 7, Name = "菜单管理", Path = "menus", Component = "system/menus/index", Sort = 3, Type = Domain.Enums.MenuType.Menu, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 81, ParentId = 8, Name = "操作日志", Path = "operation", Component = "log/operation/index", Sort = 1, Type = Domain.Enums.MenuType.Menu, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 82, ParentId = 8, Name = "登录日志", Path = "login", Component = "log/login/index", Sort = 2, Type = Domain.Enums.MenuType.Menu, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            // Buttons
            new Menu { Id = 100, ParentId = 22, Name = "新增员工", Type = Domain.Enums.MenuType.Button, Permission = "employee:create", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 101, ParentId = 22, Name = "编辑员工", Type = Domain.Enums.MenuType.Button, Permission = "employee:update", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 102, ParentId = 22, Name = "删除员工", Type = Domain.Enums.MenuType.Button, Permission = "employee:delete", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 103, ParentId = 31, Name = "新增任务", Type = Domain.Enums.MenuType.Button, Permission = "task:create", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 104, ParentId = 31, Name = "编辑任务", Type = Domain.Enums.MenuType.Button, Permission = "task:update", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Menu { Id = 105, ParentId = 31, Name = "删除任务", Type = Domain.Enums.MenuType.Button, Permission = "task:delete", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );

        // === RoleMenus ===
        var roleMenus = new List<RoleMenu>();
        
        // All menu IDs for reference
        int[] allMenuIds = [1, 2, 3, 4, 5, 6, 7, 8, 9, 21, 22, 23, 31, 32, 33, 41, 42, 51, 52, 71, 72, 73, 81, 82, 100, 101, 102, 103, 104, 105];
        
        // Admin (RoleId=1): all menus
        for (int i = 0; i < allMenuIds.Length; i++)
            roleMenus.Add(new RoleMenu { Id = i + 1, RoleId = 1, MenuId = allMenuIds[i] });
        
        // HR (RoleId=2): dashboard, organization, notice, statistics
        int[] hrMenuIds = [1, 2, 5, 9, 21, 22, 23, 51, 100, 101, 102];
        foreach (var menuId in hrMenuIds)
            roleMenus.Add(new RoleMenu { Id = roleMenus.Count + 1, RoleId = 2, MenuId = menuId });
        
        // Manager (RoleId=3): dashboard, organization contacts, task, approval, notice, file, statistics
        int[] managerMenuIds = [1, 3, 4, 5, 6, 9, 23, 31, 32, 33, 41, 42, 51, 103, 104, 105];
        foreach (var menuId in managerMenuIds)
            roleMenus.Add(new RoleMenu { Id = roleMenus.Count + 1, RoleId = 3, MenuId = menuId });
        
        // Employee (RoleId=4): dashboard, organization contacts, task, approval, notice, file
        int[] employeeMenuIds = [1, 3, 4, 5, 6, 23, 31, 32, 33, 41, 51, 103];
        foreach (var menuId in employeeMenuIds)
            roleMenus.Add(new RoleMenu { Id = roleMenus.Count + 1, RoleId = 4, MenuId = menuId });
        
        modelBuilder.Entity<RoleMenu>().HasData(roleMenus);
    }
}

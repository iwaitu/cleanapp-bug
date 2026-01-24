## CleanApp — ASP.NET Core Clean Architecture 模板

一个基于 **ASP.NET Core 10** 的后端项目模板，采用典型的 **Clean Architecture / 分层结构**。

集成能力：

- PostgreSQL + Entity Framework Core + Identity
- JWT 认证与角色授权（Admin 种子用户可通过配置设置）
- Swagger / OpenAPI
- Redis 缓存（StackExchange.Redis）
- MongoDB GridFS（文件二进制存 Mongo，`AppFile` 元数据存 PostgreSQL）

适合直接作为 GitHub Template 或作为内部脚手架起点。

---

## 目录结构

```text
CleanApp.slnx
src/
  CleanApp/                 # Web API 入口（Program.cs、Controllers、Dockerfile）
  CleanApp.AppHost/         # 可选：宿主/编排入口
  CleanApp.Contracts/       # DTO、分页模型（PageOf<T>）
  CleanApp.Core/            # Core 接口与业务服务
  CleanApp.Domain/          # 领域实体（AppUser、AppFile、BaseEntity）
  CleanApp.Infrastructure/  # EF Core、Migrations、UnitOfWork、SeedData
  CleanApp.ServiceDefaults/ # AddServiceDefaults/MapDefaultEndpoints
test/
  CleanAppCoreTests/        # Core 层单元测试
```

---

## 核心分层说明

- `CleanApp`：Web API 入口层，负责 DI、认证授权、Swagger、中间件管道等。
- `CleanApp.Domain`：领域实体（尽量保持与具体基础设施解耦）。
- `CleanApp.Core`：业务接口与业务服务（例如 `IFileService`、`FileService`、`IMongoFileService`、`MongoFileService`）。
- `CleanApp.Infrastructure`：基础设施（EF Core、迁移、`UnitOfWork`、`SeedData`）。
- `CleanApp.Contracts`：跨层 DTO/契约（例如分页模型 `PageOf<T>`）。

---

## 运行依赖

- .NET 10 SDK
- PostgreSQL
- Redis
- MongoDB（用于 GridFS 文件存储）

---

## 配置

配置文件：`src/CleanApp/appsettings.json`（建议使用 `appsettings.Development.json` / 环境变量覆盖敏感信息）。

你至少需要配置：

- `ConnectionStrings:DefaultConnection`（PostgreSQL）
- `Token:*`（JWT：Issuer/Audience/SecretKey）
- `Redis:*`
- `MongoDB:*`

示例（按需修改）：

```jsonc
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=CleanAppData;Username=postgres;Password=your_password"
  },
  "Token": {
    "SecretKey": "your_long_secret_key_here",
    "Issuer": "cleanapp",
    "Audience": "cleanapp"
  },
  "Redis": {
    "EndPoints": "localhost:6379",
    "Password": ""
  },
  "MongoDB": {
    "ConnectionString": "mongodb://root:rootpassword@localhost:27017/?ssl=false",
    "DatabaseName": "cleanappfiles"
  }
}
```

---

## 种子用户（SeedData）

启动时会执行：

- `db.Database.Migrate()` 自动迁移数据库
- `SeedData.Initialize(services, seedOptions)` 初始化默认角色与管理员用户

管理员信息可通过 `appsettings.json` 的 `SeedData` 节配置：

```jsonc
{
  "SeedData": {
    "Enabled": true,
    "RoleName": "Admin",
    "AdminEmail": "admin@clean.app",
    "AdminPassword": "place-your-admin-password-here"
  }
}
```

- 如需关闭启动时种子数据：将 `SeedData:Enabled` 设为 `false`。
- 生产环境请使用环境变量或 Secret 管理真实管理员密码，避免提交到 Git。

---

## 运行

从仓库根目录：

```bash
cd src
dotnet restore
dotnet run --project CleanApp/CleanApp.csproj
```

Swagger UI：启动后访问 `/swagger`。

---

## EF Core 迁移

在仓库根目录执行：

```bash
dotnet ef migrations add InitProject \
  --project src/CleanApp.Infrastructure/CleanApp.Infrastructure.csproj \
  --startup-project src/CleanApp/CleanApp.csproj

dotnet ef database update \
  --project src/CleanApp.Infrastructure/CleanApp.Infrastructure.csproj \
  --startup-project src/CleanApp/CleanApp.csproj
```

---

## 文件存储设计

- 文件二进制：由 `MongoFileService` 写入 MongoDB GridFS。
- 文件元数据：`AppFile` 存储在 PostgreSQL（通过 `IUnitOfWork<AppDbContext>` 持久化）。

通常流程：

- 上传：先写 Mongo（返回文件 Id）→ 再写 `AppFile` 元数据（`Id` 对应 Mongo 文件 Id）。
- 下载：根据 `Id` 从 Mongo GridFS 读取流。
- 列表：从 PostgreSQL 分页查询 `AppFile`（返回 `PageOf<AppFile>`）。
- 删除：删除 Mongo 文件，并软删除 PostgreSQL 元数据（`IsDeleted = true`）。

---

## Docker

Dockerfile：`src/CleanApp/Dockerfile`

在仓库根目录构建：

```bash
docker build -f src/CleanApp/Dockerfile -t cleanapp .
```

---

## 测试

```bash
dotnet test
```

`test/CleanAppCoreTests` 中测试使用：

- `Moq` 模拟 `IMongoFileService`
- `EF Core InMemory` 模拟 `AppDbContext`

用于覆盖 `FileService` 的核心行为（上传、下载、删除、分页列表）。

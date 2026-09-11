# PF.Logging

独立日志实现，依赖 `PF.Core` 和 `log4net`，不依赖 Prism、WPF 或任何 DI 容器。

## 功能边界

- `LogService`：内存环形缓冲、异步文件写入、控制台输出、分类级别、历史日志查询、过期清理。
- `LogConfiguration`、`ILogService`、`LogEntry`：位于 `PF.Core`，供调用方和 UI 共享契约。
- `CategoryLogger`：位于 `PF.Infrastructure`，提供分类日志的轻量适配。
- `PF.Modules.Logging`：仅负责 WPF/Prism 日志查看界面，不属于核心日志运行时。

## 不使用 DI

```csharp
using PF.Services.Logging;

var log = LoggingBootstrap.Initialize();
log.Info("程序启动", "System");

// 退出前排空异步日志队列
await log.DisposeAsync();
```

未初始化 `ConstGlobalParam` 的独立宿主会使用应用目录下的 `Logs` 目录；
WPF 主程序或其他已初始化项目配置的宿主则继续使用项目配置目录中的
`log_config.json`。传入 `LogConfiguration` 可完全控制输出路径和分类。

## 使用 DI

`PF.Services` 保留 `AddLogging()` 作为 Prism 容器适配层。它与显式初始化入口
复用同一个进程级 `LogService` 实例，因此业务代码可以继续通过 `ILogService` 注入。

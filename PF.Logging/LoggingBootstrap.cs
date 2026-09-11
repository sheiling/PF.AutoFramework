using PF.Core.Entities.Configuration;
using PF.Core.Interfaces.Logging;

namespace PF.Services.Logging
{
    /// <summary>
    /// 不依赖 DI 容器的日志初始化入口。
    /// </summary>
    public static class LoggingBootstrap
    {
        /// <summary>
        /// 初始化并返回进程级日志服务。重复调用时复用同一实例。
        /// </summary>
        public static ILogService Initialize(LogConfiguration? configuration = null)
            => LogService.Initialize(configuration);

        /// <summary>
        /// 获取已初始化的进程级日志服务。
        /// </summary>
        public static ILogService Current => LogService.Instance;
    }
}

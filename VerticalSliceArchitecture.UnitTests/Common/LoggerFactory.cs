using Microsoft.Extensions.Logging;
using Serilog.Extensions.Logging;

namespace VerticalSliceArchitecture.UnitTests.Common;

internal static class LoggerFactory
{
    internal static ILogger<T> CreateLogger<T>()
    {
        return new SerilogLoggerFactory().CreateLogger<T>();
    }
}

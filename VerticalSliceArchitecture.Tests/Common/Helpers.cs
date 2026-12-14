using VerticalSliceArchitecture.API.Configuration;

namespace VerticalSliceArchitecture.Tests.Common;

internal static class Helpers
{
    internal static string GetFullPath(string requestUri)
    {
        return $"{Constants.RoutePrefix.Trim("/")}/{requestUri.Trim("/")}";
    }
}

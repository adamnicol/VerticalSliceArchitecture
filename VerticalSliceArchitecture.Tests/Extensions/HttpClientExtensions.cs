namespace VerticalSliceArchitecture.Tests.Extensions;

internal static class HttpClientExtensions
{
    internal static async Task<TResponse?> GetAsync<TResponse>(this HttpClient client, string uri)
    {
        var path = Helpers.GetFullPath(uri);
        var cancellation = TestContext.Current.CancellationToken;

        using var response = await client.GetAsync(path, cancellation);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<TResponse>(cancellation);
    }

    internal static async Task PostAsync(this HttpClient client, string uri, object? body = null)
    {
        var path = Helpers.GetFullPath(uri);
        var content = JsonContent.Create(body);
        var cancellation = TestContext.Current.CancellationToken;

        using var response = await client.PostAsync(path, content, cancellation);

        response.EnsureSuccessStatusCode();
    }

    internal static async Task<TResponse?> PostAsync<TResponse>(this HttpClient client, string uri, object? body = null)
    {
        var path = Helpers.GetFullPath(uri);
        var content = JsonContent.Create(body);
        var cancellation = TestContext.Current.CancellationToken;

        using var response = await client.PostAsync(path, content, cancellation);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<TResponse>(cancellation);
    }
}

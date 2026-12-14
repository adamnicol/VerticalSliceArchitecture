namespace VerticalSliceArchitecture.UnitTests.Extensions;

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

    internal static async Task PostAsync<TContent>(this HttpClient client, string uri, TContent body)
    {
        var path = Helpers.GetFullPath(uri);
        var content = JsonContent.Create(body);
        var cancellation = TestContext.Current.CancellationToken;

        using var response = await client.PostAsync(path, content, cancellation);

        response.EnsureSuccessStatusCode();
    }

    internal static async Task<TResponse?> PostAsync<TContent, TResponse>(this HttpClient client, string uri, TContent body)
    {
        var path = Helpers.GetFullPath(uri);
        var content = JsonContent.Create(body);
        var cancellation = TestContext.Current.CancellationToken;

        using var response = await client.PostAsync(path, content, cancellation);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<TResponse>(cancellation);
    }
}

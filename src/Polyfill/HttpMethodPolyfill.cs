#if FeatureHttp && !NET10_0_OR_GREATER

namespace Polyfills;

using System.Net.Http;

static partial class Polyfill
{
    // Not a field on Polyfill, since all of its static fields initialize together. A failure
    // to load System.Net.Http would then surface from members that have nothing to do with it.
    static class QueryMethod
    {
        internal static readonly HttpMethod Instance = new("QUERY");
    }

    extension(HttpMethod)
    {
        /// <summary>
        /// Gets the HTTP QUERY protocol method.
        /// </summary>
        //Link: https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpmethod.query?view=net-11.0
        public static HttpMethod Query => QueryMethod.Instance;
    }
}

#endif

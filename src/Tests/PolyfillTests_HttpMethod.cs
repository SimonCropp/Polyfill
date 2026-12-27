using System.Net.Http;

partial class PolyfillTests
{
    [Test]
    public async Task HttpMethodQuery()
    {
        var method = HttpMethod.Query;

        await Assert.That(method.Method).IsEqualTo("QUERY");
        await Assert.That(method.ToString()).IsEqualTo("QUERY");
        await Assert.That(method).IsEqualTo(new HttpMethod("query"));
        await Assert.That(method).IsNotEqualTo(HttpMethod.Get);
    }

    [Test]
    public async Task HttpMethodQuery_ReturnsSameInstance() =>
        await Assert.That(ReferenceEquals(HttpMethod.Query, HttpMethod.Query)).IsTrue();
}

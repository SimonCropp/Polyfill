#if FeatureMemory
using System.Net;
using System.Net.Sockets;

partial class PolyfillTests
{
    [Test]
    public async Task SocketSendTo_ReadOnlySpan()
    {
        using var receiver = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        receiver.Bind(new IPEndPoint(IPAddress.Loopback, 0));
        using var sender = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        var data = new byte[] { 1, 2, 3, 4 };
        var expected = new byte[] { 2, 3 };

        var sent = sender.SendTo(new ReadOnlySpan<byte>(data, 1, 2), SocketFlags.None, receiver.LocalEndPoint!);
        var received = new byte[expected.Length];
        var receivedCount = receiver.Receive(received);

        await Assert.That(sent).IsEqualTo(expected.Length);
        await Assert.That(receivedCount).IsEqualTo(expected.Length);
        await Assert.That(received.SequenceEqual(expected)).IsTrue();
    }
}
#endif

#if FeatureMemory && !NET6_0_OR_GREATER
namespace Polyfills;

using System;
using System.Buffers;
using System.Net;
using System.Net.Sockets;

static partial class Polyfill
{
    /// <summary>
    /// Sends the specified number of bytes to the specified endpoint using the specified socket flags.
    /// </summary>
    /// <param name="target">The socket to send the data from.</param>
    /// <param name="buffer">The data to send.</param>
    /// <param name="socketFlags">A bitwise combination of <see cref="SocketFlags"/> values.</param>
    /// <param name="remoteEP">The endpoint to which to send the data.</param>
    //Link: https://learn.microsoft.com/en-us/dotnet/api/system.net.sockets.socket.sendto?view=net-11.0#system-net-sockets-socket-sendto(system-readonlyspan((system-byte))-system-net-sockets-socketflags-system-net-endpoint)
    public static int SendTo(
        this Socket target,
        ReadOnlySpan<byte> buffer,
        SocketFlags socketFlags,
        EndPoint remoteEP)
    {
        var rented = ArrayPool<byte>.Shared.Rent(buffer.Length);
        try
        {
            buffer.CopyTo(rented);
            return target.SendTo(rented, buffer.Length, socketFlags, remoteEP);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(rented);
        }
    }
}
#endif

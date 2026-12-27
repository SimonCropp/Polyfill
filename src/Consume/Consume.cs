// ReSharper disable RedundantUsingDirective
// ReSharper disable RedundantAssignment
// ReSharper disable UnusedVariable
// ReSharper disable UnusedMember.Local
// ReSharper disable UnusedParameter.Local
// ReSharper disable PossibleMultipleEnumeration
// ReSharper disable AllUnderscoreLocalParameterName
// ReSharper disable NotAccessedVariable
// ReSharper disable UnnecessaryWhitespace
// ReSharper disable InconsistentNaming
// ReSharper disable CollectionNeverUpdated.Local

#nullable enable

namespace Consumes;

using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
#if NETCOREAPP2_1_OR_GREATER
using System.Collections.Immutable;
#endif
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
#if FeatureMemory
using System.Buffers.Binary;
using System.Buffers.Text;
#endif
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using MemoryStream = System.IO.MemoryStream;
// ReSharper disable MethodHasAsyncOverload
// ReSharper disable RedundantCast
// ReSharper disable NotAccessedField.Local
#pragma warning disable CS0219 // Variable is assigned but its value is never used
#pragma warning disable CS0414 // Field is assigned but its value is never used
#pragma warning disable CS0169 // Field is never used

#pragma warning disable CS4014
#pragma warning disable CA1416

[SuppressMessage("Performance", "CA1823:Avoid unused private fields")]
class Consume
{
    Consume()
    {
        var type = typeof(AllowNullAttribute);
        type = typeof(DisallowNullAttribute);
        type = typeof(DoesNotReturnAttribute);
        type = typeof(DoesNotReturnIfAttribute);
        type = typeof(MaybeNullAttribute);
        type = typeof(MaybeNullWhenAttribute);
        type = typeof(MemberNotNullAttribute);
        type = typeof(MemberNotNullWhenAttribute);
        type = typeof(NotNullAttribute);
        type = typeof(NotNullIfNotNullAttribute);
        type = typeof(NotNullWhenAttribute);
        type = typeof(ParamCollectionAttribute);
        type = typeof(CallerArgumentExpressionAttribute);
        type = typeof(IsExternalInit);
        type = typeof(KeyValuePair);
        type = typeof(FeatureGuardAttribute);
        type = typeof(FeatureSwitchDefinitionAttribute);
        type = typeof(ModuleInitializerAttribute);
        type = typeof(RequiredMemberAttribute);
        type = typeof(SetsRequiredMembersAttribute);
        type = typeof(SkipLocalsInitAttribute);
        //TODO:
        // type = typeof(TupleElementNamesAttribute);
        type = typeof(DebuggerNonUserCodeAttribute);
        type = typeof(UnscopedRefAttribute);
#if !NoStringInterpolation
        type = typeof(InterpolatedStringHandlerArgumentAttribute);
        type = typeof(InterpolatedStringHandlerAttribute);
#endif
        type = typeof(StringSyntaxAttribute);
#if !NET7_0_OR_GREATER || NET11_0_OR_GREATER
        var csharpSyntax = StringSyntaxAttribute.CSharp;
        var fsharpSyntax = StringSyntaxAttribute.FSharp;
        var vbSyntax = StringSyntaxAttribute.VisualBasic;
#endif
        type = typeof(DynamicallyAccessedMembersAttribute);
        type = typeof(DynamicDependencyAttribute);
        type = typeof(RequiresDynamicCodeAttribute);
        type = typeof(RequiresAssemblyFilesAttribute);
        type = typeof(RequiresUnreferencedCodeAttribute);
        type = typeof(UnconditionalSuppressMessageAttribute);
        type = typeof(CompilerFeatureRequiredAttribute);
        type = typeof(IUnion);
        type = typeof(UnionAttribute);
#if FeatureMemory
        type = typeof(CollectionBuilderAttribute);
#endif
        type = typeof(AsyncMethodBuilderAttribute);
        type = typeof(CompilerLoweringPreserveAttribute);
        type = typeof(IsClosedTypeAttribute);
#if !NET6_0 && !NET5_0
        type = typeof(ObsoletedOSPlatformAttribute);
        type = typeof(SupportedOSPlatformGuardAttribute);
        type = typeof(UnsupportedOSPlatformGuardAttribute);
#endif
        type = typeof(OSPlatformAttribute);
        type = typeof(SupportedOSPlatformAttribute);
        type = typeof(TargetPlatformAttribute);
        type = typeof(UnsupportedOSPlatformAttribute);
        type = typeof(StackTraceHiddenAttribute);
        type = typeof(UnmanagedCallersOnlyAttribute);
        type = typeof(SuppressGCTransitionAttribute);
        type = typeof(DisableRuntimeMarshallingAttribute);
        type = typeof(RequiresUnreferencedCodeAttribute);
        type = typeof(UnreachableException);
        type = typeof(DebuggerDisableUserUnhandledExceptionsAttribute);
        type = typeof(EnumerationOptions);
        type = typeof(MatchType);
        type = typeof(MatchCasing);

        var collectionsMarshalList = new List<int> {1, 2, 3};
        CollectionsMarshal.SetCount(collectionsMarshalList, 5);
#if FeatureMemory && !WINDOWS_UWP
        var collectionsMarshalSpan = CollectionsMarshal.AsSpan(collectionsMarshalList);
#endif

        var isPow2Int = BitOperations.IsPow2(8);
        var isPow2Uint = BitOperations.IsPow2(8u);
        var isPow2Long = BitOperations.IsPow2(8L);
        var isPow2Ulong = BitOperations.IsPow2(8ul);
        var isPow2Nint = BitOperations.IsPow2((nint) 8);
        var isPow2Nuint = BitOperations.IsPow2((nuint) 8);

        var (key, value) = KeyValuePair.Create("a", "b");

#if NET6_0_OR_GREATER
        var (date, time, offset) = DateTimeOffset.Now;
        var (dateOnly, timeOnly) = DateTime.Now;
        var (hour, minute) = new TimeOnly();
#endif

        var (year, month, day) = DateTime.Now;
#if FeatureValueTask
        var completed = ValueTask.CompletedTask;
#endif
    }

#if FeatureValueTuple

    static (string value1, bool value2) NamedTupleMethod() =>
        new("value", false);

#endif

#pragma warning disable ExperimentalMethod
    static void ExperimentalMethodUsage() =>
        ExperimentalMethod();

    [Experimental("ExperimentalMethod")]
    static void ExperimentalMethod()
    {
    }
#pragma warning restore ExperimentalMethod

    [RequiresPreviewFeatures("This method uses a preview feature.")]
    void UsePreviewFeature()
    {
    }

    public static void ParamCollection(params List<string> collection)
    {
    }

    [OverloadResolutionPriority(1)]
    void Method(int x)
    {
    }

    [OverloadResolutionPriority(2)]
    void Method(string x)
    {
    }

    [OverloadResolutionPriority(3)]
    void Method(object x)
    {
    }

#if FeatureMemory
    void StringBuilder_ParamsSpan_Methods()
    {
        var builder = new StringBuilder();
        ReadOnlySpan<object?> objects = new object?[] { 1, 2 };
        ReadOnlySpan<string?> strings = new string?[] { "a", "b" };

        builder.AppendFormat("{0}{1}", objects);
        builder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}", objects);
        builder.AppendJoin(',', objects);
        builder.AppendJoin(',', strings);
        builder.AppendJoin("-", objects);
        builder.AppendJoin("-", strings);
    }
#endif

#if NETCOREAPP2_1_OR_GREATER
    void ImmutableDictionary_Methods()
    {
        ReadOnlySpan<KeyValuePair<string, int>> items = new KeyValuePair<string, int>[] { new("a", 1) };
        var withOverwrite = ImmutableDictionary.CreateRangeWithOverwrite<string, int>(items);
        withOverwrite = ImmutableDictionary.CreateRangeWithOverwrite(StringComparer.Ordinal, items);
    }
#endif

    void Interlocked_Narrow_Methods()
    {
        byte unsignedByte = 0;
        sbyte signedByte = 0;
        short signedShort = 0;
        ushort unsignedShort = 0;

        unsignedByte = Interlocked.Exchange(ref unsignedByte, 1);
        unsignedByte = Interlocked.CompareExchange(ref unsignedByte, 1, 0);
        signedByte = Interlocked.Exchange(ref signedByte, 1);
        signedByte = Interlocked.CompareExchange(ref signedByte, 1, 0);
        signedShort = Interlocked.Exchange(ref signedShort, 1);
        signedShort = Interlocked.CompareExchange(ref signedShort, 1, 0);
        unsignedShort = Interlocked.Exchange(ref unsignedShort, 1);
        unsignedShort = Interlocked.CompareExchange(ref unsignedShort, 1, 0);
    }

    void GuidUsage()
    {
        var guid = Guid.CreateVersion7();
        guid = Guid.CreateVersion7(timestamp: DateTimeOffset.UtcNow);
        var variant = guid.Variant;
        var version = guid.Version;
        var result = Guid.TryParse(s: "", provider: null, result: out guid);
#if FeatureMemory
        ReadOnlySpan<byte> byteSpan = default;
        result = Guid.TryParse(utf8Text: byteSpan, result: out guid);
        guid = Guid.Parse(utf8Text: byteSpan);

        Span<char> charSpan = default;
        result = Guid.TryParse(input: charSpan, result: out guid);
        result = Guid.TryParse(s: charSpan, provider: null, result: out guid);
        result = Guid.TryParseExact(input: charSpan, format: charSpan, result: out guid);

        var allBitsSet = Guid.AllBitsSet;
#endif
    }

#if FeatureMemory
    void IPAddressUsage()
    {
        ReadOnlySpan<char> charSpan = default;
        var address = IPAddress.Parse(charSpan);
        var result = IPAddress.TryParse(charSpan, out address);

        ReadOnlySpan<byte> byteSpan = default;
        address = IPAddress.Parse(byteSpan);
        result = IPAddress.TryParse(byteSpan, out address);
        result = IPAddress.IsValid(charSpan);
        result = IPAddress.IsValidUtf8(byteSpan);
    }
#endif

#if FeatureMemory
    void IdnMappingUsage()
    {
        var mapping = new IdnMapping();
        Span<char> destination = stackalloc char[64];
        var result = mapping.TryGetAscii("bücher.example".AsSpan(), destination, out var charsWritten);
        result = mapping.TryGetUnicode("xn--bcher-kva.example".AsSpan(), destination, out charsWritten);
    }
#endif

#if NETCOREAPP3_0_OR_GREATER
    async Task RuneUsage()
    {
        var rune = new Rune(0x10400);
        var textInfo = CultureInfo.InvariantCulture.TextInfo;
        var lower = textInfo.ToLower(rune);
        var upper = textInfo.ToUpper(rune);

        using var writer = new StringWriter();
        await writer.WriteAsync(rune);
        await writer.WriteLineAsync(rune);
    }
#endif

#if !NET || NET11_0_OR_GREATER
    [UnmanagedCallersOnly(AssociatedSourceType = typeof(Consume))]
    static void UnmanagedCallersOnlyUsage()
    {
    }
#endif

    void IPEndPointUsage()
    {
        var endpoint = IPEndPoint.Parse("127.0.0.1:80");
        var result = IPEndPoint.TryParse("127.0.0.1:80", out endpoint);

#if FeatureMemory
        ReadOnlySpan<char> charSpan = default;
        endpoint = IPEndPoint.Parse(charSpan);
        result = IPEndPoint.TryParse(charSpan, out endpoint);

        ReadOnlySpan<byte> byteSpan = default;
        endpoint = IPEndPoint.Parse(byteSpan);
        result = IPEndPoint.TryParse(byteSpan, out endpoint);

        var formatted = new IPEndPoint(IPAddress.Loopback, 80);
        Span<char> chars = stackalloc char[64];
        result = formatted.TryFormat(chars, out var charsWritten);
        Span<byte> bytes = stackalloc byte[64];
        result = formatted.TryFormat(bytes, out var bytesWritten);
#endif
    }

#if FeatureMemory
    void Base64UrlUsage()
    {
        ReadOnlySpan<byte> source = default;
        Span<char> charDest = default;
        Span<byte> byteDest = default;

        Base64Url.GetEncodedLength(0);
        Base64Url.GetMaxDecodedLength(0);

        Base64Url.EncodeToString(source);
        Base64Url.EncodeToChars(source, charDest);
        Base64Url.EncodeToChars(source, charDest, bytesConsumed: out _, charsWritten: out _, isFinalBlock: true);
        Base64Url.TryEncodeToChars(source, charDest, out _);
        Base64Url.EncodeToUtf8(source);
        Base64Url.EncodeToUtf8(source, byteDest);
        Base64Url.EncodeToUtf8(source, byteDest, bytesConsumed: out _, bytesWritten: out _, isFinalBlock: true);
        Base64Url.TryEncodeToUtf8(source, byteDest, out _);
        Base64Url.TryEncodeToUtf8InPlace(byteDest, 0, out _);

        ReadOnlySpan<char> charSource = default;
        Base64Url.DecodeFromChars(charSource);
        Base64Url.DecodeFromChars(charSource, byteDest);
        Base64Url.DecodeFromChars(charSource, byteDest, charsConsumed: out _, bytesWritten: out _, isFinalBlock: true);
        Base64Url.TryDecodeFromChars(charSource, byteDest, out _);
        Base64Url.DecodeFromUtf8(source);
        Base64Url.DecodeFromUtf8(source, byteDest);
        Base64Url.DecodeFromUtf8(source, byteDest, bytesConsumed: out _, bytesWritten: out _, isFinalBlock: true);
        Base64Url.TryDecodeFromUtf8(source, byteDest, out _);
        Base64Url.DecodeFromUtf8InPlace(byteDest);

        Base64Url.IsValid(charSource);
        Base64Url.IsValid(charSource, out _);
        Base64Url.IsValid(source);
        Base64Url.IsValid(source, out _);
    }
#endif

#if FeatureMemory
    void StreamWrappersUsage()
    {
        var bytes = new byte[10];

        using (Stream stringStream = new StringStream("text", Encoding.UTF8))
        {
            stringStream.Read(bytes, 0, bytes.Length);
        }

        using (var stringStream = new StringStream("text".AsMemory(), Encoding.UTF8))
        {
            Encoding encoding = stringStream.Encoding;
            stringStream.ReadByte();
        }

        using (Stream readOnly = new ReadOnlyMemoryStream(new ReadOnlyMemory<byte>(bytes)))
        {
            readOnly.Read(bytes, 0, bytes.Length);
        }

        using (Stream writable = new WritableMemoryStream(new Memory<byte>(bytes)))
        {
            writable.Write(bytes, 0, bytes.Length);
        }

        using (Stream sequenceStream = new System.Buffers.ReadOnlySequenceStream(new System.Buffers.ReadOnlySequence<byte>(bytes)))
        {
            sequenceStream.Read(bytes, 0, bytes.Length);
        }
    }

    void ArrayBufferWriterUsage()
    {
        var defaultCapacity = new System.Buffers.ArrayBufferWriter<byte>();
        System.Buffers.IBufferWriter<byte> bufferWriter = defaultCapacity;

        var writer = new System.Buffers.ArrayBufferWriter<byte>(16);
        Span<byte> span = writer.GetSpan(4);
        span[0] = 1;
        writer.Advance(1);
        Memory<byte> memory = writer.GetMemory(4);
        memory.Span[0] = 2;
        writer.Advance(1);
        ReadOnlyMemory<byte> writtenMemory = writer.WrittenMemory;
        ReadOnlySpan<byte> writtenSpan = writer.WrittenSpan;
        int writtenCount = writer.WrittenCount;
        int capacity = writer.Capacity;
        int freeCapacity = writer.FreeCapacity;
        writer.ResetWrittenCount();
        writer.Clear();
    }
#endif

#if FeatureMemory
    void Base64Usage()
    {
        ReadOnlySpan<byte> source = default;
        Span<char> charDest = default;
        Span<byte> byteDest = default;
        ReadOnlySpan<char> charSource = default;

        Base64.GetEncodedLength(0);
        Base64.GetMaxDecodedLength(0);
        Base64.EncodeToString(source);
        Base64.EncodeToChars(source);
        Base64.EncodeToChars(source, charDest);
        Base64.EncodeToChars(source, charDest, bytesConsumed: out _, charsWritten: out _, isFinalBlock: true);
        Base64.TryEncodeToChars(source, charDest, out _);
        Base64.EncodeToUtf8(source);
        Base64.EncodeToUtf8(source, byteDest);
        Base64.TryEncodeToUtf8(source, byteDest, out _);
        Base64.TryEncodeToUtf8InPlace(byteDest, 0, out _);
        Base64.DecodeFromChars(charSource);
        Base64.DecodeFromChars(charSource, byteDest);
        Base64.DecodeFromChars(charSource, byteDest, charsConsumed: out _, bytesWritten: out _, isFinalBlock: true);
        Base64.TryDecodeFromChars(charSource, byteDest, out _);
        Base64.DecodeFromUtf8(source);
        Base64.DecodeFromUtf8(source, byteDest);
        Base64.TryDecodeFromUtf8(source, byteDest, out _);
    }
#endif

#if FeatureMemory
    void BitConverter_Span_Methods()
    {
        var source = new byte[16];
        Span<byte> destination = stackalloc byte[16];

        var boolean = BitConverter.ToBoolean(source.AsSpan());
        var character = BitConverter.ToChar(source.AsSpan());
        var int16 = BitConverter.ToInt16(source.AsSpan());
        var int32 = BitConverter.ToInt32(source.AsSpan());
        var int64 = BitConverter.ToInt64(source.AsSpan());
        var single = BitConverter.ToSingle(source.AsSpan());
        var doubleValue = BitConverter.ToDouble(source.AsSpan());
        var uint16 = BitConverter.ToUInt16(source.AsSpan());
        var uint32 = BitConverter.ToUInt32(source.AsSpan());
        var uint64 = BitConverter.ToUInt64(source.AsSpan());

        var wroteBoolean = BitConverter.TryWriteBytes(destination, boolean);
        var wroteChar = BitConverter.TryWriteBytes(destination, character);
        var wroteInt16 = BitConverter.TryWriteBytes(destination, int16);
        var wroteInt32 = BitConverter.TryWriteBytes(destination, int32);
        var wroteInt64 = BitConverter.TryWriteBytes(destination, int64);
        var wroteSingle = BitConverter.TryWriteBytes(destination, single);
        var wroteDouble = BitConverter.TryWriteBytes(destination, doubleValue);
        var wroteUInt16 = BitConverter.TryWriteBytes(destination, uint16);
        var wroteUInt32 = BitConverter.TryWriteBytes(destination, uint32);
        var wroteUInt64 = BitConverter.TryWriteBytes(destination, uint64);
    }
#endif

    void TextWriter_CreateBroadcasting_Methods()
    {
        using var first = new StringWriter();
        using var second = new StringWriter();
        using var broadcast = TextWriter.CreateBroadcasting(first, second);
        broadcast.Write("value");
        broadcast.WriteLine();
        broadcast.Flush();
    }

#if NET6_0_OR_GREATER
    void ISOWeek_DateOnly_Methods()
    {
        var date = new DateOnly(2024, 1, 1);
        var week = ISOWeek.GetWeekOfYear(date);
        var year = ISOWeek.GetYear(date);
        date = ISOWeek.ToDateOnly(year, week, DayOfWeek.Monday);
    }
#endif

#if NET5_0_OR_GREATER
    void BitConverter_Half_Methods()
    {
        var value = (Half) 1.5f;
        var bytes = BitConverter.GetBytes(value);
        var int16Bits = BitConverter.HalfToInt16Bits(value);
        var uint16Bits = BitConverter.HalfToUInt16Bits(value);
        value = BitConverter.Int16BitsToHalf(int16Bits);
        value = BitConverter.UInt16BitsToHalf(uint16Bits);
        value = BitConverter.ToHalf(bytes, 0);
        value = BitConverter.ToHalf(bytes.AsSpan());
        var wrote = BitConverter.TryWriteBytes(bytes.AsSpan(), value);
    }
#endif

#if NET7_0_OR_GREATER
    void BitConverter_Int128_Methods()
    {
        var bytes = BitConverter.GetBytes((Int128) 1);
        var unsignedBytes = BitConverter.GetBytes((UInt128) 1);
        var signed = BitConverter.ToInt128(bytes, 0);
        signed = BitConverter.ToInt128(bytes.AsSpan());
        var unsigned = BitConverter.ToUInt128(unsignedBytes, 0);
        unsigned = BitConverter.ToUInt128(unsignedBytes.AsSpan());
        var wroteSigned = BitConverter.TryWriteBytes(bytes.AsSpan(), signed);
        var wroteUnsigned = BitConverter.TryWriteBytes(unsignedBytes.AsSpan(), unsigned);
    }
#endif

    void VolatileBarrierUsage()
    {
        Volatile.ReadBarrier();
        Volatile.WriteBarrier();
    }

    void UriSchemeDataUsage()
    {
        _ = Uri.UriSchemeData;
    }

#if FeatureMemory
    void UriEscapingUsage()
    {
        var escaped = Uri.EscapeDataString("a b".AsSpan());
        var unescaped = Uri.UnescapeDataString("a%20b".AsSpan());
        Span<char> destination = stackalloc char[10];
        var escapedOk = Uri.TryEscapeDataString("a b".AsSpan(), destination, out var escapedWritten);
        var unescapedOk = Uri.TryUnescapeDataString("a%20b".AsSpan(), destination, out var unescapedWritten);
    }
#endif

#if FeatureMemory
    void Utf16Usage()
    {
        ReadOnlySpan<char> chars = default;
        System.Text.Unicode.Utf16.IsValid(chars);
        System.Text.Unicode.Utf16.IndexOfInvalidSubsequence(chars);
    }
#endif

#if NETCOREAPP3_0_OR_GREATER && !RefsBclMemory
    void Utf8InvalidSubsequenceUsage()
    {
        ReadOnlySpan<byte> bytes = default;
        System.Text.Unicode.Utf8.IndexOfInvalidSubsequence(bytes);
    }
#endif

    void SHA256Usage()
    {
        SHA256.HashData(source: (byte[]) null!);
        SHA256.HashData(source: (Stream) null!);
#if FeatureValueTask
        SHA256.HashDataAsync(source: null!, cancellationToken: CancellationToken.None);
#endif
#if FeatureMemory
        Span<byte> span = default;
        ReadOnlySpan<byte> readOnlySpan = default;
        Memory<byte> memory = default;

        SHA256.HashData(source: (Stream) null!, destination: span);
        SHA256.HashData(source: readOnlySpan);
        SHA256.HashData(source: readOnlySpan, destination: span);
        SHA256.TryHashData(source: readOnlySpan, destination: span, bytesWritten: out _);
#if FeatureValueTask
        SHA256.HashDataAsync(source: null!, destination: memory);
        SHA256.HashDataAsync(source: null!, destination: memory, cancellationToken: CancellationToken.None);
#endif
#endif
    }

    void SHA512Usage()
    {
        SHA512.HashData(source: (byte[]) null!);
        SHA512.HashData(source: (Stream) null!);
#if FeatureValueTask
        SHA512.HashDataAsync(source: null!, cancellationToken: CancellationToken.None);
#endif
#if FeatureMemory
        Span<byte> span = default;
        ReadOnlySpan<byte> readOnlySpan = default;
        Memory<byte> memory = default;

        SHA512.HashData((Stream) null!, destination: span);
        SHA512.HashData(source: readOnlySpan);
        SHA512.HashData(source: readOnlySpan, destination: span);
        SHA512.TryHashData(source: readOnlySpan, destination: span, bytesWritten: out _);
#if FeatureValueTask
        SHA512.HashDataAsync(source: null!, destination: memory);
        SHA512.HashDataAsync(source: null!, destination: memory, cancellationToken: CancellationToken.None);
#endif
#endif
    }

    void SHA1Usage()
    {
        SHA1.HashData(source: (byte[]) null!);
        SHA1.HashData(source: (Stream) null!);
#if FeatureValueTask
        SHA1.HashDataAsync(source: null!, cancellationToken: CancellationToken.None);
#endif
#if FeatureMemory
        Span<byte> span = default;
        ReadOnlySpan<byte> readOnlySpan = default;
        Memory<byte> memory = default;

        SHA1.HashData(source: (Stream) null!, destination: span);
        SHA1.HashData(source: readOnlySpan);
        SHA1.HashData(source: readOnlySpan, destination: span);
        SHA1.TryHashData(source: readOnlySpan, destination: span, bytesWritten: out _);
#if FeatureValueTask
        SHA1.HashDataAsync(source: null!, destination: memory);
        SHA1.HashDataAsync(source: null!, destination: memory, cancellationToken: CancellationToken.None);
#endif
#endif
    }

    void SHA384Usage()
    {
        SHA384.HashData(source: (byte[]) null!);
        SHA384.HashData(source: (Stream) null!);
#if FeatureValueTask
        SHA384.HashDataAsync(source: null!, cancellationToken: CancellationToken.None);
#endif
#if FeatureMemory
        Span<byte> span = default;
        ReadOnlySpan<byte> readOnlySpan = default;
        Memory<byte> memory = default;

        SHA384.HashData(source: (Stream) null!, destination: span);
        SHA384.HashData(source: readOnlySpan);
        SHA384.HashData(source: readOnlySpan, destination: span);
        SHA384.TryHashData(source: readOnlySpan, destination: span, bytesWritten: out _);
#if FeatureValueTask
        SHA384.HashDataAsync(source: null!, destination: memory);
        SHA384.HashDataAsync(source: null!, destination: memory, cancellationToken: CancellationToken.None);
#endif
#endif
    }

    void MD5Usage()
    {
        MD5.HashData(source: (byte[]) null!);
        MD5.HashData(source: (Stream) null!);
#if FeatureValueTask
        MD5.HashDataAsync(source: null!, cancellationToken: CancellationToken.None);
#endif
#if FeatureMemory
        Span<byte> span = default;
        ReadOnlySpan<byte> readOnlySpan = default;
        Memory<byte> memory = default;

        MD5.HashData(source: (Stream) null!, destination: span);
        MD5.HashData(source: readOnlySpan);
        MD5.HashData(source: readOnlySpan, destination: span);
        MD5.TryHashData(source: readOnlySpan, destination: span, bytesWritten: out _);
#if FeatureValueTask
        MD5.HashDataAsync(source: null!, destination: memory);
        MD5.HashDataAsync(source: null!, destination: memory, cancellationToken: CancellationToken.None);
#endif
#endif
    }

    void CryptographicOperationsUsage()
    {
        var name = HashAlgorithmName.SHA256;

        CryptographicOperations.HashData(name, (byte[]) null!);
        CryptographicOperations.HashData(name, (Stream) null!);
        CryptographicOperations.HmacData(name, (byte[]) null!, (byte[]) null!);
        CryptographicOperations.HmacData(name, (byte[]) null!, (Stream) null!);
        CryptographicOperations.VerifyHmac(name, (byte[]) null!, (byte[]) null!, (byte[]) null!);
        CryptographicOperations.VerifyHmac(name, (byte[]) null!, (Stream) null!, (byte[]) null!);
#if FeatureValueTask
        CryptographicOperations.HashDataAsync(name, (Stream) null!, CancellationToken.None);
        CryptographicOperations.HmacDataAsync(name, (byte[]) null!, (Stream) null!, CancellationToken.None);
        CryptographicOperations.VerifyHmacAsync(name, (byte[]) null!, (Stream) null!, (byte[]) null!, CancellationToken.None);
#endif
#if FeatureMemory
        Span<byte> span = default;
        ReadOnlySpan<byte> readOnlySpan = default;
        Memory<byte> memory = default;
        ReadOnlyMemory<byte> readOnlyMemory = default;

        CryptographicOperations.FixedTimeEquals(readOnlySpan, readOnlySpan);
        CryptographicOperations.FixedTimeEquals(readOnlySpan, (byte) 0);
        CryptographicOperations.ZeroMemory(span);
        CryptographicOperations.HashData(name, readOnlySpan);
        CryptographicOperations.HashData(name, readOnlySpan, span);
        CryptographicOperations.HashData(name, (Stream) null!, span);
        CryptographicOperations.TryHashData(name, readOnlySpan, span, out _);
        CryptographicOperations.HmacData(name, readOnlySpan, readOnlySpan);
        CryptographicOperations.HmacData(name, readOnlySpan, readOnlySpan, span);
        CryptographicOperations.HmacData(name, readOnlySpan, (Stream) null!);
        CryptographicOperations.HmacData(name, readOnlySpan, (Stream) null!, span);
        CryptographicOperations.TryHmacData(name, readOnlySpan, readOnlySpan, span, out _);
        CryptographicOperations.VerifyHmac(name, readOnlySpan, readOnlySpan, readOnlySpan);
        CryptographicOperations.VerifyHmac(name, readOnlySpan, (Stream) null!, readOnlySpan);
#if FeatureValueTask
        CryptographicOperations.HashDataAsync(name, (Stream) null!, memory);
        CryptographicOperations.HashDataAsync(name, (Stream) null!, memory, CancellationToken.None);
        CryptographicOperations.HmacDataAsync(name, readOnlyMemory, (Stream) null!);
        CryptographicOperations.HmacDataAsync(name, readOnlyMemory, (Stream) null!, CancellationToken.None);
        CryptographicOperations.HmacDataAsync(name, readOnlyMemory, (Stream) null!, memory, CancellationToken.None);
        CryptographicOperations.VerifyHmacAsync(name, readOnlyMemory, (Stream) null!, readOnlyMemory);
        CryptographicOperations.VerifyHmacAsync(name, readOnlyMemory, (Stream) null!, readOnlyMemory, CancellationToken.None);
#endif
#endif
    }

    void HmacVerifyUsage()
    {
        HMACMD5.Verify((byte[]) null!, (byte[]) null!, (byte[]) null!);
        HMACMD5.Verify((byte[]) null!, (Stream) null!, (byte[]) null!);
        HMACSHA1.Verify((byte[]) null!, (byte[]) null!, (byte[]) null!);
        HMACSHA1.Verify((byte[]) null!, (Stream) null!, (byte[]) null!);
        HMACSHA256.Verify((byte[]) null!, (byte[]) null!, (byte[]) null!);
        HMACSHA256.Verify((byte[]) null!, (Stream) null!, (byte[]) null!);
        HMACSHA384.Verify((byte[]) null!, (byte[]) null!, (byte[]) null!);
        HMACSHA384.Verify((byte[]) null!, (Stream) null!, (byte[]) null!);
        HMACSHA512.Verify((byte[]) null!, (byte[]) null!, (byte[]) null!);
        HMACSHA512.Verify((byte[]) null!, (Stream) null!, (byte[]) null!);
#if FeatureValueTask
        HMACMD5.VerifyAsync((byte[]) null!, (Stream) null!, (byte[]) null!, CancellationToken.None);
        HMACSHA1.VerifyAsync((byte[]) null!, (Stream) null!, (byte[]) null!, CancellationToken.None);
        HMACSHA256.VerifyAsync((byte[]) null!, (Stream) null!, (byte[]) null!, CancellationToken.None);
        HMACSHA384.VerifyAsync((byte[]) null!, (Stream) null!, (byte[]) null!, CancellationToken.None);
        HMACSHA512.VerifyAsync((byte[]) null!, (Stream) null!, (byte[]) null!, CancellationToken.None);
#endif
#if FeatureMemory
        ReadOnlySpan<byte> readOnlySpan = default;
        ReadOnlyMemory<byte> readOnlyMemory = default;

        HMACMD5.Verify(readOnlySpan, readOnlySpan, readOnlySpan);
        HMACMD5.Verify(readOnlySpan, (Stream) null!, readOnlySpan);
        HMACSHA1.Verify(readOnlySpan, readOnlySpan, readOnlySpan);
        HMACSHA1.Verify(readOnlySpan, (Stream) null!, readOnlySpan);
        HMACSHA256.Verify(readOnlySpan, readOnlySpan, readOnlySpan);
        HMACSHA256.Verify(readOnlySpan, (Stream) null!, readOnlySpan);
        HMACSHA384.Verify(readOnlySpan, readOnlySpan, readOnlySpan);
        HMACSHA384.Verify(readOnlySpan, (Stream) null!, readOnlySpan);
        HMACSHA512.Verify(readOnlySpan, readOnlySpan, readOnlySpan);
        HMACSHA512.Verify(readOnlySpan, (Stream) null!, readOnlySpan);
#if FeatureValueTask
        HMACMD5.VerifyAsync(readOnlyMemory, (Stream) null!, readOnlyMemory, CancellationToken.None);
        HMACSHA1.VerifyAsync(readOnlyMemory, (Stream) null!, readOnlyMemory, CancellationToken.None);
        HMACSHA256.VerifyAsync(readOnlyMemory, (Stream) null!, readOnlyMemory, CancellationToken.None);
        HMACSHA384.VerifyAsync(readOnlyMemory, (Stream) null!, readOnlyMemory, CancellationToken.None);
        HMACSHA512.VerifyAsync(readOnlyMemory, (Stream) null!, readOnlyMemory, CancellationToken.None);
#endif
#endif
#if NET8_0_OR_GREATER
        HMACSHA3_256.Verify((byte[]) null!, (byte[]) null!, (byte[]) null!);
        HMACSHA3_256.Verify((byte[]) null!, (Stream) null!, (byte[]) null!);
        HMACSHA3_256.Verify(readOnlySpan, readOnlySpan, readOnlySpan);
        HMACSHA3_256.Verify(readOnlySpan, (Stream) null!, readOnlySpan);
        HMACSHA3_256.VerifyAsync((byte[]) null!, (Stream) null!, (byte[]) null!, CancellationToken.None);
        HMACSHA3_256.VerifyAsync(readOnlyMemory, (Stream) null!, readOnlyMemory, CancellationToken.None);
        HMACSHA3_384.Verify((byte[]) null!, (byte[]) null!, (byte[]) null!);
        HMACSHA3_384.Verify((byte[]) null!, (Stream) null!, (byte[]) null!);
        HMACSHA3_384.Verify(readOnlySpan, readOnlySpan, readOnlySpan);
        HMACSHA3_384.Verify(readOnlySpan, (Stream) null!, readOnlySpan);
        HMACSHA3_384.VerifyAsync((byte[]) null!, (Stream) null!, (byte[]) null!, CancellationToken.None);
        HMACSHA3_384.VerifyAsync(readOnlyMemory, (Stream) null!, readOnlyMemory, CancellationToken.None);
        HMACSHA3_512.Verify((byte[]) null!, (byte[]) null!, (byte[]) null!);
        HMACSHA3_512.Verify((byte[]) null!, (Stream) null!, (byte[]) null!);
        HMACSHA3_512.Verify(readOnlySpan, readOnlySpan, readOnlySpan);
        HMACSHA3_512.Verify(readOnlySpan, (Stream) null!, readOnlySpan);
        HMACSHA3_512.VerifyAsync((byte[]) null!, (Stream) null!, (byte[]) null!, CancellationToken.None);
        HMACSHA3_512.VerifyAsync(readOnlyMemory, (Stream) null!, readOnlyMemory, CancellationToken.None);
#endif
    }

#if !NETFRAMEWORK || NET471_OR_GREATER
    void IncrementalHashUsage(IncrementalHash hash)
    {
        hash.VerifyHashAndReset((byte[]) null!);
#if FeatureMemory
        hash.VerifyHashAndReset(ReadOnlySpan<byte>.Empty);
#endif
#if NET5_0_OR_GREATER
        hash.VerifyCurrentHash((byte[]) null!);
        hash.VerifyCurrentHash(ReadOnlySpan<byte>.Empty);
#endif
    }
#endif

#if NET9_0_OR_GREATER
    void KmacUsage(Kmac128 kmac128, Kmac256 kmac256, KmacXof128 kmacXof128, KmacXof256 kmacXof256)
    {
        kmac128.VerifyCurrentHash((byte[]) null!);
        kmac128.VerifyCurrentHash(ReadOnlySpan<byte>.Empty);
        kmac128.VerifyHashAndReset((byte[]) null!);
        kmac128.VerifyHashAndReset(ReadOnlySpan<byte>.Empty);
        kmac256.VerifyCurrentHash((byte[]) null!);
        kmac256.VerifyCurrentHash(ReadOnlySpan<byte>.Empty);
        kmac256.VerifyHashAndReset((byte[]) null!);
        kmac256.VerifyHashAndReset(ReadOnlySpan<byte>.Empty);
        kmacXof128.VerifyCurrentHash((byte[]) null!);
        kmacXof128.VerifyCurrentHash(ReadOnlySpan<byte>.Empty);
        kmacXof128.VerifyHashAndReset((byte[]) null!);
        kmacXof128.VerifyHashAndReset(ReadOnlySpan<byte>.Empty);
        kmacXof256.VerifyCurrentHash((byte[]) null!);
        kmacXof256.VerifyCurrentHash(ReadOnlySpan<byte>.Empty);
        kmacXof256.VerifyHashAndReset((byte[]) null!);
        kmacXof256.VerifyHashAndReset(ReadOnlySpan<byte>.Empty);
    }
#endif

#if FeatureMemory

    void CollectionBuilderAttribute()
    {
        MyCollection myCollection = [1, 2, 3, 4, 5];
    }

    [CollectionBuilder(typeof(MyCollection), nameof(Create))]
    class MyCollection(ReadOnlySpan<int> initValues)
    {
        int[] values = initValues.ToArray();
        public IEnumerator<int> GetEnumerator() => ((IEnumerable<int>) values).GetEnumerator();

        public static MyCollection Create(ReadOnlySpan<int> values) => new(values);
    }

#endif

#if FeatureValueTuple

    void Ranges()
    {
        var range = "value"[1..];
        var index = "value"[^2];
        // named constructor parameters must match the BCL (lowercase start/end)
        var namedRange = new Range(start: Index.Start, end: Index.End);
        //Array not supported due to no RuntimeHelpers.GetSubArray
        // var subArray = new[]
        // {
        //     "value1",
        //     "value2"
        // }[..1];
    }

#endif

#if FeatureMemory
    void BitConverter_Methods()
    {
        var floatFromInt = BitConverter.Int32BitsToSingle(0x3F800000);
        var intFromFloat = BitConverter.SingleToInt32Bits(1.0f);
        var floatFromUInt = BitConverter.UInt32BitsToSingle(0x3F800000u);
        var uintFromFloat = BitConverter.SingleToUInt32Bits(1.0f);
        var doubleFromULong = BitConverter.UInt64BitsToDouble(0x3FF0000000000000ul);
        var ulongFromDouble = BitConverter.DoubleToUInt64Bits(1.0);
    }

    void BitArray_Methods()
    {
        var bitArray = new BitArray(8, true);
        bool hasAllSet = bitArray.HasAllSet();
        bool hasAnySet = bitArray.HasAnySet();
        int popCount = bitArray.PopCount();
    }

    void BinaryPrimitives_Methods()
    {
        var buffer = new byte[8];
        Span<byte> span = buffer;
        ReadOnlySpan<byte> roSpan = buffer;

        var d1 = BinaryPrimitives.ReadDoubleBigEndian(roSpan);
        var d2 = BinaryPrimitives.ReadDoubleLittleEndian(roSpan);
        var f1 = BinaryPrimitives.ReadSingleBigEndian(roSpan);
        var f2 = BinaryPrimitives.ReadSingleLittleEndian(roSpan);

        BinaryPrimitives.TryReadDoubleBigEndian(roSpan, out _);
        BinaryPrimitives.TryReadDoubleLittleEndian(roSpan, out _);
        BinaryPrimitives.TryReadSingleBigEndian(roSpan, out _);
        BinaryPrimitives.TryReadSingleLittleEndian(roSpan, out _);

        BinaryPrimitives.WriteDoubleBigEndian(span, 1.0);
        BinaryPrimitives.WriteDoubleLittleEndian(span, 1.0);
        BinaryPrimitives.WriteSingleBigEndian(span, 1.0f);
        BinaryPrimitives.WriteSingleLittleEndian(span, 1.0f);

        BinaryPrimitives.TryWriteDoubleBigEndian(span, 1.0);
        BinaryPrimitives.TryWriteDoubleLittleEndian(span, 1.0);
        BinaryPrimitives.TryWriteSingleBigEndian(span, 1.0f);
        BinaryPrimitives.TryWriteSingleLittleEndian(span, 1.0f);
    }
#endif

    void Log10_Methods()
    {
        byte byteLog10 = byte.Log10(100);
        sbyte sbyteLog10 = sbyte.Log10(100);
        short shortLog10 = short.Log10(100);
        ushort ushortLog10 = ushort.Log10(100);
        int intLog10 = int.Log10(100);
        uint uintLog10 = uint.Log10(100);
        long longLog10 = long.Log10(100);
        ulong ulongLog10 = ulong.Log10(100);
        nint nintLog10 = nint.Log10(100);
        nuint nuintLog10 = nuint.Log10(100);
#if NET7_0_OR_GREATER
        Int128 int128Log10 = Int128.Log10(100);
        UInt128 uint128Log10 = UInt128.Log10(100);
#endif
    }

    void BigMul_Methods()
    {
        long intBigMul = int.BigMul(2, 3);
        ulong uintBigMul = uint.BigMul(2, 3);
        long mathHigh = Math.BigMul(2L, 3L, out var mathLow);
        ulong mathUnsignedHigh = Math.BigMul(2UL, 3UL, out var mathUnsignedLow);
        nint nintBigMul = nint.BigMul(2, 3, out var nintLower);
        nuint nuintBigMul = nuint.BigMul(2, 3, out var nuintLower);
#if NET7_0_OR_GREATER
        Int128 longBigMul = long.BigMul(2, 3);
        UInt128 ulongBigMul = ulong.BigMul(2, 3);
        Int128 int128BigMul = Int128.BigMul(2, 3, out var int128Lower);
        UInt128 uint128BigMul = UInt128.BigMul(2, 3, out var uint128Lower);
#endif
    }

    void Byte_Methods()
    {
        byte.TryParse(s: "1", provider: null, result: out _);
#if FeatureMemory
        byte.TryParse(utf8Text: "1"u8, provider: null, result: out _);
        byte.TryParse(s: ['1'], result: out _);
        byte.TryParse(s: ['1'], provider: null, result: out _);
        byte.TryParse(utf8Text: "1"u8, style: NumberStyles.Integer, provider: null, result: out _);
        byte.TryParse(utf8Text: "1"u8, result: out _);
        byte.TryParse(s: ['1'], style: NumberStyles.Integer, provider: null, result: out _);
#endif
    }

#if FeatureMemory
    void Convert_Methods()
    {
        Convert.TryFromBase64Chars("SGVsbG8=".AsSpan(), stackalloc byte[5], out _);
        Convert.TryFromBase64String("SGVsbG8=", stackalloc byte[5], out _);
        Convert.TryToBase64Chars("Hello"u8, stackalloc char[8], out _);
        Convert.TryToHexString(new byte[] { 0x0F }.AsSpan(), stackalloc char[2], out _);
        Convert.TryToHexString(new byte[] { 0x0F }.AsSpan(), stackalloc byte[2], out _);
        Convert.TryToHexStringLower(new byte[] { 0x0F }.AsSpan(), stackalloc char[2], out _);
        Convert.TryToHexStringLower(new byte[] { 0x0F }.AsSpan(), stackalloc byte[2], out _);
        Convert.FromHexString("0F".AsSpan(), stackalloc byte[1], out _, out _);
        Convert.FromHexString("0F", stackalloc byte[1], out _, out _);
        Convert.FromHexString("0F"u8);
        Convert.FromHexString("0F"u8, stackalloc byte[1], out _, out _);
    }
#endif

    void CancellationToken_Methods()
    {
        var source = new CancellationTokenSource();
        var token = source.Token;
        token.UnsafeRegister(_ =>
        {
        }, null);
        token.UnsafeRegister((_, _) =>
        {
        }, null);
    }

    async Task CancellationTokenSource_Methods()
    {
        var source = new CancellationTokenSource();
        await source.CancelAsync();
    }

    void Char_Methods()
    {
        var isAscii = char.IsAscii('\u0000');
        var isAsciiLetterOrDigit = char.IsAsciiLetterOrDigit('\u0061');
        var isAsciiLetter = char.IsAsciiLetter('\u007a');
        var isAsciiLetterUpper = char.IsAsciiLetterUpper('\u0045');
        var isAsciiLetterLower = char.IsAsciiLetterLower('\u0040');
        var isAsciiDigit = char.IsAsciiDigit('\u0035');
        var isAsciiHexDigit = char.IsAsciiHexDigit('\u0066');
        var isAsciiHexDigitLower = char.IsAsciiHexDigitLower('\u0063');
        var isAsciiHexDigitUpper = char.IsAsciiHexDigitUpper('\u0041');
        var charEquals = 'A'.Equals('a', StringComparison.OrdinalIgnoreCase);
        var isBetween = char.IsBetween('c', 'a', 'z');
        char toLowerOrdinalChar = char.ToLowerOrdinal('A');
        char toUpperOrdinalChar = char.ToUpperOrdinal('a');

        string toLowerOrdinal = "ABC".ToLowerOrdinal();
        string toUpperOrdinal = "abc".ToUpperOrdinal();

#if FeatureMemory
        Span<char> casingDestination = new char[3];
        int loweredCount = "ABC".AsSpan().ToLowerOrdinal(casingDestination);
        int upperedCount = "abc".AsSpan().ToUpperOrdinal(casingDestination);
#endif

#if NETCOREAPP3_0_OR_GREATER
        Rune loweredRune = Rune.ToLowerOrdinal(new('A'));
        Rune upperedRune = Rune.ToUpperOrdinal(new('a'));
        bool runeEquals = new Rune('A').Equals(new('a'), StringComparison.OrdinalIgnoreCase);
#endif
    }

    class WithMethods
    {
        public void NonGenericMethod(string value) { }
        public void GenericMethod<T>(string value) { }
        public void GenericMethod<T1, T2>(string value, int count) { }
    }

    void Type_GetMethod()
    {
        var type = typeof(WithMethods);

        // Non-generic method
        var nonGeneric = type.GetMethod("NonGenericMethod", 0, BindingFlags.Public | BindingFlags.Instance, [typeof(string)]);

        // Generic method with 1 type parameter
        var generic1 = type.GetMethod("GenericMethod", 1, BindingFlags.Public | BindingFlags.Instance, [typeof(string)]);

        // Generic method with 2 type parameters
        var generic2 = type.GetMethod("GenericMethod", 2, BindingFlags.Public | BindingFlags.Instance, [typeof(string), typeof(int)]);
    }

    void ConcurrentDictionary_Methods()
    {
        var dict = new ConcurrentDictionary<string, int>();
        var value = dict.GetOrAdd("Hello", static (_, arg) => arg.Length, "World");
    }

#if FeatureMemory
    void String_Normalize()
    {
        var span = "Café".AsSpan();
        var normalizedLength = span.GetNormalizedLength(NormalizationForm.FormC);
        var isNormalized = span.IsNormalized(NormalizationForm.FormC);
        Span<char> destination = new char[10];
        var tryNormalize = span.TryNormalize(destination, out var chars, NormalizationForm.FormC);
    }
#endif

#if NET9_0_OR_GREATER
    void OrderedDictionary_Methods()
    {
        var dict = new OrderedDictionary<string, int>();
        var result = dict.TryAdd("Hello", 1, out var index1);
        result = dict.TryGetValue("Hello", out var value, out var index2);
    }
#endif

    void ConcurrentBag_Methods()
    {
        var bag = new ConcurrentBag<string>();
        bag.Clear();
    }

    void ConditionalWeakTable_Methods()
    {
        var table = new ConditionalWeakTable<string, string>();
        table.Remove("key", out _);
    }

    void ConcurrentQueue_Methods()
    {
        var queue = new ConcurrentQueue<string>();
        queue.Clear();
    }

    void Dictionary_Methods()
    {
        var dictionary = new Dictionary<string, string?> {{"key", "value"}};
        dictionary.GetValueOrDefault("key");
        dictionary.GetValueOrDefault("key", "default");
        dictionary.TryAdd("key", "value");
        dictionary.Remove("key");
        dictionary.EnsureCapacity(1);
        dictionary.TrimExcess(1);
        dictionary.TrimExcess();

        IDictionary<string, string?> iDictionary = dictionary;
        iDictionary.TryAdd("key", "value");
        iDictionary.TryAdd("key", "value");
        iDictionary.Remove("key");

        IEnumerable<KeyValuePair<string, string?>> pairs = dictionary;
        pairs.ToDictionary();
        pairs.ToDictionary(StringComparer.Ordinal);
    }

#if !NET9_0_OR_GREATER
    void Dictionary_AlternateLookup()
    {
        var dictionary = new Dictionary<KeyHolder, int>(new KeyHolderAlternateComparer());
        var lookup = dictionary.GetAlternateLookup<KeyHolder, int, string>();
        _ = lookup.Dictionary;
        lookup.ContainsKey("a");
        lookup.TryAdd("a", 1);
        lookup.TryGetValue("a", out var value);
        lookup.TryGetValue("a", out var actualKey, out value);
        lookup["a"] = 2;
        _ = lookup["a"];
        lookup.Remove("a");
        lookup.Remove("a", out actualKey, out value);

        if (dictionary.TryGetAlternateLookup<KeyHolder, int, string>(out var maybeLookup))
        {
            _ = maybeLookup.Dictionary;
        }
    }

    class KeyHolder
    {
        public string Name { get; set; } = "";
    }

    class KeyHolderAlternateComparer :
        IEqualityComparer<KeyHolder>,
        IAlternateEqualityComparer<string, KeyHolder>
    {
        public bool Equals(KeyHolder? x, KeyHolder? y) => x?.Name == y?.Name;
        public int GetHashCode(KeyHolder target) => target.Name.GetHashCode();
        public bool Equals(string alternate, KeyHolder other) => alternate == other.Name;
        public int GetHashCode(string alternate) => alternate.GetHashCode();
        public KeyHolder Create(string alternate) => new() { Name = alternate };
    }
#endif

    void Lock_Methods()
    {
        var locker = new Lock();
        var held = locker.IsHeldByCurrentThread;
        locker.Enter();
    }

    #if PolyArgumentExceptions

    #region ArgumentExceptionUsage

    void ArgumentExceptionExample(Order order, Customer customer, string customerId, string email, decimal discountPercentage, int quantity)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(customer);
        ArgumentException.ThrowIfNullOrWhiteSpace(customerId);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(discountPercentage, 100m);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        this.order = order;
        this.customer = customer;
        this.customerId = customerId;
        this.email = email;
        this.discountPercentage = discountPercentage;
        this.quantity = quantity;
    }

    void ObjectDisposedExceptionExample(bool isDisposed)
    {
        ObjectDisposedException.ThrowIf(isDisposed, this);
        ObjectDisposedException.ThrowIf(isDisposed, typeof(Consume));
    }

    #endregion

    #endif

    #if PolyEnsure

    #region EnsureUsage

    void EnsureExample(Order order, Customer customer, string customerId, string email, decimal discountPercentage, int quantity)
    {
        this.order = Ensure.NotNull(order);
        this.customer = Ensure.NotNull(customer);
        this.customerId = Ensure.NotNullOrWhiteSpace(customerId);
        this.email = Ensure.NotNullOrWhiteSpace(email);
        this.discountPercentage = Ensure.NotGreaterThan(discountPercentage, 100m);
        this.quantity = Ensure.NotNegativeOrZero(quantity);
    }

    #endregion

    #endif

    decimal discountPercentage;
    int quantity;
    string email = null!;
    string customerId = null!;
    Customer customer = null!;
    Order order = null!;

    class Customer;

    class Order;

    void DateTime_Methods()
    {
        var invariant = CultureInfo.InvariantCulture;
        var parsed = DateTime.TryParse("2024-03-15", invariant, out var dateTime);
        parsed = DateTimeOffset.TryParse("2024-03-15", invariant, out var dateTimeOffset);
#if FeatureMemory
        parsed = DateTime.TryParse("2024-03-15".AsSpan(), out dateTime);
        parsed = DateTime.TryParse("2024-03-15".AsSpan(), invariant, out dateTime);
        parsed = DateTime.TryParse("2024-03-15".AsSpan(), invariant, DateTimeStyles.None, out dateTime);
        parsed = DateTime.TryParseExact("2024-03-15".AsSpan(), "yyyy-MM-dd", invariant, DateTimeStyles.None, out dateTime);
        parsed = DateTime.TryParseExact("2024-03-15".AsSpan(), "yyyy-MM-dd".AsSpan(), invariant, DateTimeStyles.None, out dateTime);
        parsed = DateTimeOffset.TryParse("2024-03-15".AsSpan(), out dateTimeOffset);
        parsed = DateTimeOffset.TryParse("2024-03-15".AsSpan(), invariant, out dateTimeOffset);
        parsed = DateTimeOffset.TryParse("2024-03-15".AsSpan(), invariant, DateTimeStyles.None, out dateTimeOffset);
        parsed = DateTimeOffset.TryParseExact("2024-03-15".AsSpan(), "yyyy-MM-dd", invariant, DateTimeStyles.None, out dateTimeOffset);
        parsed = DateTimeOffset.TryParseExact("2024-03-15".AsSpan(), "yyyy-MM-dd".AsSpan(), invariant, DateTimeStyles.None, out dateTimeOffset);
#endif
    }

    void Decimal_Methods()
    {
        decimal.TryParse(s: "1", provider: null, result: out _);
#if FeatureMemory
        decimal.TryParse(utf8Text: "1"u8, provider: null, result: out _);
        decimal.TryParse(s: ['1'], result: out _);
        decimal.TryParse(s: ['1'], provider: null, result: out _);
        decimal.TryParse(utf8Text: "1"u8, style: NumberStyles.Integer, provider: null, result: out _);
        decimal.TryParse(utf8Text: "1"u8, result: out _);
        decimal.TryParse(s: ['1'], style: NumberStyles.Integer, provider: null, result: out _);
#endif
    }

#if FeatureNumerics && FeatureMemory
    void BigInteger_Methods()
    {
        BigInteger.Parse(utf8Text: "1"u8);
        BigInteger.Parse(utf8Text: "1"u8, style: NumberStyles.Integer, provider: null);
        BigInteger.Parse(utf8Text: "1"u8, provider: null);
        BigInteger.TryParse(utf8Text: "1"u8, result: out _);
        BigInteger.TryParse(utf8Text: "1"u8, style: NumberStyles.Integer, provider: null, result: out _);
        BigInteger.TryParse(utf8Text: "1"u8, provider: null, result: out _);
        BigInteger.One.TryFormat(utf8Destination: new byte[10], bytesWritten: out _);
        BigInteger.One.TryFormat(utf8Destination: new byte[10], bytesWritten: out _, format: "N0", provider: null);
    }
#endif

#if FeatureNumerics && NET7_0_OR_GREATER
    void Complex_Methods()
    {
        Complex.TryParse(utf8Text: "1"u8, style: NumberStyles.Float, provider: null, result: out _);
        Complex.TryParse(utf8Text: "1"u8, provider: null, result: out _);
    }
#endif

    void Double_Methods()
    {
        double.TryParse(s: "1", provider: null, result: out _);
#if FeatureMemory
        double.TryParse(utf8Text: "1"u8, provider: null, result: out _);
        double.TryParse(s: ['1'], result: out _);
        double.TryParse(s: ['1'], provider: null, result: out _);
        double.TryParse(utf8Text: "1"u8, style: NumberStyles.Integer, provider: null, result: out _);
        double.TryParse(utf8Text: "1"u8, result: out _);
        double.TryParse(s: ['1'], style: NumberStyles.Integer, provider: null, result: out _);
#endif
    }

    void DictionaryEntry_Methods()
    {
        var entry = new DictionaryEntry("key", "value");
        var (key, value) = entry;
    }

    void ExceptionDispatchInfo_Methods()
    {
        var ex = new Exception("test");
        ExceptionDispatchInfo.SetCurrentStackTrace(ex);
    }

    void EqualityComparer_Methods()
    {
        var comparer = EqualityComparer<int>.Create((x, y) => x == y, x => x);
        comparer = EqualityComparer<int>.Create((x, y) => x == y);
        comparer = EqualityComparer<int>.Create(x => x);
        comparer = EqualityComparer<int>.Create(x => x, EqualityComparer<int>.Default);
    }

    void Enum_Methods()
    {
        var values = Enum.GetValuesAsUnderlyingType(typeof(DayOfWeek));
        values = Enum.GetValuesAsUnderlyingType<DayOfWeek>();
    }

    void Encoding_Methods()
    {
        var latin1 = Encoding.Latin1;
#if FeatureMemory
        var preamble = Encoding.UTF8.Preamble;
#endif
    }

    void Encoder_Methods()
    {
#if FeatureMemory
        var encoder = Encoding.UTF8.GetEncoder();
        var bytes = new byte[16];
        encoder.Convert("text".AsSpan(), bytes.AsSpan(), true, out var charsUsed, out var bytesUsed, out var completed);
#endif
    }

    void Environment_Methods()
    {
        var processPath = Environment.ProcessPath;
    }

    void EnumerationOptions_Methods()
    {
        var options = new EnumerationOptions
        {
            RecurseSubdirectories = true,
            BufferSize = 4096,
            AttributesToSkip = FileAttributes.ReadOnly,
            MatchType = MatchType.Win32,
            MatchCasing = MatchCasing.CaseInsensitive,
            ReturnSpecialDirectories = true
        };
        var recurse = options.RecurseSubdirectories;
        var buffer = options.BufferSize;
        var attrs = options.AttributesToSkip;
        var matchType = options.MatchType;
        var matchCasing = options.MatchCasing;
        var special = options.ReturnSpecialDirectories;
    }

    void Directory_Methods_WithEnumerationOptions()
    {
        var options = new EnumerationOptions();
        var files = Directory.EnumerateFiles(".", "*", options);
        var dirs = Directory.EnumerateDirectories(".", "*", options);
        var entries = Directory.EnumerateFileSystemEntries(".", "*", options);
        var filesArray = Directory.GetFiles(".", "*", options);
        var dirsArray = Directory.GetDirectories(".", "*", options);
        var entriesArray = Directory.GetFileSystemEntries(".", "*", options);
    }

#if NETFRAMEWORK || NETSTANDARD && !NETSTANDARD2_1_OR_GREATER || NETCOREAPP2_0
    void DirectoryInfo_Methods_WithEnumerationOptions()
    {
        var dirInfo = new DirectoryInfo(".");
        var options = new EnumerationOptions();
        var files = dirInfo.EnumerateFiles("*", options);
        var dirs = dirInfo.EnumerateDirectories("*", options);
        var entries = dirInfo.EnumerateFileSystemInfos("*", options);
        var filesArray = dirInfo.GetFiles("*", options);
        var dirsArray = dirInfo.GetDirectories("*", options);
        var entriesArray = dirInfo.GetFileSystemInfos("*", options);
    }
#else
    void DirectoryInfo_Methods_WithEnumerationOptions()
    {
        var dirInfo = new DirectoryInfo(".");
        var options = new EnumerationOptions();
        var files = dirInfo.EnumerateFiles("*", options);
        var dirs = dirInfo.EnumerateDirectories("*", options);
        var entries = dirInfo.EnumerateFileSystemInfos("*", options);
        var filesArray = dirInfo.GetFiles("*", options);
        var dirsArray = dirInfo.GetDirectories("*", options);
        var entriesArray = dirInfo.GetFileSystemInfos("*", options);
    }
#endif

    void Directory_CreateTempSubdirectory()
    {
        var tempDir = Directory.CreateTempSubdirectory();
        tempDir = Directory.CreateTempSubdirectory("prefix");
        tempDir.Delete(true);
    }

    void Stopwatch_Methods()
    {
        var timestamp = Stopwatch.GetTimestamp();
        var elapsed = Stopwatch.GetElapsedTime(timestamp);
        elapsed = Stopwatch.GetElapsedTime(timestamp, Stopwatch.GetTimestamp());
    }

#if NET471_OR_GREATER || NETCOREAPP || NETSTANDARD2_1_OR_GREATER
    void RuntimeFeature_Methods()
    {
        var supported = RuntimeFeature.IsMultithreadingSupported;
    }
#endif

    void Path_Methods()
    {
        var relative = Path.GetRelativePath("/folder1/folder2", "/folder1/folder3");
        var joined = Path.Join("a", "b", "c");
#if FeatureMemory
        var rooted = Path.IsPathRooted("/root".AsSpan());
#endif
    }

    void Console_Methods()
    {
        using var stdin = Console.OpenStandardInputHandle();
        using var stdout = Console.OpenStandardOutputHandle();
        using var stderr = Console.OpenStandardErrorHandle();
    }

    void GC_Methods()
    {
        var array = GC.AllocateUninitializedArray<int>(10);
    }

    void File_Methods()
    {
        const string TestFilePath = "testfile.txt";

        var sourceContent = "Test content";
        File.WriteAllText(TestFilePath, sourceContent);

#if FeatureMemory
        ReadOnlySpan<byte> byteSpan = new byte[] { 1, 2, 3 };
        File.WriteAllBytes(TestFilePath, byteSpan);
#endif

        var fileMode = File.GetUnixFileMode(TestFilePath);

        // Use the | bitwise OR operator to combine multiple file modes
        File.SetUnixFileMode(TestFilePath, UnixFileMode.OtherRead | UnixFileMode.OtherWrite);

        using var nullHandle = File.OpenNullHandle();

        var hardLink = File.CreateHardLink("hardlink.txt", TestFilePath);
        var fileInfo = new FileInfo("hardlink2.txt");
        fileInfo.CreateAsHardLink(TestFilePath);
    }

    void HashSet_Methods()
    {
        var set = new HashSet<string> {"value"};
        var found = set.TryGetValue("value", out var result);
        set.EnsureCapacity(1);
        set.TrimExcess(1);
        set.TrimExcess();
    }

#if !NET9_0_OR_GREATER
    void HashSet_AlternateLookup()
    {
        var set = new HashSet<KeyHolder>(new KeyHolderAlternateComparer());
        var lookup = set.GetAlternateLookup<KeyHolder, string>();
        _ = lookup.Set;
        lookup.Add("a");
        lookup.Contains("a");
        lookup.TryGetValue("a", out var actual);
        lookup.Remove("a");

        if (set.TryGetAlternateLookup<KeyHolder, string>(out var maybeLookup))
        {
            _ = maybeLookup.Set;
        }
    }
#endif

#if FeatureHttp
    void HttpClient_Methods(HttpClient target)
    {
        target.PatchAsync("", new StringContent(""));
        target.PatchAsync(new Uri("http://a"), new StringContent(""));
        target.PatchAsync("", new StringContent(""), CancellationToken.None);
        target.PatchAsync(new Uri("http://a"), new StringContent(""), CancellationToken.None);
        target.QueryAsync("", new StringContent(""));
        target.QueryAsync(new Uri("http://a"), new StringContent(""));
        target.QueryAsync("", new StringContent(""), CancellationToken.None);
        target.QueryAsync(new Uri("http://a"), new StringContent(""), CancellationToken.None);
        target.Send(new HttpRequestMessage());
        target.Send(new HttpRequestMessage(), HttpCompletionOption.ResponseContentRead);
        target.Send(new HttpRequestMessage(), CancellationToken.None);
        target.Send(new HttpRequestMessage(), HttpCompletionOption.ResponseContentRead, CancellationToken.None);
        target.GetStreamAsync("", CancellationToken.None);
        target.GetStreamAsync(new Uri(""), CancellationToken.None);
        target.GetByteArrayAsync("", CancellationToken.None);
        target.GetByteArrayAsync(new Uri(""), CancellationToken.None);
        target.GetStringAsync("", CancellationToken.None);
        target.GetStringAsync(new Uri(""), CancellationToken.None);
    }

    void HttpMethod_Methods()
    {
        var query = HttpMethod.Query;
    }

    void HttpContent_Methods(ByteArrayContent target)
    {
        target.ReadAsStream();
        target.ReadAsStream(CancellationToken.None);
        target.CopyTo(System.IO.Stream.Null, null, CancellationToken.None);
        target.CopyToAsync(System.IO.Stream.Null, CancellationToken.None);
        target.CopyToAsync(System.IO.Stream.Null, null, CancellationToken.None);
        target.ReadAsStreamAsync(CancellationToken.None);
        target.ReadAsByteArrayAsync(CancellationToken.None);
        target.ReadAsStringAsync(CancellationToken.None);
        target.LoadIntoBufferAsync(CancellationToken.None);
        target.LoadIntoBufferAsync(1024, CancellationToken.None);
    }
#endif

#if FeatureValueTask
    async Task TcpClient_Methods()
    {
        using var client = new TcpClient();
        await client.ConnectAsync(IPAddress.Loopback, 12345, CancellationToken.None);
        await client.ConnectAsync([IPAddress.Loopback], 12345, CancellationToken.None);
        await client.ConnectAsync("localhost", 12345, CancellationToken.None);
        await client.ConnectAsync(new(IPAddress.Loopback, 12345), CancellationToken.None);
    }

    async Task UdpClient_Methods()
    {
        using var client = new UdpClient(0);
        await client.ReceiveAsync(CancellationToken.None);
#if FeatureMemory
        var data = new ReadOnlyMemory<byte>([1, 2, 3]);
        using var connectedClient = new UdpClient("localhost", 12345);
        await connectedClient.SendAsync(data, CancellationToken.None);
        await client.SendAsync(data, new(IPAddress.Loopback, 12345), CancellationToken.None);
        await client.SendAsync(data, "localhost", 12345, CancellationToken.None);
#endif
    }

    async Task Socket_Methods()
    {
        using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        await socket.ConnectAsync(new IPEndPoint(IPAddress.Loopback, 12345), CancellationToken.None);
        await socket.DisconnectAsync(false, CancellationToken.None);
#if FeatureMemory
        Memory<byte> receiveBuffer = new byte[3];
        ReadOnlyMemory<byte> sendBuffer = new byte[] {1, 2, 3};
        await socket.ReceiveFromAsync(receiveBuffer, SocketFlags.None, new IPEndPoint(IPAddress.Any, 0), CancellationToken.None);
        await socket.SendToAsync(sendBuffer, SocketFlags.None, new IPEndPoint(IPAddress.Loopback, 12345), CancellationToken.None);
#endif
    }
#endif

#if FeatureMemory
    void Socket_SyncMethods()
    {
        using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        ReadOnlySpan<byte> buffer = [1, 2, 3];
        socket.SendTo(buffer, SocketFlags.None, new IPEndPoint(IPAddress.Loopback, 12345));
    }
#endif

#if FeatureMemory
    void UdpClient_SyncMethods()
    {
        using var client = new UdpClient(0);
        var data = new ReadOnlySpan<byte>([1, 2, 3]);
        using var connectedClient = new UdpClient("localhost", 12345);
        connectedClient.Send(data);
        client.Send(data, new IPEndPoint(IPAddress.Loopback, 12345));
        client.Send(data, "localhost", 12345);
    }
#endif

    void IDictionary_Methods()
    {
        IDictionary<int, int> idictionary = new Dictionary<int, int>();
        idictionary.AsReadOnly();
    }

    void IEnumerable_Methods()
    {
        IEnumerable<string> enumerable = new List<string>
        {
            "a",
            "b"
        };
        enumerable.TryGetNonEnumeratedCount(out var count);
        var append = enumerable.Append("c");
        var prepend = enumerable.Prepend("c");
        var maxBy = enumerable.MaxBy(_ => _);
        var chunk = enumerable.Chunk(3);
        var minBy = enumerable.MinBy(_ => _);
        var distinctBy = enumerable.DistinctBy(_ => _);
        var skipLast = enumerable.SkipLast(1);
        var toHashSet = enumerable.ToHashSet();
        var toHashSetComparer = enumerable.ToHashSet(StringComparer.OrdinalIgnoreCase);
        int[] numbers = [1, 2, 3, 4];
        string[] words = ["one", "two", "three"];
        var numbersAndWords = numbers.Zip(words, (first, second) => first + " " + second);
#if FeatureValueTuple
        var elementAt = enumerable.ElementAt(new Index(1));

        var take = enumerable.Take(1..3);
#endif
        var takeLast = enumerable.TakeLast(3);
        var unionBy = enumerable.UnionBy(["c"], _ => _, comparer: default);
        var reverse = new[] {"a", "b"}.Reverse();
        var order = enumerable.Order();
        var orderComparer = enumerable.Order(StringComparer.Ordinal);
        var orderDescending = enumerable.OrderDescending();
        var orderDescendingComparer = enumerable.OrderDescending(StringComparer.Ordinal);
        IEnumerable<int> lengths = [1];
        var intersectBy = enumerable.IntersectBy(lengths, _ => _.Length);
        var intersectByComparer = enumerable.IntersectBy(lengths, _ => _.Length, EqualityComparer<int>.Default);
        IEnumerable<string> joinInner = ["a", "b"];
        var fullJoin = enumerable.FullJoin(joinInner, _ => _, _ => _, (o, i) => $"{o}-{i}");
        var fullJoinComparer = enumerable.FullJoin(joinInner, _ => _, _ => _, (o, i) => $"{o}-{i}", StringComparer.OrdinalIgnoreCase);
        var groupJoin = enumerable.GroupJoin(joinInner, _ => _, _ => _);
        var groupJoinComparer = enumerable.GroupJoin(joinInner, _ => _, _ => _, StringComparer.OrdinalIgnoreCase);
#if FeatureValueTuple
        IEnumerable<(string Key, int Value)> inner = [("a", 1)];
        var leftJoin = enumerable.LeftJoin(inner, _ => _, _ => _.Key, (o, i) => $"{o}-{i.Value}");
        var leftJoinComparer = enumerable.LeftJoin(inner, _ => _, _ => _.Key, (o, i) => $"{o}-{i.Value}", StringComparer.OrdinalIgnoreCase);
        var rightJoin = enumerable.RightJoin(inner, _ => _, _ => _.Key, (o, i) => $"{o}-{i.Value}");
        var rightJoinComparer = enumerable.RightJoin(inner, _ => _, _ => _.Key, (o, i) => $"{o}-{i.Value}", StringComparer.OrdinalIgnoreCase);
        var joinTuple = enumerable.Join(inner, _ => _, _ => _.Key);
        var joinTupleComparer = enumerable.Join(inner, _ => _, _ => _.Key, StringComparer.OrdinalIgnoreCase);
        var leftJoinTuple = enumerable.LeftJoin(inner, _ => _, _ => _.Key);
        var leftJoinTupleComparer = enumerable.LeftJoin(inner, _ => _, _ => _.Key, StringComparer.OrdinalIgnoreCase);
        var rightJoinTuple = enumerable.RightJoin(inner, _ => _, _ => _.Key);
        var rightJoinTupleComparer = enumerable.RightJoin(inner, _ => _, _ => _.Key, StringComparer.OrdinalIgnoreCase);
        var fullJoinTuple = enumerable.FullJoin(inner, _ => _, _ => _.Key);
        var fullJoinTupleComparer = enumerable.FullJoin(inner, _ => _, _ => _.Key, StringComparer.OrdinalIgnoreCase);
#endif
    }

    void IList_Methods()
    {
        IList<string> ilist = new List<string>();
        ilist.AsReadOnly();
    }

#if FeatureMemory && FeatureUnsafe
    void Interlocked_Methods()
    {
        var intValue = 0xFF;
        Interlocked.And(ref intValue, 0x0F);
        Interlocked.Or(ref intValue, 0xF0);

        var longValue = 0xFFL;
        Interlocked.And(ref longValue, 0x0FL);
        Interlocked.Or(ref longValue, 0xF0L);
    }
#endif

    void Int_Methods()
    {
        int.TryParse(s: "1", provider: null, result: out _);
#if FeatureMemory
        int.TryParse(utf8Text: "1"u8, provider: null, result: out _);
        int.TryParse(s: ['1'], result: out _);
        int.TryParse(s: ['1'], provider: null, result: out _);
        int.TryParse(utf8Text: "1"u8, style: NumberStyles.Integer, provider: null, result: out _);
        int.TryParse(utf8Text: "1"u8, result: out _);
        int.TryParse(s: ['1'], style: NumberStyles.Integer, provider: null, result: out _);
#endif
    }

    void List_Methods()
    {
        var list = new List<char>();
        list.EnsureCapacity(1);
        list.TrimExcess();
#if FeatureMemory
        var array = new char[1];
        list.AddRange("ab".AsSpan());
        list.CopyTo(array.AsSpan());
        list.InsertRange(1, "bc".AsSpan());
#endif
    }

    void Queue_Methods()
    {
        var queue = new Queue<char>();
        queue.TryPeek(out var ch1);
        queue.TryDequeue(out var ch2);
        queue.EnsureCapacity(1);
        queue.TrimExcess(1);
        queue.TrimExcess();
    }

#if NET6_0_OR_GREATER
    void PriorityQueue_Methods()
    {
        var pq = new PriorityQueue<string, int>();
        pq.Remove("item", out _, out _);
        pq.Remove("item", out _, out _, StringComparer.Ordinal);
    }
#endif

    void IntPtr_Methods()
    {
        nint.TryParse(s: "1", result: out _);
        nint.TryParse(s: "1", style: NumberStyles.Integer, provider: null, result: out _);
        nint.TryParse(s: "1", provider: null, result: out _);
#if FeatureMemory
        nint.TryParse(utf8Text: "1"u8, provider: null, result: out _);
        nint.TryParse(s: ['1'], result: out _);
        nint.TryParse(s: ['1'], provider: null, result: out _);
        nint.TryParse(utf8Text: "1"u8, style: NumberStyles.Integer, provider: null, result: out _);
        nint.TryParse(utf8Text: "1"u8, result: out _);
        nint.TryParse(s: ['1'], style: NumberStyles.Integer, provider: null, result: out _);
#endif
    }

    void UIntPtr_Methods()
    {
        nuint.TryParse(s: "1", result: out _);
        nuint.TryParse(s: "1", style: NumberStyles.Integer, provider: null, result: out _);
        nuint.TryParse(s: "1", provider: null, result: out _);
#if FeatureMemory
        nuint.TryParse(utf8Text: "1"u8, provider: null, result: out _);
        nuint.TryParse(s: ['1'], result: out _);
        nuint.TryParse(s: ['1'], provider: null, result: out _);
        nuint.TryParse(utf8Text: "1"u8, style: NumberStyles.Integer, provider: null, result: out _);
        nuint.TryParse(utf8Text: "1"u8, result: out _);
        nuint.TryParse(s: ['1'], style: NumberStyles.Integer, provider: null, result: out _);
#endif
    }

    void Long_Methods()
    {
        long.TryParse(s: "1", provider: null, result: out _);
#if FeatureMemory
        long.TryParse(utf8Text: "1"u8, provider: null, result: out _);
        long.TryParse(s: ['1'], result: out _);
        long.TryParse(s: ['1'], provider: null, result: out _);
        long.TryParse(utf8Text: "1"u8, style: NumberStyles.Integer, provider: null, result: out _);
        long.TryParse(utf8Text: "1"u8, result: out _);
        long.TryParse(s: ['1'], style: NumberStyles.Integer, provider: null, result: out _);
#endif
    }

    void MemberInfo_Methods(MemberInfo info)
    {
        var result = info.HasSameMetadataDefinitionAs(info);
    }

#if FeatureRuntimeInformation
    void OperatingSystem_Methods()
    {
        var isOSPlatform = OperatingSystem.IsOSPlatform("windows");
        var isOSPlatformWindows10 = OperatingSystem.IsOSPlatformVersionAtLeast("windows", 10, 0, 10240);

        var isWindows = OperatingSystem.IsWindows();
        var isWindows11 = OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000);

        var isMacOS = OperatingSystem.IsMacOS();
        var isMacOsSonoma = OperatingSystem.IsMacOSVersionAtLeast(14);
        var isMacCatalyst = OperatingSystem.IsMacCatalyst();
        var isMacCatalyst17 = OperatingSystem.IsMacCatalystVersionAtLeast(17);

        var isLinux = OperatingSystem.IsLinux();

        var isFreeBSD = OperatingSystem.IsFreeBSD();
        var isFreeBSD14 = OperatingSystem.IsFreeBSDVersionAtLeast(14, 0);

        var isIOS = OperatingSystem.IsIOS();
        var isIOS18 = OperatingSystem.IsIOSVersionAtLeast(18);

        var isAndroid = OperatingSystem.IsAndroid();
        var isAndroid13 = OperatingSystem.IsAndroidVersionAtLeast(13);

        var isTvOS = OperatingSystem.IsTvOS();
        var isTvOS17 = OperatingSystem.IsTvOSVersionAtLeast(17);

        var isWatchOS = OperatingSystem.IsWatchOS();
        var isWatchOS11 = OperatingSystem.IsWatchOSVersionAtLeast(11);

        var isWasi = OperatingSystem.IsWasi();
        var isBrowser = OperatingSystem.IsBrowser();
    }
#endif

    async Task Process_Methods()
    {
        var process = new Process();
        await process.WaitForExitAsync();
        process.Kill(true);

        bool signaled = process.Signal(PosixSignal.SIGTERM);
        ProcessExitStatus waitStatus = process.WaitForExitStatus();
        bool waitExited = process.TryWaitForExitStatus(TimeSpan.FromSeconds(1), out ProcessExitStatus? waitExitStatus);
        _ = waitExitStatus;
        waitStatus = await process.WaitForExitStatusAsync();
        waitStatus = await process.WaitForExitStatusAsync(CancellationToken.None);

#if FeatureValueTuple
        (string outText, string errText) = process.ReadAllText();
        (outText, errText) = process.ReadAllText(TimeSpan.FromSeconds(1));
        (outText, errText) = await process.ReadAllTextAsync();
        (outText, errText) = await process.ReadAllTextAsync(CancellationToken.None);

        (byte[] outBytes, byte[] errBytes) = process.ReadAllBytes();
        (outBytes, errBytes) = process.ReadAllBytes(TimeSpan.FromSeconds(1));
        (outBytes, errBytes) = await process.ReadAllBytesAsync();
        (outBytes, errBytes) = await process.ReadAllBytesAsync(CancellationToken.None);
#endif

        foreach (ProcessOutputLine syncLine in process.ReadAllLines())
        {
            _ = syncLine.Content;
            _ = syncLine.StandardError;
        }

        foreach (ProcessOutputLine syncLine in process.ReadAllLines(TimeSpan.FromSeconds(1)))
        {
            _ = syncLine.Content;
        }

#if FeatureAsyncInterfaces
        await foreach (var line in process.ReadAllLinesAsync(CancellationToken.None))
        {
            _ = line.Content;
            _ = line.StandardError;
        }
#endif

        // arguments is IEnumerable<string> on net11, so a non-list sequence has to bind
        IEnumerable<string> argumentSequence = new HashSet<string> { "a", "b" };
        _ = Process.Run("notexists", argumentSequence);
        _ = await Process.RunAsync("notexists", argumentSequence);
        _ = Process.RunAndCaptureText("notexists", argumentSequence);
        _ = await Process.RunAndCaptureTextAsync("notexists", argumentSequence);
        _ = Process.StartAndForget("notexists", argumentSequence);

        ProcessExitStatus status = Process.Run("notexists");
        status = Process.Run("notexists", new[] { "a", "b" });
        status = Process.Run("notexists", new[] { "a", "b" }, silent: true);
        status = Process.Run("notexists", new[] { "a", "b" }, true, TimeSpan.FromSeconds(1));
        status = Process.Run("notexists", new[] { "a", "b" }, timeout: TimeSpan.FromSeconds(1));
        status = Process.Run(new ProcessStartInfo("notexists"));
        status = Process.Run(new ProcessStartInfo("notexists"), TimeSpan.FromSeconds(1));
        _ = status.Canceled;
        _ = status.ExitCode;
        _ = status.Signal;

        status = await Process.RunAsync("notexists");
        status = await Process.RunAsync("notexists", new[] { "a", "b" });
        status = await Process.RunAsync("notexists", new[] { "a", "b" }, silent: true);
        status = await Process.RunAsync("notexists", new[] { "a", "b" }, true, CancellationToken.None);
        status = await Process.RunAsync("notexists", new[] { "a", "b" }, cancellationToken: CancellationToken.None);
        status = await Process.RunAsync(new ProcessStartInfo("notexists"));
        status = await Process.RunAsync(new ProcessStartInfo("notexists"), CancellationToken.None);

        ProcessTextOutput output = Process.RunAndCaptureText("notexists");
        output = Process.RunAndCaptureText("notexists", new[] { "a", "b" });
        output = Process.RunAndCaptureText("notexists", new[] { "a", "b" }, TimeSpan.FromSeconds(1));
        output = Process.RunAndCaptureText(new ProcessStartInfo("notexists"));
        _ = output.ExitStatus;
        _ = output.ProcessId;
        _ = output.StandardError;
        _ = output.StandardOutput;

        output = await Process.RunAndCaptureTextAsync("notexists");
        output = await Process.RunAndCaptureTextAsync("notexists", new[] { "a", "b" });
        output = await Process.RunAndCaptureTextAsync("notexists", new[] { "a", "b" }, CancellationToken.None);
        output = await Process.RunAndCaptureTextAsync(new ProcessStartInfo("notexists"));

        int pid = Process.StartAndForget("notexists");
        pid = Process.StartAndForget("notexists", new[] { "a", "b" });
        pid = Process.StartAndForget(new ProcessStartInfo("notexists"));

        _ = Process.TryGetProcessById(1, out Process? foundProcess);
        _ = foundProcess;

        ProcessOutputLine outputLine = new("text", standardError: false);
        _ = outputLine.Content;
        _ = outputLine.StandardError;
    }

    void ProcessStartInfo_Methods()
    {
        var info = new ProcessStartInfo("cmd.exe");
        var argumentList = info.ArgumentList;
        argumentList.Add("/c");
    }

    void Random_Methods()
    {
        var random = new Random();
#if FeatureMemory
        Span<byte> bufferSpan = new byte[10];
        random.NextBytes(bufferSpan);
        random.Shuffle(bufferSpan);

        ReadOnlySpan<int> choicesSpan = [1, 2, 3, 4, 5];
        Span<int> destination = new int[10];
        random.GetItems(choicesSpan, destination);

        var resultFromSpan = random.GetItems(choicesSpan, 10);
#endif

        int[] choicesArray = [1, 2, 3, 4, 5];
        var resultFromArray = random.GetItems(choicesArray, 10);

        var bufferArray = new byte[10];
        random.Shuffle(bufferArray);

        var nextInt64 = random.NextInt64();
        nextInt64 = random.NextInt64(100);
        nextInt64 = random.NextInt64(50, 100);
        var nextSingle = random.NextSingle();
        var hexString = random.GetHexString(10);
        hexString = random.GetHexString(10, lowercase: true);
#if FeatureMemory
        Span<char> hexDest = stackalloc char[10];
        random.GetHexString(hexDest);
        var rndString = random.GetString("abc".AsSpan(), 10);
#endif
#if NET7_0_OR_GREATER
        var nextByte = random.NextInteger<byte>();
        var nextUInt128 = random.NextInteger(UInt128.MaxValue);
        var nextBigInteger = random.NextInteger(BigInteger.MinusOne, BigInteger.One);
        var nextHalf = random.NextBinaryFloat<Half>();
        var nextNFloat = random.NextBinaryFloat<NFloat>();
#endif
    }

#if FeatureMemory

    void ReadOnlySpan_Methods()
    {
        var readOnlySpan = "value".AsSpan();
        foreach (var line in readOnlySpan.EnumerateLines())
        {
        }

        var result = readOnlySpan.EndsWith("value");
        result = readOnlySpan.EndsWith("value", StringComparison.Ordinal);
        result = readOnlySpan.SequenceEqual("value");
        result = readOnlySpan.StartsWith("value");
        result = readOnlySpan.StartsWith('a');
        result = readOnlySpan.EndsWith('a');
        result = readOnlySpan.StartsWith("value", StringComparison.Ordinal);
        _ = readOnlySpan.IndexOfAnyExcept('a');
        _ = readOnlySpan.IndexOfAnyExcept('a', 'b');
        _ = readOnlySpan.IndexOfAnyExcept('a', 'b', 'c');
        _ = readOnlySpan.IndexOfAnyExcept("ab".AsSpan());
        _ = readOnlySpan.LastIndexOfAnyExcept('a');
        _ = readOnlySpan.LastIndexOfAnyExcept('a', 'b');
        _ = readOnlySpan.LastIndexOfAnyExcept('a', 'b', 'c');
        _ = readOnlySpan.LastIndexOfAnyExcept("ab".AsSpan());

        bool containsAnyWhiteSpace = readOnlySpan.ContainsAnyWhiteSpace();
        int indexOfAnyWhiteSpace = readOnlySpan.IndexOfAnyWhiteSpace();
        int indexOfAnyExceptWhiteSpace = readOnlySpan.IndexOfAnyExceptWhiteSpace();
        int lastIndexOfAnyWhiteSpace = readOnlySpan.LastIndexOfAnyWhiteSpace();
        int lastIndexOfAnyExceptWhiteSpace = readOnlySpan.LastIndexOfAnyExceptWhiteSpace();

#if FeatureValueTuple
        var split = readOnlySpan.Split('a');
        split = readOnlySpan.Split("a".AsSpan());
        // ReSharper disable once RedundantExplicitParamsArrayCreation
        split = readOnlySpan.SplitAny(['a']);
        split = readOnlySpan.SplitAny("a".AsSpan());
#endif
#if FeatureValueTuple
        var ranges = new Range[4];
        _ = readOnlySpan.Split(ranges, 'a');
        _ = readOnlySpan.Split(ranges, 'a', StringSplitOptions.RemoveEmptyEntries);
        _ = readOnlySpan.Split(ranges, "a".AsSpan());
        _ = readOnlySpan.Split(ranges, "a".AsSpan(), StringSplitOptions.RemoveEmptyEntries);
        _ = readOnlySpan.SplitAny(ranges, "ab".AsSpan());
        _ = readOnlySpan.SplitAny(ranges, "ab".AsSpan(), StringSplitOptions.RemoveEmptyEntries);
        string[] stringSeparators = ["a", "b"];
        _ = readOnlySpan.SplitAny(ranges, stringSeparators);
        _ = readOnlySpan.SplitAny(ranges, stringSeparators, StringSplitOptions.RemoveEmptyEntries);
#endif
    }

#endif

    void Regex_Count_Methods()
    {
        var regex = new Regex("a");
        var count = regex.Count("aaa");
        count = Regex.Count("aaa", "a");
        count = Regex.Count("aaa", "a", RegexOptions.None);
        count = Regex.Count("aaa", "a", RegexOptions.None, TimeSpan.FromSeconds(1));
    }

#if FeatureMemory

    void Regex_Methods()
    {
        var regex = new Regex("result");
        regex.IsMatch("value".AsSpan());
        _ = regex.Count("value".AsSpan());
        _ = regex.Count("value".AsSpan(), 0);
        _ = Regex.Count("value".AsSpan(), "result");
        _ = Regex.Count("value".AsSpan(), "result", RegexOptions.None);
        _ = Regex.Count("value".AsSpan(), "result", RegexOptions.None, TimeSpan.FromSeconds(1));
    }

    void Capture_Methods()
    {
        var match = Regex.Match("value", "value");
        ReadOnlySpan<char> span = match.ValueSpan;
        _ = span.Length;
    }

#endif

#if NET9_0_OR_GREATER
    void Set_Methods()
    {
        var set = new HashSet<string>
        {
            "value"
        };
        set.AsReadOnly();
    }
#endif

    void SByte_Methods()
    {
        sbyte.TryParse(s: "1", provider: null, result: out _);
#if FeatureMemory
        sbyte.TryParse("1"u8, provider: null, result: out _);
        sbyte.TryParse(s: ['1'], result: out _);
        sbyte.TryParse(s: ['1'], provider: null, result: out _);
        sbyte.TryParse(utf8Text: "1"u8, style: NumberStyles.Integer, provider: null, result: out _);
        sbyte.TryParse(utf8Text: "1"u8, result: out _);
        sbyte.TryParse(s: ['1'], style: NumberStyles.Integer, provider: null, result: out _);
#endif
    }

    void Single_Methods()
    {
        float.TryParse(s: "1", provider: null, result: out _);
#if FeatureMemory
        float.TryParse(utf8Text: "1"u8, provider: null, result: out _);
        float.TryParse(s: ['1'], result: out _);
        float.TryParse(s: ['1'], provider: null, result: out _);
        float.TryParse(utf8Text: "1"u8, style: NumberStyles.Integer, provider: null, result: out _);
        float.TryParse(utf8Text: "1"u8, result: out _);
        float.TryParse(s: ['1'], style: NumberStyles.Integer, provider: null, result: out _);
#endif
    }

    void Short_Methods()
    {
        short.TryParse(s: "1", provider: null, result: out _);
#if FeatureMemory
        short.TryParse(utf8Text: "1"u8, provider: null, result: out _);
        short.TryParse(s: ['1'], result: out _);
        short.TryParse(s: ['1'], provider: null, result: out _);
        short.TryParse(utf8Text: "1"u8, style: NumberStyles.Integer, provider: null, result: out _);
        short.TryParse(utf8Text: "1"u8, result: out _);
        short.TryParse(s: ['1'], style: NumberStyles.Integer, provider: null, result: out _);
#endif
    }

    void SortedList_Methods()
    {
        var list = new SortedList<int, char>();
        var key = list.GetKeyAtIndex(0);
        var value = list.GetValueAtIndex(0);
    }

#if FeatureMemory

    void Span_Methods()
    {
        var span = new Span<char>(new char[1]);
        _ = span.TrimEnd();
        _ = span.TrimStart();

        var array = Enumerable.Range(0, 5).ToArray();

#if !NET8_0_OR_GREATER
        Polyfill.Shuffle(array);
#else
        Random.Shared.Shuffle(array);
#endif

        var numbers = new Span<int>(array);
        numbers.Sort();

        _ = span.IndexOfAnyExcept('a');
        _ = span.IndexOfAnyExcept('a', 'b');
        _ = span.IndexOfAnyExcept('a', 'b', 'c');
        _ = span.IndexOfAnyExcept("ab".AsSpan());
        _ = span.LastIndexOfAnyExcept('a');
        _ = span.LastIndexOfAnyExcept('a', 'b');
        _ = span.LastIndexOfAnyExcept('a', 'b', 'c');
        _ = span.LastIndexOfAnyExcept("ab".AsSpan());

        ReadOnlySpan<int> readOnly = array;
        _ = readOnly.Min();
        _ = readOnly.Min(null);
        _ = readOnly.Min(Comparer<int>.Default);
        _ = readOnly.Max();
        _ = readOnly.Max(null);
        _ = readOnly.Max(Comparer<int>.Default);
    }

#endif

    void Stack_Methods()
    {
        var stack = new Stack<char>();
        stack.TryPeek(out var ch1);
        stack.TryPop(out var ch2);
        stack.EnsureCapacity(1);
        stack.TrimExcess(1);
        stack.TrimExcess();
    }

    async Task Stream_Methods()
    {
        var input = new byte[] {1, 2};
        using var stream = new MemoryStream(input);
        var result = new byte[2];
#if FeatureMemory
        ((Stream)stream).Write((ReadOnlySpan<byte>)input);
#endif
#if FeatureMemory && FeatureValueTask
        var memory = new Memory<byte>(result);
        var read = await stream.ReadAsync(memory);
#endif
        await stream.CopyToAsync(stream);
#if FeatureValueTask
        await stream.DisposeAsync();
#endif
    }

    async Task StreamReader_Methods()
    {
        var result = new char[5];
        var reader = new StreamReader(new MemoryStream());
#if FeatureMemory && FeatureValueTask
        var memory = new Memory<char>(result);
        var count = await reader.ReadAsync(memory);
#endif
        var line = await reader.ReadLineAsync(CancellationToken.None);
        var text = await reader.ReadToEndAsync(CancellationToken.None);
    }

#if FeatureMemory
    void String_Concat_Span_Methods()
    {
        ReadOnlySpan<string?> strings = new[] { "a", "b", "c" };
        var concatStrings = string.Concat(strings);

        ReadOnlySpan<object?> objects = new object[] { "a", 1, "b" };
        var concatObjects = string.Concat(objects);
    }
#endif

    void String_Methods()
    {
        var contains = "a b".Contains(' ');
        var containsCharComparison = "a b".Contains(' ', StringComparison.Ordinal);
        var containsStringComparison = "a b".Contains("B", StringComparison.OrdinalIgnoreCase);
        var indexOfCharComparison = "a b".IndexOf('B', StringComparison.OrdinalIgnoreCase);
        var hashCodeComparison = "a b".GetHashCode(StringComparison.OrdinalIgnoreCase);
        var endsWith = "value".EndsWith('a');

        var splitChar = "a b".Split(' ', StringSplitOptions.RemoveEmptyEntries);
        splitChar = "a b".Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        var startsWith = "value".StartsWith('a');

        var splitString = "a b".Split(" ", StringSplitOptions.RemoveEmptyEntries);
        splitString = "a b".Split(" ", 2, StringSplitOptions.RemoveEmptyEntries);

        var startsWithChar = "value".StartsWith('v', StringComparison.Ordinal);
        var endsWithChar = "value".EndsWith('e', StringComparison.Ordinal);
        var indexOfChar = "value".IndexOf('a', 1, StringComparison.Ordinal);
        var indexOfCharCount = "value".IndexOf('a', 1, 3, StringComparison.Ordinal);
        var lastIndexOfChar = "value".LastIndexOf('a', StringComparison.Ordinal);
        var lastIndexOfCharStart = "value".LastIndexOf('a', 3, StringComparison.Ordinal);
        var lastIndexOfCharStartCount = "value".LastIndexOf('a', 3, 2, StringComparison.Ordinal);

#if NETCOREAPP3_0_OR_GREATER
        var rune = new Rune('a');
        var containsRune = "value".Contains(rune);
        var containsRuneComparison = "value".Contains(rune, StringComparison.Ordinal);
        var startsWithRune = "value".StartsWith(rune);
        var startsWithRuneComparison = "value".StartsWith(rune, StringComparison.Ordinal);
        var endsWithRune = "value".EndsWith(rune);
        var endsWithRuneComparison = "value".EndsWith(rune, StringComparison.Ordinal);
        var indexOfRune = "value".IndexOf(rune);
        var indexOfRuneStart = "value".IndexOf(rune, 1);
        var indexOfRuneStartCount = "value".IndexOf(rune, 1, 3);
        var indexOfRuneComparison = "value".IndexOf(rune, StringComparison.Ordinal);
        var indexOfRuneStartComparison = "value".IndexOf(rune, 1, StringComparison.Ordinal);
        var indexOfRuneStartCountComparison = "value".IndexOf(rune, 1, 3, StringComparison.Ordinal);
        var lastIndexOfRune = "value".LastIndexOf(rune);
        var lastIndexOfRuneStart = "value".LastIndexOf(rune, 3);
        var lastIndexOfRuneStartCount = "value".LastIndexOf(rune, 3, 2);
        var lastIndexOfRuneComparison = "value".LastIndexOf(rune, StringComparison.Ordinal);
        var lastIndexOfRuneStartComparison = "value".LastIndexOf(rune, 3, StringComparison.Ordinal);
        var lastIndexOfRuneStartCountComparison = "value".LastIndexOf(rune, 3, 2, StringComparison.Ordinal);
        var replaceRune = "value".Replace(rune, new Rune('A'));
        var splitRune = "value".Split(rune, StringSplitOptions.RemoveEmptyEntries);
        splitRune = "value".Split(rune, 2, StringSplitOptions.RemoveEmptyEntries);
        var trimRune = "value".Trim(rune);
        var trimStartRune = "value".TrimStart(rune);
        var trimEndRune = "value".TrimEnd(rune);
#endif
    }


#if !NoStringInterpolation && FeatureMemory
    void DefaultInterpolatedStringHandler_Methods()
    {
        var handler = new DefaultInterpolatedStringHandler();
        handler.AppendLiteral("value");
        handler.Clear();
    }
#endif

    void StringBuilder_Methods()
    {
        var builder = new StringBuilder("value");
        var moved = StringBuilder.MoveChunks(builder);

#if NETCOREAPP3_0_OR_GREATER
        foreach (Rune rune in builder.EnumerateRunes())
        {
            _ = rune;
        }

        Rune runeAt = builder.GetRuneAt(0);
        bool gotRune = builder.TryGetRuneAt(0, out Rune maybeRune);
        _ = maybeRune;
        builder.Replace(new Rune('v'), new Rune('V'));
        builder.Replace(new Rune('v'), new Rune('V'), 0, 1);
#endif

#if FeatureMemory
        builder.Append("suffix".AsSpan());
        var targetSpan = new Span<char>(new char[1]);
        builder.CopyTo(0, targetSpan, 1);
        builder.Insert(1, targetSpan);
        var equals = builder.Equals("value".AsSpan());

#if NET6_0_OR_GREATER
        var result = builder.Replace("a".AsSpan(), "a".AsSpan());
        result = builder.Replace("a".AsSpan(), "a".AsSpan(), 1, 1);
#endif
#endif
    }

    void Task_Methods()
    {
        var action = () =>
        {
        };
        var func = () => 0;
        new Task(action).WaitAsync(CancellationToken.None);
        new Task(action).WaitAsync(TimeSpan.Zero);
        new Task(action).WaitAsync(TimeSpan.Zero, CancellationToken.None);
        new Task<int>(func).WaitAsync(CancellationToken.None);
        new Task<int>(func).WaitAsync(TimeSpan.Zero);
        new Task<int>(func).WaitAsync(TimeSpan.Zero, CancellationToken.None);
        Task.CompletedTask.ConfigureAwait(ConfigureAwaitOptions.None);
        Task.CompletedTask.ConfigureAwait(ConfigureAwaitOptions.ContinueOnCapturedContext);
        Task.CompletedTask.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        Task.CompletedTask.ConfigureAwait(ConfigureAwaitOptions.ForceYielding);
        Task.FromResult(0).ConfigureAwait(ConfigureAwaitOptions.None);
        Task.FromResult(0).ConfigureAwait(ConfigureAwaitOptions.ContinueOnCapturedContext);
        Task.FromResult(0).ConfigureAwait(ConfigureAwaitOptions.ForceYielding);
    }

    async Task Task_ConfigureAwait_Options_Methods()
    {
        var action = () => { };
        var task = new Task(action);
        await task.ConfigureAwait(ConfigureAwaitOptions.None);
        await task.ConfigureAwait(ConfigureAwaitOptions.ContinueOnCapturedContext);
        await task.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        await task.ConfigureAwait(ConfigureAwaitOptions.ForceYielding);

        var func = () => 0;
        var genericTask = new Task<int>(func);
        await genericTask.ConfigureAwait(ConfigureAwaitOptions.None);
        await genericTask.ConfigureAwait(ConfigureAwaitOptions.ContinueOnCapturedContext);
        await genericTask.ConfigureAwait(ConfigureAwaitOptions.ForceYielding);
    }

#if FeatureMemory
    void Task_WhenAllAny_Span_Methods()
    {
        ReadOnlySpan<Task> tasks = new[] { Task.CompletedTask, Task.CompletedTask };
        Task whenAll = Task.WhenAll(tasks);
        Task<Task> whenAny = Task.WhenAny(tasks);

        ReadOnlySpan<Task<int>> genericTasks = new[] { Task.FromResult(1), Task.FromResult(2) };
        Task<int[]> whenAllGeneric = Task.WhenAll(genericTasks);
        Task<Task<int>> whenAnyGeneric = Task.WhenAny(genericTasks);
    }
#endif

#if FeatureAsyncInterfaces
    async Task Task_WhenEach_Methods()
    {
        var tasks = new[] { Task.CompletedTask, Task.CompletedTask };
        await foreach (var task in Task.WhenEach(tasks))
        {
        }

        var tasksGeneric = new[] { Task.FromResult(1), Task.FromResult(2) };
        await foreach (var task in Task.WhenEach(tasksGeneric))
        {
        }

#if !NET9_0_OR_GREATER
        // CancellationToken overloads only exist in polyfill, not in native .NET 9+ implementation
        await foreach (var task in Task.WhenEach(tasks, CancellationToken.None))
        {
        }
        await foreach (var task in Task.WhenEach(tasksGeneric, CancellationToken.None))
        {
        }
#endif
    }
#endif

#if FeatureValueTask
    async Task Parallel_Methods()
    {
        var items = new[] { 1, 2, 3 };
        await Parallel.ForEachAsync(items, (_, _) => default);
        await Parallel.ForEachAsync(items, CancellationToken.None, (_, _) => default);
        await Parallel.ForEachAsync(items, new ParallelOptions(), (_, _) => default);
    }
#endif

    void TaskCompletionSource_NonGeneric_Methods()
    {
        var tcs = new TaskCompletionSource();
        tcs.SetFromTask(Task.CompletedTask);
        var trySet = new TaskCompletionSource().TrySetFromTask(Task.CompletedTask);
    }

    void TaskCompletionSource_Generic_Methods()
    {
        var completionSource = new TaskCompletionSource<int>();
        var tokenSource = new CancellationTokenSource();
        completionSource.SetCanceled(tokenSource.Token);
        completionSource.SetFromTask(Task.FromResult(1));
        var trySet = new TaskCompletionSource<int>().TrySetFromTask(Task.FromResult(1));
    }

    void TimeSpan_Methods()
    {
        var timeSpan = TimeSpan.FromMilliseconds(1000L);
        timeSpan = TimeSpan.FromDays(1);
        timeSpan = TimeSpan.FromDays(1, 2);
        timeSpan = TimeSpan.FromHours(1);
        timeSpan = TimeSpan.FromHours(1, 30);
        timeSpan = TimeSpan.FromMinutes(1);
        timeSpan = TimeSpan.FromMinutes(1, 30);
        timeSpan = TimeSpan.FromDays(1, 2, 3L, 4L, 5L, 6L);
        timeSpan = TimeSpan.FromHours(1, 2L, 3L, 4L, 5L);
        timeSpan = TimeSpan.FromMinutes(1L, 2L, 3L, 4L);
        timeSpan = TimeSpan.FromSeconds(1L);
        timeSpan = TimeSpan.FromSeconds(1L, 500L);
        timeSpan = TimeSpan.FromMicroseconds(1000L);

        int hoursPerDay = TimeSpan.HoursPerDay;
        long microsecondsPerDay = TimeSpan.MicrosecondsPerDay;
        long microsecondsPerHour = TimeSpan.MicrosecondsPerHour;
        long microsecondsPerMillisecond = TimeSpan.MicrosecondsPerMillisecond;
        long microsecondsPerMinute = TimeSpan.MicrosecondsPerMinute;
        long microsecondsPerSecond = TimeSpan.MicrosecondsPerSecond;
        long millisecondsPerDay = TimeSpan.MillisecondsPerDay;
        long millisecondsPerHour = TimeSpan.MillisecondsPerHour;
        long millisecondsPerMinute = TimeSpan.MillisecondsPerMinute;
        long millisecondsPerSecond = TimeSpan.MillisecondsPerSecond;
        long minutesPerDay = TimeSpan.MinutesPerDay;
        long minutesPerHour = TimeSpan.MinutesPerHour;
        long secondsPerDay = TimeSpan.SecondsPerDay;
        long secondsPerHour = TimeSpan.SecondsPerHour;
        long secondsPerMinute = TimeSpan.SecondsPerMinute;
    }

    async Task TextWriter_Methods()
    {
        TextWriter target = new StringWriter();
        target.Write(new StringBuilder());
        await target.FlushAsync(CancellationToken.None);
        await target.WriteAsync(new StringBuilder());
        await target.WriteAsync("a", CancellationToken.None);
        await target.WriteLineAsync(CancellationToken.None);
        await target.WriteLineAsync("a", CancellationToken.None);
#if FeatureMemory
        target.WriteLine("a".AsSpan());
        target.Write("a".AsSpan());
        var memory = "a".AsMemory();
        Task writeLineMemory = target.WriteLineAsync(memory);
        Task writeMemory = target.WriteAsync(memory);
        writeLineMemory = target.WriteLineAsync(memory, CancellationToken.None);
        writeMemory = target.WriteAsync(memory, CancellationToken.None);
#endif
    }

    void Type_Methods(MemberInfo info)
    {
        var result = typeof(List<string>).IsAssignableTo(typeof(string));
        result = typeof(List<string>).IsAssignableTo(null);
        result = typeof(string).IsGenericMethodParameter;
        var underlying = typeof(int?).GetNullableUnderlyingType();
        var member = typeof(string).GetMemberWithSameMetadataDefinitionAs(info);
    }

    void UInt_Methods()
    {
        uint.TryParse(s: "1", provider: null, result: out _);
#if FeatureMemory
        uint.TryParse(utf8Text: "1"u8, provider: null, result: out _);
        uint.TryParse(s: ['1'], result: out _);
        uint.TryParse(s: ['1'], provider: null, result: out _);
        uint.TryParse(utf8Text: "1"u8, style: NumberStyles.Integer, provider: null, result: out _);
        uint.TryParse(utf8Text: "1"u8, result: out _);
        uint.TryParse(s: ['1'], style: NumberStyles.Integer, provider: null, result: out _);
#endif
    }

    void ULong_Methods()
    {
        ulong.TryParse(s: "1", provider: null, result: out _);
#if FeatureMemory
        ulong.TryParse(utf8Text: "1"u8, provider: null, result: out _);
        ulong.TryParse(s: ['1'], result: out _);
        ulong.TryParse(s: ['1'], provider: null, result: out _);
        ulong.TryParse(utf8Text: "1"u8, style: NumberStyles.Integer, provider: null, result: out _);
        ulong.TryParse(utf8Text: "1"u8, result: out _);
        ulong.TryParse(s: ['1'], style: NumberStyles.Integer, provider: null, result: out _);
#endif
    }

    void UShort_Methods()
    {
        ushort.TryParse(s: "1", provider: null, result: out _);
#if FeatureMemory
        ushort.TryParse(utf8Text: "1"u8, provider: null, result: out _);
        ushort.TryParse(s: ['1'], result: out _);
        ushort.TryParse(s: ['1'], provider: null, result: out _);
        ushort.TryParse(utf8Text: "1"u8, style: NumberStyles.Integer, null, result: out _);
        ushort.TryParse(utf8Text: "1"u8, result: out _);
        ushort.TryParse(s: ['1'], style: NumberStyles.Integer, null, result: out _);
#endif
    }

    async Task XDocument_Methods(XDocument document)
    {
        document.SaveAsync(new XmlTextWriter(null!), CancellationToken.None);
        document.SaveAsync(new StringWriter(), SaveOptions.None, CancellationToken.None);
        document.SaveAsync(new MemoryStream(), SaveOptions.None, CancellationToken.None);
        document.WriteToAsync(XmlWriter.Create(TextWriter.Null), CancellationToken.None);
        await XDocument.LoadAsync((Stream) null!, LoadOptions.None, CancellationToken.None);
        await XDocument.LoadAsync((TextReader) null!, LoadOptions.None, CancellationToken.None);
        await XDocument.LoadAsync((XmlReader) null!, LoadOptions.None, CancellationToken.None);
    }

    async Task XElement_Methods(XElement element)
    {
        element.SaveAsync(new XmlTextWriter(null!), CancellationToken.None);
        element.SaveAsync(new StringWriter(), SaveOptions.None, CancellationToken.None);
        element.SaveAsync(new MemoryStream(), SaveOptions.None, CancellationToken.None);
        element.WriteToAsync(XmlWriter.Create(TextWriter.Null), CancellationToken.None);
        await XElement.LoadAsync((Stream) null!, LoadOptions.None, CancellationToken.None);
        await XElement.LoadAsync((TextReader) null!, LoadOptions.None, CancellationToken.None);
        await XElement.LoadAsync((XmlReader) null!, LoadOptions.None, CancellationToken.None);
    }

    async Task XNode_Methods(XNode node, XmlReader xmlReader)
    {
        node.WriteToAsync(XmlWriter.Create(TextWriter.Null), CancellationToken.None);
        await XNode.ReadFromAsync(xmlReader, CancellationToken.None);
    }

    void XComment_Methods(XComment comment) =>
        comment.WriteToAsync(XmlWriter.Create(TextWriter.Null), CancellationToken.None);

    void XCData_Methods(XCData cdata) =>
        cdata.WriteToAsync(XmlWriter.Create(TextWriter.Null), CancellationToken.None);

#if FeatureCompression
    void ZipArchiveEntry_Methods(ZipArchive zip, ZipArchiveEntry entry)
    {
        entry.Open(FileAccess.Read);
        entry.OpenAsync(FileAccess.Read);
        entry.OpenAsync();
        zip.CreateEntryFromFile("file.txt", "entry.txt");
        zip.CreateEntryFromFile("file.txt", "entry.txt", CompressionLevel.Optimal);
        zip.CreateEntryFromFileAsync("file.txt", "entry.txt");
        zip.CreateEntryFromFileAsync("file.txt", "entry.txt", CompressionLevel.Optimal);
        zip.ExtractToDirectory("destinationPath", true);
        zip.ExtractToDirectoryAsync("destinationPath", true);
        entry.ExtractToFile("destinationPath", true);
        entry.ExtractToFileAsync("destinationPath", true);
    }

    async Task ZipFile_Methods()
    {
        await ZipFile.ExtractToDirectoryAsync("archive.zip", "destination");
        await ZipFile.ExtractToDirectoryAsync("archive.zip", "destination", CancellationToken.None);
        await ZipFile.ExtractToDirectoryAsync("archive.zip", "destination", overwriteFiles: true);
        await ZipFile.ExtractToDirectoryAsync("archive.zip", "destination", overwriteFiles: true, CancellationToken.None);
        await ZipFile.ExtractToDirectoryAsync("archive.zip", "destination", Encoding.UTF8);
        await ZipFile.ExtractToDirectoryAsync("archive.zip", "destination", Encoding.UTF8, CancellationToken.None);
        await ZipFile.ExtractToDirectoryAsync("archive.zip", "destination", Encoding.UTF8, overwriteFiles: true);
        await ZipFile.ExtractToDirectoryAsync("archive.zip", "destination", Encoding.UTF8, overwriteFiles: true, CancellationToken.None);

        await ZipFile.CreateFromDirectoryAsync("source", "archive.zip");
        await ZipFile.CreateFromDirectoryAsync("source", "archive.zip", CancellationToken.None);
        await ZipFile.CreateFromDirectoryAsync("source", "archive.zip", CompressionLevel.Optimal, includeBaseDirectory: false);
        await ZipFile.CreateFromDirectoryAsync("source", "archive.zip", CompressionLevel.Optimal, includeBaseDirectory: false, CancellationToken.None);
        await ZipFile.CreateFromDirectoryAsync("source", "archive.zip", CompressionLevel.Optimal, includeBaseDirectory: false, Encoding.UTF8);
        await ZipFile.CreateFromDirectoryAsync("source", "archive.zip", CompressionLevel.Optimal, includeBaseDirectory: false, Encoding.UTF8, CancellationToken.None);

        await ZipFile.OpenAsync("archive.zip", ZipArchiveMode.Read);
        await ZipFile.OpenAsync("archive.zip", ZipArchiveMode.Read, CancellationToken.None);
        await ZipFile.OpenAsync("archive.zip", ZipArchiveMode.Read, Encoding.UTF8);
        await ZipFile.OpenAsync("archive.zip", ZipArchiveMode.Read, Encoding.UTF8, CancellationToken.None);

        await ZipFile.OpenReadAsync("archive.zip");
        await ZipFile.OpenReadAsync("archive.zip", CancellationToken.None);
    }

    void ZLibStream_Methods()
    {
        using var compressStream = new MemoryStream();
        var zlibCompress1 = new ZLibStream(compressStream, CompressionMode.Compress);
        var zlibCompress2 = new ZLibStream(compressStream, CompressionMode.Compress, true);
        var zlibCompress3 = new ZLibStream(compressStream, CompressionLevel.Fastest);
        var zlibCompress4 = new ZLibStream(compressStream, CompressionLevel.Fastest, true);
        var zlibDecompress = new ZLibStream(compressStream, CompressionMode.Decompress);
        _ = zlibCompress1.BaseStream;
    }
#endif
}

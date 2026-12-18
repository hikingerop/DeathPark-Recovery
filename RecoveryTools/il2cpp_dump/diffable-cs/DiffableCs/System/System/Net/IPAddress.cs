namespace System.Net;

[Token(Token = "0x20001CF")]
public class IPAddress
{
	[Token(Token = "0x20001D0")]
	private sealed class ReadOnlyIPAddress : IPAddress
	{

		[Address(RVA = "0x174F838", Offset = "0x174F838", Length = "0x64")]
		[Token(Token = "0x6000C09")]
		public ReadOnlyIPAddress(long newAddress) { }

	}

	[Token(Token = "0x40006B7")]
	public static readonly IPAddress Any; //Field offset: 0x0
	[Token(Token = "0x40006BB")]
	internal const long LoopbackMask = 255; //Field offset: 0x0
	[Token(Token = "0x40006C3")]
	internal const int NumberOfLabels = 8; //Field offset: 0x0
	[Token(Token = "0x40006B8")]
	public static readonly IPAddress Loopback; //Field offset: 0x8
	[Token(Token = "0x40006B9")]
	public static readonly IPAddress Broadcast; //Field offset: 0x10
	[Token(Token = "0x40006BA")]
	public static readonly IPAddress None; //Field offset: 0x18
	[Token(Token = "0x40006BC")]
	public static readonly IPAddress IPv6Any; //Field offset: 0x20
	[Token(Token = "0x40006BD")]
	public static readonly IPAddress IPv6Loopback; //Field offset: 0x28
	[Token(Token = "0x40006BE")]
	public static readonly IPAddress IPv6None; //Field offset: 0x30
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006BF")]
	private uint _addressOrScopeId; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006C0")]
	private readonly UInt16[] _numbers; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40006C1")]
	private string _toString; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40006C2")]
	private int _hashCode; //Field offset: 0x28

	[Token(Token = "0x1700026E")]
	public AddressFamily AddressFamily
	{
		[Address(RVA = "0x174EF00", Offset = "0x174EF00", Length = "0x18")]
		[Token(Token = "0x6000BFF")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700026A")]
	private bool IsIPv4
	{
		[Address(RVA = "0x174E478", Offset = "0x174E478", Length = "0x10")]
		[Token(Token = "0x6000BEE")]
		private get { } //Length: 16
	}

	[Token(Token = "0x1700026B")]
	private bool IsIPv6
	{
		[Address(RVA = "0x174E488", Offset = "0x174E488", Length = "0x10")]
		[Token(Token = "0x6000BEF")]
		private get { } //Length: 16
	}

	[Token(Token = "0x1700026C")]
	private uint PrivateAddress
	{
		[Address(RVA = "0x174E498", Offset = "0x174E498", Length = "0x8")]
		[Token(Token = "0x6000BF0")]
		private get { } //Length: 8
		[Address(RVA = "0x174E4A0", Offset = "0x174E4A0", Length = "0x10")]
		[Token(Token = "0x6000BF1")]
		private set { } //Length: 16
	}

	[Token(Token = "0x1700026D")]
	private uint PrivateScopeId
	{
		[Address(RVA = "0x174E4B0", Offset = "0x174E4B0", Length = "0x8")]
		[Token(Token = "0x6000BF2")]
		private get { } //Length: 8
		[Address(RVA = "0x174E4B8", Offset = "0x174E4B8", Length = "0x10")]
		[Token(Token = "0x6000BF3")]
		private set { } //Length: 16
	}

	[Token(Token = "0x1700026F")]
	public long ScopeId
	{
		[Address(RVA = "0x174EF18", Offset = "0x174EF18", Length = "0x4C")]
		[Token(Token = "0x6000C00")]
		 get { } //Length: 76
	}

	[Address(RVA = "0x174F6A4", Offset = "0x174F6A4", Length = "0x194")]
	[Token(Token = "0x6000C08")]
	private static IPAddress() { }

	[Address(RVA = "0x174E830", Offset = "0x174E830", Length = "0x34")]
	[Token(Token = "0x6000BF8")]
	private IPAddress(UInt16[] numbers, uint scopeid) { }

	[Address(RVA = "0x174E780", Offset = "0x174E780", Length = "0xB0")]
	[Token(Token = "0x6000BF7")]
	internal IPAddress(UInt16* numbers, int numbersLength, uint scopeid) { }

	[Address(RVA = "0x174E4C8", Offset = "0x174E4C8", Length = "0x80")]
	[Token(Token = "0x6000BF4")]
	public IPAddress(long newAddress) { }

	[Address(RVA = "0x174E548", Offset = "0x174E548", Length = "0x84")]
	[Token(Token = "0x6000BF5")]
	public IPAddress(Byte[] address, long scopeid) { }

	[Address(RVA = "0x174E618", Offset = "0x174E618", Length = "0x168")]
	[Token(Token = "0x6000BF6")]
	public IPAddress(ReadOnlySpan<Byte> address, long scopeid) { }

	[Address(RVA = "0x174F26C", Offset = "0x174F26C", Length = "0x8")]
	[Token(Token = "0x6000C04")]
	public virtual bool Equals(object comparand) { }

	[Address(RVA = "0x174F144", Offset = "0x174F144", Length = "0x128")]
	[Token(Token = "0x6000C03")]
	internal bool Equals(object comparandObj, bool compareScopeId) { }

	[Address(RVA = "0x174EF00", Offset = "0x174EF00", Length = "0x18")]
	[Token(Token = "0x6000BFF")]
	public AddressFamily get_AddressFamily() { }

	[Address(RVA = "0x174E478", Offset = "0x174E478", Length = "0x10")]
	[Token(Token = "0x6000BEE")]
	private bool get_IsIPv4() { }

	[Address(RVA = "0x174E488", Offset = "0x174E488", Length = "0x10")]
	[Token(Token = "0x6000BEF")]
	private bool get_IsIPv6() { }

	[Address(RVA = "0x174E498", Offset = "0x174E498", Length = "0x8")]
	[Token(Token = "0x6000BF0")]
	private uint get_PrivateAddress() { }

	[Address(RVA = "0x174E4B0", Offset = "0x174E4B0", Length = "0x8")]
	[Token(Token = "0x6000BF2")]
	private uint get_PrivateScopeId() { }

	[Address(RVA = "0x174EF18", Offset = "0x174EF18", Length = "0x4C")]
	[Token(Token = "0x6000C00")]
	public long get_ScopeId() { }

	[Address(RVA = "0x174EDB8", Offset = "0x174EDB8", Length = "0x148")]
	[Token(Token = "0x6000BFE")]
	public Byte[] GetAddressBytes() { }

	[Address(RVA = "0x174F274", Offset = "0x174F274", Length = "0x354")]
	[Token(Token = "0x6000C05")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x174F074", Offset = "0x174F074", Length = "0xD0")]
	[Token(Token = "0x6000C02")]
	public static bool IsLoopback(IPAddress address) { }

	[Address(RVA = "0x174F5C8", Offset = "0x174F5C8", Length = "0xDC")]
	[Token(Token = "0x6000C06")]
	public IPAddress MapToIPv6() { }

	[Address(RVA = "0x174EB3C", Offset = "0x174EB3C", Length = "0x98")]
	[Token(Token = "0x6000BFA")]
	public static IPAddress Parse(string ipString) { }

	[Address(RVA = "0x174E4A0", Offset = "0x174E4A0", Length = "0x10")]
	[Token(Token = "0x6000BF1")]
	private void set_PrivateAddress(uint value) { }

	[Address(RVA = "0x174E4B8", Offset = "0x174E4B8", Length = "0x10")]
	[Token(Token = "0x6000BF3")]
	private void set_PrivateScopeId(uint value) { }

	[Address(RVA = "0x174E5CC", Offset = "0x174E5CC", Length = "0x4C")]
	[Token(Token = "0x6000C07")]
	private static Byte[] ThrowAddressNullException() { }

	[Address(RVA = "0x174EF64", Offset = "0x174EF64", Length = "0x9C")]
	[Token(Token = "0x6000C01")]
	public virtual string ToString() { }

	[Address(RVA = "0x174E864", Offset = "0x174E864", Length = "0x6C")]
	[Token(Token = "0x6000BF9")]
	public static bool TryParse(string ipString, out IPAddress address) { }

	[Address(RVA = "0x174EBD4", Offset = "0x174EBD4", Length = "0x10C")]
	[Token(Token = "0x6000BFB")]
	public bool TryWriteBytes(Span<Byte> destination, out int bytesWritten) { }

	[Address(RVA = "0x174ED6C", Offset = "0x174ED6C", Length = "0x4C")]
	[Token(Token = "0x6000BFD")]
	private void WriteIPv4Bytes(Span<Byte> destination) { }

	[Address(RVA = "0x174ECE0", Offset = "0x174ECE0", Length = "0x8C")]
	[Token(Token = "0x6000BFC")]
	private void WriteIPv6Bytes(Span<Byte> destination) { }

}


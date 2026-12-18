namespace System.Net.NetworkInformation;

[Token(Token = "0x200028F")]
internal class MibIPGlobalProperties : UnixIPGlobalProperties
{
	[Token(Token = "0x4000B0C")]
	private static readonly Char[] wsChars; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B06")]
	public readonly string StatisticsFile; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000B07")]
	public readonly string StatisticsFileIPv6; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B08")]
	public readonly string TcpFile; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000B09")]
	public readonly string Tcp6File; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000B0A")]
	public readonly string UdpFile; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000B0B")]
	public readonly string Udp6File; //Field offset: 0x38

	[Address(RVA = "0x16C2274", Offset = "0x16C2274", Length = "0x94")]
	[Token(Token = "0x60010D4")]
	private static MibIPGlobalProperties() { }

	[Address(RVA = "0x16C210C", Offset = "0x16C210C", Length = "0x168")]
	[Token(Token = "0x60010D3")]
	public MibIPGlobalProperties(string procDir) { }

}


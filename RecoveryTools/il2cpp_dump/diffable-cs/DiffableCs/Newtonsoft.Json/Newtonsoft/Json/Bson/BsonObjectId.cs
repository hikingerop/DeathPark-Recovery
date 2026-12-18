namespace Newtonsoft.Json.Bson;

[Obsolete("BSON reading and writing has been moved to its own package. See https://www.nuget.org/packages/Newtonsoft.Json.Bson for more details.")]
[Token(Token = "0x200011E")]
public class BsonObjectId
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003BE")]
	private readonly Byte[] <Value>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x170001B0")]
	public Byte[] Value
	{
		[Address(RVA = "0x139D3F0", Offset = "0x139D3F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000908")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x139D3F8", Offset = "0x139D3F8", Length = "0xDC")]
	[Token(Token = "0x6000909")]
	public BsonObjectId(Byte[] value) { }

	[Address(RVA = "0x139D3F0", Offset = "0x139D3F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000908")]
	public Byte[] get_Value() { }

}


namespace Newtonsoft.Json.Bson;

[Token(Token = "0x2000122")]
internal class BsonValue : BsonToken
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40003C2")]
	private readonly object _value; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40003C3")]
	private readonly BsonType _type; //Field offset: 0x20

	[Token(Token = "0x170001B5")]
	public virtual BsonType Type
	{
		[Address(RVA = "0x139D6A8", Offset = "0x139D6A8", Length = "0x8")]
		[Token(Token = "0x6000912")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x139D678", Offset = "0x139D678", Length = "0x30")]
	[Token(Token = "0x6000911")]
	public BsonValue(object value, BsonType type) { }

	[Address(RVA = "0x139D6A8", Offset = "0x139D6A8", Length = "0x8")]
	[Token(Token = "0x6000912")]
	public virtual BsonType get_Type() { }

}


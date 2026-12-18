namespace Newtonsoft.Json.Bson;

[Token(Token = "0x2000120")]
internal class BsonObject : BsonToken
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40003C0")]
	private readonly List<BsonProperty> _children; //Field offset: 0x18

	[Token(Token = "0x170001B3")]
	public virtual BsonType Type
	{
		[Address(RVA = "0x139D604", Offset = "0x139D604", Length = "0x8")]
		[Token(Token = "0x600090E")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x139D4E4", Offset = "0x139D4E4", Length = "0xE0")]
	[Token(Token = "0x600090D")]
	public void Add(string name, BsonToken token) { }

	[Address(RVA = "0x139D604", Offset = "0x139D604", Length = "0x8")]
	[Token(Token = "0x600090E")]
	public virtual BsonType get_Type() { }

}


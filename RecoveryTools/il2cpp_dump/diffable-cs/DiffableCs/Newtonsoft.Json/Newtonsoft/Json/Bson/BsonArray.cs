namespace Newtonsoft.Json.Bson;

[Token(Token = "0x2000121")]
internal class BsonArray : BsonToken
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40003C1")]
	private readonly List<BsonToken> _children; //Field offset: 0x18

	[Token(Token = "0x170001B4")]
	public virtual BsonType Type
	{
		[Address(RVA = "0x139D670", Offset = "0x139D670", Length = "0x8")]
		[Token(Token = "0x6000910")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x139D60C", Offset = "0x139D60C", Length = "0x64")]
	[Token(Token = "0x600090F")]
	public void Add(BsonToken token) { }

	[Address(RVA = "0x139D670", Offset = "0x139D670", Length = "0x8")]
	[Token(Token = "0x6000910")]
	public virtual BsonType get_Type() { }

}


namespace Newtonsoft.Json.Bson;

[Token(Token = "0x2000124")]
internal class BsonRegex : BsonToken
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40003C5")]
	private BsonString <Pattern>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40003C6")]
	private BsonString <Options>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x170001B7")]
	public BsonString Options
	{
		[Address(RVA = "0x139D6B8", Offset = "0x139D6B8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000915")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001B6")]
	public BsonString Pattern
	{
		[Address(RVA = "0x139D6B0", Offset = "0x139D6B0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000914")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001B8")]
	public virtual BsonType Type
	{
		[Address(RVA = "0x139D768", Offset = "0x139D768", Length = "0x8")]
		[Token(Token = "0x6000917")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x139D6C0", Offset = "0x139D6C0", Length = "0xA8")]
	[Token(Token = "0x6000916")]
	public BsonRegex(string pattern, string options) { }

	[Address(RVA = "0x139D768", Offset = "0x139D768", Length = "0x8")]
	[Token(Token = "0x6000917")]
	public virtual BsonType get_Type() { }

	[Address(RVA = "0x139D6B8", Offset = "0x139D6B8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000915")]
	public void set_Options(BsonString value) { }

	[Address(RVA = "0x139D6B0", Offset = "0x139D6B0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000914")]
	public void set_Pattern(BsonString value) { }

}


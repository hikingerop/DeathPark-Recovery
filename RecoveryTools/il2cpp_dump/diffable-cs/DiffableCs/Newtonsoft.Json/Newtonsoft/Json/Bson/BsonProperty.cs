namespace Newtonsoft.Json.Bson;

[Token(Token = "0x2000125")]
internal class BsonProperty
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003C7")]
	private BsonString <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40003C8")]
	private BsonToken <Value>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x170001B9")]
	public BsonString Name
	{
		[Address(RVA = "0x139D770", Offset = "0x139D770", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000918")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001BA")]
	public BsonToken Value
	{
		[Address(RVA = "0x139D778", Offset = "0x139D778", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000919")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x139D5C4", Offset = "0x139D5C4", Length = "0x8")]
	[Token(Token = "0x600091A")]
	public BsonProperty() { }

	[Address(RVA = "0x139D770", Offset = "0x139D770", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000918")]
	public void set_Name(BsonString value) { }

	[Address(RVA = "0x139D778", Offset = "0x139D778", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000919")]
	public void set_Value(BsonToken value) { }

}


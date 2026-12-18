namespace Newtonsoft.Json.Bson;

[Token(Token = "0x200011F")]
internal abstract class BsonToken
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003BF")]
	private BsonToken <Parent>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x170001B2")]
	public BsonToken Parent
	{
		[Address(RVA = "0x139D4D4", Offset = "0x139D4D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600090B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001B1")]
	public abstract BsonType Type
	{
		[Token(Token = "0x600090A")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x139D4DC", Offset = "0x139D4DC", Length = "0x8")]
	[Token(Token = "0x600090C")]
	protected BsonToken() { }

	[Token(Token = "0x600090A")]
	public abstract BsonType get_Type() { }

	[Address(RVA = "0x139D4D4", Offset = "0x139D4D4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600090B")]
	public void set_Parent(BsonToken value) { }

}


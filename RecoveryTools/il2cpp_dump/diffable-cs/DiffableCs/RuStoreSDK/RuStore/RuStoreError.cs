namespace RuStore;

[Token(Token = "0x200000A")]
public class RuStoreError
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000013")]
	public string name; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000014")]
	public string description; //Field offset: 0x18

	[Address(RVA = "0x139E9E8", Offset = "0x139E9E8", Length = "0x8")]
	[Token(Token = "0x6000015")]
	public RuStoreError() { }

}


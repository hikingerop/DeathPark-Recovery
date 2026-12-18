namespace System.Runtime.Remoting;

[Token(Token = "0x200032A")]
internal class ProviderData
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000D5D")]
	internal string Ref; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000D5E")]
	internal string Type; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000D5F")]
	internal string Id; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000D60")]
	internal Hashtable CustomProperties; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000D61")]
	internal IList CustomData; //Field offset: 0x30

	[Address(RVA = "0x1195B0C", Offset = "0x1195B0C", Length = "0x60")]
	[Token(Token = "0x6001A30")]
	public ProviderData() { }

	[Address(RVA = "0x1190E70", Offset = "0x1190E70", Length = "0x68C")]
	[Token(Token = "0x6001A2F")]
	public void CopyFrom(ProviderData other) { }

}


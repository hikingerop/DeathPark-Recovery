namespace System.Globalization;

[Token(Token = "0x200054B")]
internal struct InternalCodePageDataItem
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001659")]
	internal ushort codePage; //Field offset: 0x0
	[FieldOffset(Offset = "0x2")]
	[Token(Token = "0x400165A")]
	internal ushort uiFamilyCodePage; //Field offset: 0x2
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x400165B")]
	internal uint flags; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400165C")]
	internal string Names; //Field offset: 0x8

}


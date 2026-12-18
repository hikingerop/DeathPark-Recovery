namespace System.Reflection;

[Token(Token = "0x20004F2")]
internal struct MonoPropertyInfo
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40013E2")]
	public Type parent; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40013E3")]
	public Type declaring_type; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40013E4")]
	public string name; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40013E5")]
	public MethodInfo get_method; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40013E6")]
	public MethodInfo set_method; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40013E7")]
	public PropertyAttributes attrs; //Field offset: 0x28

}


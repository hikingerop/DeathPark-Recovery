namespace System.Diagnostics;

[AttributeUsage(AttributeTargets::Class (4))]
[Token(Token = "0x20000BF")]
public sealed class SwitchLevelAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400037B")]
	private Type type; //Field offset: 0x10

	[Token(Token = "0x170000B9")]
	public Type SwitchLevelType
	{
		[Address(RVA = "0x16FEFD4", Offset = "0x16FEFD4", Length = "0x98")]
		[Token(Token = "0x600047C")]
		 set { } //Length: 152
	}

	[Address(RVA = "0x16FEFA8", Offset = "0x16FEFA8", Length = "0x2C")]
	[Token(Token = "0x600047B")]
	public SwitchLevelAttribute(Type switchLevelType) { }

	[Address(RVA = "0x16FEFD4", Offset = "0x16FEFD4", Length = "0x98")]
	[Token(Token = "0x600047C")]
	public void set_SwitchLevelType(Type value) { }

}


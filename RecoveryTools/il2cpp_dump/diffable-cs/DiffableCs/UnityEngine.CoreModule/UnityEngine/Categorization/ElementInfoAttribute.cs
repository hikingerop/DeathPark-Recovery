namespace UnityEngine.Categorization;

[AttributeUsage(AttributeTargets::Class (4), Inherited = False, AllowMultiple = False)]
[Token(Token = "0x20001E0")]
public sealed class ElementInfoAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006A3")]
	private int <Order>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006A4")]
	private string <Name>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x1700023E")]
	public int Order
	{
		[Address(RVA = "0x1A44A78", Offset = "0x1A44A78", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D23")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1A44A80", Offset = "0x1A44A80", Length = "0x14")]
	[Token(Token = "0x6000D24")]
	public ElementInfoAttribute() { }

	[Address(RVA = "0x1A44A78", Offset = "0x1A44A78", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D23")]
	public void set_Order(int value) { }

}


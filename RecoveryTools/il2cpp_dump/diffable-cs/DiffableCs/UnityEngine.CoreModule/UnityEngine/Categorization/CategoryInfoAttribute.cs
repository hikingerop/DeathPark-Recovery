namespace UnityEngine.Categorization;

[AttributeUsage(AttributeTargets::Class (4), Inherited = False, AllowMultiple = False)]
[Token(Token = "0x20001E1")]
public sealed class CategoryInfoAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006A5")]
	private int <Order>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006A6")]
	private string <Name>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000240")]
	public string Name
	{
		[Address(RVA = "0x1A44A9C", Offset = "0x1A44A9C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D26")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700023F")]
	public int Order
	{
		[Address(RVA = "0x1A44A94", Offset = "0x1A44A94", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D25")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1A44AA4", Offset = "0x1A44AA4", Length = "0x14")]
	[Token(Token = "0x6000D27")]
	public CategoryInfoAttribute() { }

	[Address(RVA = "0x1A44A9C", Offset = "0x1A44A9C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D26")]
	public void set_Name(string value) { }

	[Address(RVA = "0x1A44A94", Offset = "0x1A44A94", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D25")]
	public void set_Order(int value) { }

}


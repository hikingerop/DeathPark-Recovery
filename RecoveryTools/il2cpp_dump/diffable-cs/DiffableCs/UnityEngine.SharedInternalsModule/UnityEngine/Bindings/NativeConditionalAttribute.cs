namespace UnityEngine.Bindings;

[AttributeUsage(204)]
[Token(Token = "0x200000A")]
[VisibleToOtherModules]
internal class NativeConditionalAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000005")]
	private string <Condition>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000006")]
	private bool <Enabled>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000003")]
	public string Condition
	{
		[Address(RVA = "0x1AC3BC4", Offset = "0x1AC3BC4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600000D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000004")]
	public bool Enabled
	{
		[Address(RVA = "0x1AC3BCC", Offset = "0x1AC3BCC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600000E")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1AC3BD4", Offset = "0x1AC3BD4", Length = "0x30")]
	[Token(Token = "0x600000F")]
	public NativeConditionalAttribute(string condition) { }

	[Address(RVA = "0x1AC3BC4", Offset = "0x1AC3BC4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600000D")]
	public void set_Condition(string value) { }

	[Address(RVA = "0x1AC3BCC", Offset = "0x1AC3BCC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600000E")]
	public void set_Enabled(bool value) { }

}


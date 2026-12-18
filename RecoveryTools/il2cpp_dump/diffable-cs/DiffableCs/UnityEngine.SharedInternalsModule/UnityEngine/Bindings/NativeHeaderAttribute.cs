namespace UnityEngine.Bindings;

[AttributeUsage(10716, AllowMultiple = True)]
[Token(Token = "0x200000B")]
[VisibleToOtherModules]
internal class NativeHeaderAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000007")]
	private string <Header>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000005")]
	public override string Header
	{
		[Address(RVA = "0x1AC3C04", Offset = "0x1AC3C04", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000010")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1AC3C0C", Offset = "0x1AC3C0C", Length = "0xFC")]
	[Token(Token = "0x6000011")]
	public NativeHeaderAttribute(string header) { }

	[Address(RVA = "0x1AC3C04", Offset = "0x1AC3C04", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000010")]
	public override void set_Header(string value) { }

}


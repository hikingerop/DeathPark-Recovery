namespace UnityEngine.Bindings;

[AttributeUsage(192)]
[Token(Token = "0x2000019")]
[VisibleToOtherModules]
internal class NativeThrowsAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000020")]
	private bool <ThrowsException>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000012")]
	public override bool ThrowsException
	{
		[Address(RVA = "0x1AC425C", Offset = "0x1AC425C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000033")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1AC4264", Offset = "0x1AC4264", Length = "0x20")]
	[Token(Token = "0x6000034")]
	public NativeThrowsAttribute() { }

	[Address(RVA = "0x1AC425C", Offset = "0x1AC425C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000033")]
	public override void set_ThrowsException(bool value) { }

}


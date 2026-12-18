namespace UnityEngine.Bindings;

[AttributeUsage(AttributeTargets::Property (128))]
[Token(Token = "0x200000F")]
[VisibleToOtherModules]
internal class NativePropertyAttribute : NativeMethodAttribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000011")]
	private TargetType <TargetType>k__BackingField; //Field offset: 0x1C

	[Token(Token = "0x1700000C")]
	public TargetType TargetType
	{
		[Address(RVA = "0x1AC3F88", Offset = "0x1AC3F88", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600001D")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1AC3F90", Offset = "0x1AC3F90", Length = "0x8")]
	[Token(Token = "0x600001E")]
	public NativePropertyAttribute() { }

	[Address(RVA = "0x1AC3F98", Offset = "0x1AC3F98", Length = "0x4")]
	[Token(Token = "0x600001F")]
	public NativePropertyAttribute(string name) { }

	[Address(RVA = "0x1AC3F9C", Offset = "0x1AC3F9C", Length = "0x2C")]
	[Token(Token = "0x6000020")]
	public NativePropertyAttribute(string name, bool isFree, TargetType targetType) { }

	[Address(RVA = "0x1AC3F88", Offset = "0x1AC3F88", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600001D")]
	public void set_TargetType(TargetType value) { }

}


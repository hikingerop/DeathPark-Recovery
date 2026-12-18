namespace UnityEngine.Bindings;

[AttributeUsage(AttributeTargets::Field (256))]
[Token(Token = "0x200001A")]
[VisibleToOtherModules]
internal class IgnoreAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000021")]
	private bool <DoesNotContributeToSize>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000013")]
	public bool DoesNotContributeToSize
	{
		[Address(RVA = "0x1AC4284", Offset = "0x1AC4284", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000035")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1AC428C", Offset = "0x1AC428C", Length = "0x8")]
	[Token(Token = "0x6000036")]
	public IgnoreAttribute() { }

	[Address(RVA = "0x1AC4284", Offset = "0x1AC4284", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000035")]
	public void set_DoesNotContributeToSize(bool value) { }

}


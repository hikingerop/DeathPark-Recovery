namespace UnityEngine.Bindings;

[AttributeUsage(448)]
[Token(Token = "0x200000C")]
[VisibleToOtherModules]
internal class NativeNameAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000008")]
	private string <Name>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000006")]
	public override string Name
	{
		[Address(RVA = "0x1AC3D08", Offset = "0x1AC3D08", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000012")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1AC3D10", Offset = "0x1AC3D10", Length = "0xFC")]
	[Token(Token = "0x6000013")]
	public NativeNameAttribute(string name) { }

	[Address(RVA = "0x1AC3D08", Offset = "0x1AC3D08", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000012")]
	public override void set_Name(string value) { }

}


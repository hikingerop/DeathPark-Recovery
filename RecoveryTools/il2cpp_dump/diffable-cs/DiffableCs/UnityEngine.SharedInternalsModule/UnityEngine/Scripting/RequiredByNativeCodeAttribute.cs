namespace UnityEngine.Scripting;

[AttributeUsage(1532, Inherited = False)]
[Token(Token = "0x200001D")]
[VisibleToOtherModules]
internal class RequiredByNativeCodeAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000023")]
	private string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000024")]
	private bool <Optional>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x19")]
	[Token(Token = "0x4000025")]
	private bool <GenerateProxy>k__BackingField; //Field offset: 0x19

	[Token(Token = "0x17000017")]
	public bool GenerateProxy
	{
		[Address(RVA = "0x1AC433C", Offset = "0x1AC433C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000040")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000015")]
	public string Name
	{
		[Address(RVA = "0x1AC432C", Offset = "0x1AC432C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600003E")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000016")]
	public bool Optional
	{
		[Address(RVA = "0x1AC4334", Offset = "0x1AC4334", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600003F")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1AC42D4", Offset = "0x1AC42D4", Length = "0x8")]
	[Token(Token = "0x600003B")]
	public RequiredByNativeCodeAttribute() { }

	[Address(RVA = "0x1AC42DC", Offset = "0x1AC42DC", Length = "0x28")]
	[Token(Token = "0x600003C")]
	public RequiredByNativeCodeAttribute(string name) { }

	[Address(RVA = "0x1AC4304", Offset = "0x1AC4304", Length = "0x28")]
	[Token(Token = "0x600003D")]
	public RequiredByNativeCodeAttribute(bool optional) { }

	[Address(RVA = "0x1AC433C", Offset = "0x1AC433C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000040")]
	public void set_GenerateProxy(bool value) { }

	[Address(RVA = "0x1AC432C", Offset = "0x1AC432C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600003E")]
	public void set_Name(string value) { }

	[Address(RVA = "0x1AC4334", Offset = "0x1AC4334", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600003F")]
	public void set_Optional(bool value) { }

}


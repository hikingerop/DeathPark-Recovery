namespace UnityEngine.Scripting;

[AttributeUsage(1532, Inherited = False)]
[Token(Token = "0x200001C")]
[VisibleToOtherModules]
internal class UsedByNativeCodeAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000022")]
	private string <Name>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000014")]
	public string Name
	{
		[Address(RVA = "0x1AC42CC", Offset = "0x1AC42CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600003A")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1AC429C", Offset = "0x1AC429C", Length = "0x8")]
	[Token(Token = "0x6000038")]
	public UsedByNativeCodeAttribute() { }

	[Address(RVA = "0x1AC42A4", Offset = "0x1AC42A4", Length = "0x28")]
	[Token(Token = "0x6000039")]
	public UsedByNativeCodeAttribute(string name) { }

	[Address(RVA = "0x1AC42CC", Offset = "0x1AC42CC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600003A")]
	public void set_Name(string value) { }

}


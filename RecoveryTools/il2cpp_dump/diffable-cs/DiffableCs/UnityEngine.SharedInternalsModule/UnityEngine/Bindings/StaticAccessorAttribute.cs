namespace UnityEngine.Bindings;

[AttributeUsage(204)]
[Token(Token = "0x2000018")]
[VisibleToOtherModules]
internal class StaticAccessorAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400001E")]
	private string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400001F")]
	private StaticAccessorType <Type>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000010")]
	public string Name
	{
		[Address(RVA = "0x1AC41F4", Offset = "0x1AC41F4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600002F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000011")]
	public StaticAccessorType Type
	{
		[Address(RVA = "0x1AC41FC", Offset = "0x1AC41FC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000030")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1AC4204", Offset = "0x1AC4204", Length = "0x28")]
	[Token(Token = "0x6000031")]
	[VisibleToOtherModules]
	internal StaticAccessorAttribute(string name) { }

	[Address(RVA = "0x1AC422C", Offset = "0x1AC422C", Length = "0x30")]
	[Token(Token = "0x6000032")]
	public StaticAccessorAttribute(string name, StaticAccessorType type) { }

	[Address(RVA = "0x1AC41F4", Offset = "0x1AC41F4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600002F")]
	public void set_Name(string value) { }

	[Address(RVA = "0x1AC41FC", Offset = "0x1AC41FC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000030")]
	public void set_Type(StaticAccessorType value) { }

}


namespace UnityEngine.Bindings;

[AttributeUsage(192)]
[Token(Token = "0x200000D")]
[VisibleToOtherModules]
internal class NativeMethodAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000009")]
	private string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400000A")]
	private bool <IsThreadSafe>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x19")]
	[Token(Token = "0x400000B")]
	private bool <IsFreeFunction>k__BackingField; //Field offset: 0x19
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x1A")]
	[Token(Token = "0x400000C")]
	private bool <ThrowsException>k__BackingField; //Field offset: 0x1A
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x1B")]
	[Token(Token = "0x400000D")]
	private bool <HasExplicitThis>k__BackingField; //Field offset: 0x1B

	[Token(Token = "0x1700000B")]
	public override bool HasExplicitThis
	{
		[Address(RVA = "0x1AC3E2C", Offset = "0x1AC3E2C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000018")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000009")]
	public override bool IsFreeFunction
	{
		[Address(RVA = "0x1AC3E1C", Offset = "0x1AC3E1C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000016")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000008")]
	public override bool IsThreadSafe
	{
		[Address(RVA = "0x1AC3E14", Offset = "0x1AC3E14", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000015")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000007")]
	public override string Name
	{
		[Address(RVA = "0x1AC3E0C", Offset = "0x1AC3E0C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000014")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700000A")]
	public override bool ThrowsException
	{
		[Address(RVA = "0x1AC3E24", Offset = "0x1AC3E24", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000017")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1AC3E34", Offset = "0x1AC3E34", Length = "0x8")]
	[Token(Token = "0x6000019")]
	public NativeMethodAttribute() { }

	[Address(RVA = "0x1AC3E3C", Offset = "0x1AC3E3C", Length = "0xFC")]
	[Token(Token = "0x600001A")]
	public NativeMethodAttribute(string name) { }

	[Address(RVA = "0x1AC3F38", Offset = "0x1AC3F38", Length = "0x24")]
	[Token(Token = "0x600001B")]
	public NativeMethodAttribute(string name, bool isFreeFunction) { }

	[Address(RVA = "0x1AC3F5C", Offset = "0x1AC3F5C", Length = "0x2C")]
	[Token(Token = "0x600001C")]
	public NativeMethodAttribute(string name, bool isFreeFunction, bool isThreadSafe) { }

	[Address(RVA = "0x1AC3E2C", Offset = "0x1AC3E2C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000018")]
	public override void set_HasExplicitThis(bool value) { }

	[Address(RVA = "0x1AC3E1C", Offset = "0x1AC3E1C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000016")]
	public override void set_IsFreeFunction(bool value) { }

	[Address(RVA = "0x1AC3E14", Offset = "0x1AC3E14", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000015")]
	public override void set_IsThreadSafe(bool value) { }

	[Address(RVA = "0x1AC3E0C", Offset = "0x1AC3E0C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000014")]
	public override void set_Name(string value) { }

	[Address(RVA = "0x1AC3E24", Offset = "0x1AC3E24", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000017")]
	public override void set_ThrowsException(bool value) { }

}


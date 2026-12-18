namespace UnityEngine;

[AttributeUsage(12, Inherited = False)]
[Token(Token = "0x2000007")]
[VisibleToOtherModules]
internal sealed class NativeClassAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000003")]
	private string <QualifiedNativeName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000004")]
	private string <Declaration>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000002")]
	private string Declaration
	{
		[Address(RVA = "0x1AC3A88", Offset = "0x1AC3A88", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000007")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000001")]
	private string QualifiedNativeName
	{
		[Address(RVA = "0x1AC3A80", Offset = "0x1AC3A80", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000006")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1AC3A90", Offset = "0x1AC3A90", Length = "0x70")]
	[Token(Token = "0x6000008")]
	public NativeClassAttribute(string qualifiedCppName) { }

	[Address(RVA = "0x1AC3B00", Offset = "0x1AC3B00", Length = "0x2C")]
	[Token(Token = "0x6000009")]
	public NativeClassAttribute(string qualifiedCppName, string declaration) { }

	[Address(RVA = "0x1AC3A88", Offset = "0x1AC3A88", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000007")]
	private void set_Declaration(string value) { }

	[Address(RVA = "0x1AC3A80", Offset = "0x1AC3A80", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000006")]
	private void set_QualifiedNativeName(string value) { }

}


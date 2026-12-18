namespace UnityEngine.Bindings;

[AttributeUsage(28)]
[Token(Token = "0x2000012")]
[VisibleToOtherModules]
internal class NativeTypeAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000016")]
	private string <Header>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000017")]
	private string <IntermediateScriptingStructName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000018")]
	private CodegenOptions <CodegenOptions>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x1700000F")]
	public override CodegenOptions CodegenOptions
	{
		[Address(RVA = "0x1AC3FE0", Offset = "0x1AC3FE0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000024")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700000D")]
	public override string Header
	{
		[Address(RVA = "0x1AC3FD0", Offset = "0x1AC3FD0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000022")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700000E")]
	public string IntermediateScriptingStructName
	{
		[Address(RVA = "0x1AC3FD8", Offset = "0x1AC3FD8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000023")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1AC3FE8", Offset = "0x1AC3FE8", Length = "0x1C")]
	[Token(Token = "0x6000025")]
	public NativeTypeAttribute() { }

	[Address(RVA = "0x1AC4004", Offset = "0x1AC4004", Length = "0x28")]
	[Token(Token = "0x6000026")]
	public NativeTypeAttribute(CodegenOptions codegenOptions) { }

	[Address(RVA = "0x1AC402C", Offset = "0x1AC402C", Length = "0x100")]
	[Token(Token = "0x6000027")]
	public NativeTypeAttribute(string header) { }

	[Address(RVA = "0x1AC412C", Offset = "0x1AC412C", Length = "0x30")]
	[Token(Token = "0x6000028")]
	public NativeTypeAttribute(CodegenOptions codegenOptions, string intermediateStructName) { }

	[Address(RVA = "0x1AC3FE0", Offset = "0x1AC3FE0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000024")]
	public override void set_CodegenOptions(CodegenOptions value) { }

	[Address(RVA = "0x1AC3FD0", Offset = "0x1AC3FD0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000022")]
	public override void set_Header(string value) { }

	[Address(RVA = "0x1AC3FD8", Offset = "0x1AC3FD8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000023")]
	public void set_IntermediateScriptingStructName(string value) { }

}


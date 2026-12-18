namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000163")]
internal sealed class Interpreter
{
	[Token(Token = "0x40002DF")]
	internal static readonly object NoValue; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002E0")]
	private readonly InstructionArray _instructions; //Field offset: 0x10
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40002E1")]
	internal readonly Object[] _objects; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40002E2")]
	internal readonly RuntimeLabel[] _labels; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40002E3")]
	internal readonly DebugInfo[] _debugInfos; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40002E4")]
	private readonly string <Name>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40002E5")]
	private readonly int <LocalCount>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40002E6")]
	private readonly Dictionary<ParameterExpression, LocalVariable> <ClosureVariables>k__BackingField; //Field offset: 0x60

	[Token(Token = "0x170001BA")]
	internal int ClosureSize
	{
		[Address(RVA = "0x13F0544", Offset = "0x13F0544", Length = "0x58")]
		[Token(Token = "0x60007D5")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x170001BC")]
	internal Dictionary<ParameterExpression, LocalVariable> ClosureVariables
	{
		[Address(RVA = "0x13F05B0", Offset = "0x13F05B0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60007D7")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170001BB")]
	internal InstructionArray Instructions
	{
		[Address(RVA = "0x13F059C", Offset = "0x13F059C", Length = "0x14")]
		[Token(Token = "0x60007D6")]
		internal get { } //Length: 20
	}

	[Token(Token = "0x170001B9")]
	internal int LocalCount
	{
		[Address(RVA = "0x13F053C", Offset = "0x13F053C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60007D4")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170001B8")]
	internal string Name
	{
		[Address(RVA = "0x13F0534", Offset = "0x13F0534", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60007D3")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x13F062C", Offset = "0x13F062C", Length = "0x70")]
	[Token(Token = "0x60007D9")]
	private static Interpreter() { }

	[Address(RVA = "0x13F04C0", Offset = "0x13F04C0", Length = "0x74")]
	[Token(Token = "0x60007D2")]
	internal Interpreter(string name, LocalVariables locals, InstructionArray instructions, DebugInfo[] debugInfos) { }

	[Address(RVA = "0x13F0544", Offset = "0x13F0544", Length = "0x58")]
	[Token(Token = "0x60007D5")]
	internal int get_ClosureSize() { }

	[Address(RVA = "0x13F05B0", Offset = "0x13F05B0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60007D7")]
	internal Dictionary<ParameterExpression, LocalVariable> get_ClosureVariables() { }

	[Address(RVA = "0x13F059C", Offset = "0x13F059C", Length = "0x14")]
	[Token(Token = "0x60007D6")]
	internal InstructionArray get_Instructions() { }

	[Address(RVA = "0x13F053C", Offset = "0x13F053C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60007D4")]
	internal int get_LocalCount() { }

	[Address(RVA = "0x13F0534", Offset = "0x13F0534", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60007D3")]
	internal string get_Name() { }

	[Address(RVA = "0x13F05B8", Offset = "0x13F05B8", Length = "0x74")]
	[Token(Token = "0x60007D8")]
	public void Run(InterpretedFrame frame) { }

}


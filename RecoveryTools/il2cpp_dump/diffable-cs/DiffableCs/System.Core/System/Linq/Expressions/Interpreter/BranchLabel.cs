namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000E6")]
internal sealed class BranchLabel
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000215")]
	private int _targetIndex; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000216")]
	private int _stackDepth; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000217")]
	private int _continuationStackDepth; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000218")]
	private List<Int32> _forwardBranchFixups; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000219")]
	private int <LabelIndex>k__BackingField; //Field offset: 0x28

	[Token(Token = "0x1700014F")]
	internal bool HasRuntimeLabel
	{
		[Address(RVA = "0x13DE068", Offset = "0x13DE068", Length = "0x14")]
		[Token(Token = "0x60005BF")]
		internal get { } //Length: 20
	}

	[Token(Token = "0x1700014E")]
	internal int LabelIndex
	{
		[Address(RVA = "0x13DE058", Offset = "0x13DE058", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005BD")]
		internal get { } //Length: 8
		[Address(RVA = "0x13DE060", Offset = "0x13DE060", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005BE")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000150")]
	internal int TargetIndex
	{
		[Address(RVA = "0x13DE07C", Offset = "0x13DE07C", Length = "0x8")]
		[Token(Token = "0x60005C0")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x13DE378", Offset = "0x13DE378", Length = "0x1C")]
	[Token(Token = "0x60005C5")]
	public BranchLabel() { }

	[Address(RVA = "0x13DE298", Offset = "0x13DE298", Length = "0xE0")]
	[Token(Token = "0x60005C3")]
	internal void AddBranch(InstructionList instructions, int branchIndex) { }

	[Address(RVA = "0x13DE270", Offset = "0x13DE270", Length = "0x28")]
	[Token(Token = "0x60005C4")]
	internal void FixupBranch(InstructionList instructions, int branchIndex) { }

	[Address(RVA = "0x13DE068", Offset = "0x13DE068", Length = "0x14")]
	[Token(Token = "0x60005BF")]
	internal bool get_HasRuntimeLabel() { }

	[Address(RVA = "0x13DE058", Offset = "0x13DE058", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005BD")]
	internal int get_LabelIndex() { }

	[Address(RVA = "0x13DE07C", Offset = "0x13DE07C", Length = "0x8")]
	[Token(Token = "0x60005C0")]
	internal int get_TargetIndex() { }

	[Address(RVA = "0x13DE094", Offset = "0x13DE094", Length = "0x1DC")]
	[Token(Token = "0x60005C2")]
	internal void Mark(InstructionList instructions) { }

	[Address(RVA = "0x13DE060", Offset = "0x13DE060", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005BE")]
	internal void set_LabelIndex(int value) { }

	[Address(RVA = "0x13DE084", Offset = "0x13DE084", Length = "0x10")]
	[Token(Token = "0x60005C1")]
	internal RuntimeLabel ToRuntimeLabel() { }

}


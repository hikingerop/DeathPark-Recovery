namespace System.Xml.Schema;

[Token(Token = "0x200014A")]
internal class AxisStack
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006FE")]
	private ArrayList _stack; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006FF")]
	private ForwardAxis _subtree; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000700")]
	private ActiveAxis _parent; //Field offset: 0x20

	[Token(Token = "0x170003B3")]
	internal int Length
	{
		[Address(RVA = "0x168B690", Offset = "0x168B690", Length = "0x20")]
		[Token(Token = "0x6000E4B")]
		internal get { } //Length: 32
	}

	[Token(Token = "0x170003B2")]
	internal ForwardAxis Subtree
	{
		[Address(RVA = "0x168B688", Offset = "0x168B688", Length = "0x8")]
		[Token(Token = "0x6000E4A")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x168B6B0", Offset = "0x168B6B0", Length = "0xA4")]
	[Token(Token = "0x6000E4C")]
	public AxisStack(ForwardAxis faxis, ActiveAxis parent) { }

	[Address(RVA = "0x168B60C", Offset = "0x168B60C", Length = "0x7C")]
	[Token(Token = "0x6000E4F")]
	internal static bool Equal(string thisname, string thisURN, string name, string URN) { }

	[Address(RVA = "0x168B690", Offset = "0x168B690", Length = "0x20")]
	[Token(Token = "0x6000E4B")]
	internal int get_Length() { }

	[Address(RVA = "0x168B688", Offset = "0x168B688", Length = "0x8")]
	[Token(Token = "0x6000E4A")]
	internal ForwardAxis get_Subtree() { }

	[Address(RVA = "0x168BAAC", Offset = "0x168BAAC", Length = "0x16C")]
	[Token(Token = "0x6000E52")]
	internal bool MoveToAttribute(string name, string URN, int depth) { }

	[Address(RVA = "0x168B96C", Offset = "0x168B96C", Length = "0x140")]
	[Token(Token = "0x6000E51")]
	internal bool MoveToChild(string name, string URN, int depth) { }

	[Address(RVA = "0x168B828", Offset = "0x168B828", Length = "0x144")]
	[Token(Token = "0x6000E50")]
	internal void MoveToParent(string name, string URN, int depth) { }

	[Address(RVA = "0x168B7E8", Offset = "0x168B7E8", Length = "0x40")]
	[Token(Token = "0x6000E4E")]
	internal void Pop() { }

	[Address(RVA = "0x168B754", Offset = "0x168B754", Length = "0x94")]
	[Token(Token = "0x6000E4D")]
	internal void Push(int depth) { }

}


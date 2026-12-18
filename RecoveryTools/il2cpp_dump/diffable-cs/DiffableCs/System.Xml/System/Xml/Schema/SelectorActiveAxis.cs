namespace System.Xml.Schema;

[Token(Token = "0x2000158")]
internal class SelectorActiveAxis : ActiveAxis
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400073D")]
	private ConstraintStruct cs; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400073E")]
	private ArrayList KSs; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400073F")]
	private int KSpointer; //Field offset: 0x38

	[Token(Token = "0x170003D5")]
	public int lastDepth
	{
		[Address(RVA = "0x1690490", Offset = "0x1690490", Length = "0xA8")]
		[Token(Token = "0x6000EC4")]
		 get { } //Length: 168
	}

	[Address(RVA = "0x16903CC", Offset = "0x16903CC", Length = "0x74")]
	[Token(Token = "0x6000EC5")]
	public SelectorActiveAxis(Asttree axisTree, ConstraintStruct cs) { }

	[Address(RVA = "0x1690538", Offset = "0x1690538", Length = "0x48")]
	[Token(Token = "0x6000EC6")]
	public virtual bool EndElement(string localname, string URN) { }

	[Address(RVA = "0x1690490", Offset = "0x1690490", Length = "0xA8")]
	[Token(Token = "0x6000EC4")]
	public int get_lastDepth() { }

	[Address(RVA = "0x1690954", Offset = "0x1690954", Length = "0xA0")]
	[Token(Token = "0x6000EC8")]
	public KeySequence PopKS() { }

	[Address(RVA = "0x1690580", Offset = "0x1690580", Length = "0x2DC")]
	[Token(Token = "0x6000EC7")]
	public int PushKS(int errline, int errcol) { }

}


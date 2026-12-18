namespace System.Xml.Schema;

[Token(Token = "0x200014B")]
internal class ActiveAxis
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000701")]
	private int _currentDepth; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000702")]
	private bool _isActive; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000703")]
	private Asttree _axisTree; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000704")]
	private ArrayList _axisStack; //Field offset: 0x20

	[Token(Token = "0x170003B4")]
	public int CurrentDepth
	{
		[Address(RVA = "0x168BC18", Offset = "0x168BC18", Length = "0x8")]
		[Token(Token = "0x6000E53")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x168BC34", Offset = "0x168BC34", Length = "0x1A4")]
	[Token(Token = "0x6000E55")]
	internal ActiveAxis(Asttree axisTree) { }

	[Address(RVA = "0x168BF18", Offset = "0x168BF18", Length = "0x110")]
	[Token(Token = "0x6000E57")]
	public override bool EndElement(string localname, string URN) { }

	[Address(RVA = "0x168BC18", Offset = "0x168BC18", Length = "0x8")]
	[Token(Token = "0x6000E53")]
	public int get_CurrentDepth() { }

	[Address(RVA = "0x168C028", Offset = "0x168C028", Length = "0x10C")]
	[Token(Token = "0x6000E58")]
	public bool MoveToAttribute(string localname, string URN) { }

	[Address(RVA = "0x168BDD8", Offset = "0x168BDD8", Length = "0x140")]
	[Token(Token = "0x6000E56")]
	public bool MoveToStartElement(string localname, string URN) { }

	[Address(RVA = "0x168BC20", Offset = "0x168BC20", Length = "0x14")]
	[Token(Token = "0x6000E54")]
	internal void Reactivate() { }

}


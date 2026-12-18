namespace System.Xml.Schema;

[Token(Token = "0x200014D")]
internal class ForwardAxis
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000706")]
	private DoubleLinkAxis _topNode; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000707")]
	private DoubleLinkAxis _rootNode; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000708")]
	private bool _isAttribute; //Field offset: 0x20
	[FieldOffset(Offset = "0x21")]
	[Token(Token = "0x4000709")]
	private bool _isDss; //Field offset: 0x21
	[FieldOffset(Offset = "0x22")]
	[Token(Token = "0x400070A")]
	private bool _isSelfAxis; //Field offset: 0x22

	[Token(Token = "0x170003B8")]
	internal bool IsAttribute
	{
		[Address(RVA = "0x168C268", Offset = "0x168C268", Length = "0x8")]
		[Token(Token = "0x6000E5F")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170003B9")]
	internal bool IsDss
	{
		[Address(RVA = "0x168C270", Offset = "0x168C270", Length = "0x8")]
		[Token(Token = "0x6000E60")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170003BA")]
	internal bool IsSelfAxis
	{
		[Address(RVA = "0x168C278", Offset = "0x168C278", Length = "0x8")]
		[Token(Token = "0x6000E61")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170003B6")]
	internal DoubleLinkAxis RootNode
	{
		[Address(RVA = "0x168C258", Offset = "0x168C258", Length = "0x8")]
		[Token(Token = "0x6000E5D")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170003B7")]
	internal DoubleLinkAxis TopNode
	{
		[Address(RVA = "0x168C260", Offset = "0x168C260", Length = "0x8")]
		[Token(Token = "0x6000E5E")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x168C280", Offset = "0x168C280", Length = "0x120")]
	[Token(Token = "0x6000E62")]
	public ForwardAxis(DoubleLinkAxis axis, bool isdesorself) { }

	[Address(RVA = "0x168C268", Offset = "0x168C268", Length = "0x8")]
	[Token(Token = "0x6000E5F")]
	internal bool get_IsAttribute() { }

	[Address(RVA = "0x168C270", Offset = "0x168C270", Length = "0x8")]
	[Token(Token = "0x6000E60")]
	internal bool get_IsDss() { }

	[Address(RVA = "0x168C278", Offset = "0x168C278", Length = "0x8")]
	[Token(Token = "0x6000E61")]
	internal bool get_IsSelfAxis() { }

	[Address(RVA = "0x168C258", Offset = "0x168C258", Length = "0x8")]
	[Token(Token = "0x6000E5D")]
	internal DoubleLinkAxis get_RootNode() { }

	[Address(RVA = "0x168C260", Offset = "0x168C260", Length = "0x8")]
	[Token(Token = "0x6000E5E")]
	internal DoubleLinkAxis get_TopNode() { }

}


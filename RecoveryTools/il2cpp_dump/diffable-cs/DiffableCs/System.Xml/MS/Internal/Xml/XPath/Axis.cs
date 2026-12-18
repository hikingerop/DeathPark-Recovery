namespace MS.Internal.Xml.XPath;

[Token(Token = "0x2000274")]
internal class Axis : AstNode
{
	[Token(Token = "0x2000275")]
	internal enum AxisType
	{
		Ancestor = 0,
		AncestorOrSelf = 1,
		Attribute = 2,
		Child = 3,
		Descendant = 4,
		DescendantOrSelf = 5,
		Following = 6,
		FollowingSibling = 7,
		Namespace = 8,
		Parent = 9,
		Preceding = 10,
		PrecedingSibling = 11,
		Self = 12,
		None = 13,
	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000DCB")]
	private AxisType _axisType; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000DCC")]
	private AstNode _input; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000DCD")]
	private string _prefix; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000DCE")]
	private string _name; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000DCF")]
	private XPathNodeType _nodeType; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000DD0")]
	protected bool abbrAxis; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000DD1")]
	private string _urn; //Field offset: 0x38

	[Token(Token = "0x1700069C")]
	public bool AbbrAxis
	{
		[Address(RVA = "0x1600740", Offset = "0x1600740", Length = "0x8")]
		[Token(Token = "0x600197C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000697")]
	public AstNode Input
	{
		[Address(RVA = "0x1600710", Offset = "0x1600710", Length = "0x8")]
		[Token(Token = "0x6001976")]
		 get { } //Length: 8
		[Address(RVA = "0x1600718", Offset = "0x1600718", Length = "0x8")]
		[Token(Token = "0x6001977")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000699")]
	public string Name
	{
		[Address(RVA = "0x1600728", Offset = "0x1600728", Length = "0x8")]
		[Token(Token = "0x6001979")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700069A")]
	public XPathNodeType NodeType
	{
		[Address(RVA = "0x1600730", Offset = "0x1600730", Length = "0x8")]
		[Token(Token = "0x600197A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000698")]
	public string Prefix
	{
		[Address(RVA = "0x1600720", Offset = "0x1600720", Length = "0x8")]
		[Token(Token = "0x6001978")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000696")]
	public virtual XPathResultType ReturnType
	{
		[Address(RVA = "0x1600708", Offset = "0x1600708", Length = "0x8")]
		[Token(Token = "0x6001975")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000695")]
	public virtual AstType Type
	{
		[Address(RVA = "0x1600700", Offset = "0x1600700", Length = "0x8")]
		[Token(Token = "0x6001974")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700069B")]
	public AxisType TypeOfAxis
	{
		[Address(RVA = "0x1600738", Offset = "0x1600738", Length = "0x8")]
		[Token(Token = "0x600197B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700069D")]
	public string Urn
	{
		[Address(RVA = "0x1600748", Offset = "0x1600748", Length = "0x8")]
		[Token(Token = "0x600197D")]
		 get { } //Length: 8
		[Address(RVA = "0x1600750", Offset = "0x1600750", Length = "0x8")]
		[Token(Token = "0x600197E")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1600630", Offset = "0x1600630", Length = "0x6C")]
	[Token(Token = "0x6001972")]
	public Axis(AxisType axisType, AstNode input, string prefix, string name, XPathNodeType nodetype) { }

	[Address(RVA = "0x160069C", Offset = "0x160069C", Length = "0x64")]
	[Token(Token = "0x6001973")]
	public Axis(AxisType axisType, AstNode input) { }

	[Address(RVA = "0x1600740", Offset = "0x1600740", Length = "0x8")]
	[Token(Token = "0x600197C")]
	public bool get_AbbrAxis() { }

	[Address(RVA = "0x1600710", Offset = "0x1600710", Length = "0x8")]
	[Token(Token = "0x6001976")]
	public AstNode get_Input() { }

	[Address(RVA = "0x1600728", Offset = "0x1600728", Length = "0x8")]
	[Token(Token = "0x6001979")]
	public string get_Name() { }

	[Address(RVA = "0x1600730", Offset = "0x1600730", Length = "0x8")]
	[Token(Token = "0x600197A")]
	public XPathNodeType get_NodeType() { }

	[Address(RVA = "0x1600720", Offset = "0x1600720", Length = "0x8")]
	[Token(Token = "0x6001978")]
	public string get_Prefix() { }

	[Address(RVA = "0x1600708", Offset = "0x1600708", Length = "0x8")]
	[Token(Token = "0x6001975")]
	public virtual XPathResultType get_ReturnType() { }

	[Address(RVA = "0x1600700", Offset = "0x1600700", Length = "0x8")]
	[Token(Token = "0x6001974")]
	public virtual AstType get_Type() { }

	[Address(RVA = "0x1600738", Offset = "0x1600738", Length = "0x8")]
	[Token(Token = "0x600197B")]
	public AxisType get_TypeOfAxis() { }

	[Address(RVA = "0x1600748", Offset = "0x1600748", Length = "0x8")]
	[Token(Token = "0x600197D")]
	public string get_Urn() { }

	[Address(RVA = "0x1600718", Offset = "0x1600718", Length = "0x8")]
	[Token(Token = "0x6001977")]
	public void set_Input(AstNode value) { }

	[Address(RVA = "0x1600750", Offset = "0x1600750", Length = "0x8")]
	[Token(Token = "0x600197E")]
	public void set_Urn(string value) { }

}


namespace System.Xml.Schema;

[Token(Token = "0x20001DB")]
internal sealed class SchemaEntity : IDtdEntityInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40008FD")]
	private XmlQualifiedName qname; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40008FE")]
	private string url; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40008FF")]
	private string pubid; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000900")]
	private string text; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000901")]
	private XmlQualifiedName ndata; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000902")]
	private int lineNumber; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000903")]
	private int linePosition; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000904")]
	private bool isParameter; //Field offset: 0x40
	[FieldOffset(Offset = "0x41")]
	[Token(Token = "0x4000905")]
	private bool isExternal; //Field offset: 0x41
	[FieldOffset(Offset = "0x42")]
	[Token(Token = "0x4000906")]
	private bool parsingInProgress; //Field offset: 0x42
	[FieldOffset(Offset = "0x43")]
	[Token(Token = "0x4000907")]
	private bool isDeclaredInExternal; //Field offset: 0x43
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000908")]
	private string baseURI; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000909")]
	private string declaredURI; //Field offset: 0x50

	[Token(Token = "0x1700051E")]
	internal string BaseURI
	{
		[Address(RVA = "0x158EADC", Offset = "0x158EADC", Length = "0x24")]
		[Token(Token = "0x60012DE")]
		internal get { } //Length: 36
		[Address(RVA = "0x158ED00", Offset = "0x158ED00", Length = "0x8")]
		[Token(Token = "0x60012DF")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000519")]
	internal bool DeclaredInExternal
	{
		[Address(RVA = "0x158ECAC", Offset = "0x158ECAC", Length = "0x8")]
		[Token(Token = "0x60012D4")]
		internal get { } //Length: 8
		[Address(RVA = "0x158ECB4", Offset = "0x158ECB4", Length = "0x8")]
		[Token(Token = "0x60012D5")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000520")]
	internal string DeclaredURI
	{
		[Address(RVA = "0x158EB24", Offset = "0x158EB24", Length = "0x24")]
		[Token(Token = "0x60012E2")]
		internal get { } //Length: 36
		[Address(RVA = "0x158ED18", Offset = "0x158ED18", Length = "0x8")]
		[Token(Token = "0x60012E3")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000518")]
	internal bool IsExternal
	{
		[Address(RVA = "0x158EC9C", Offset = "0x158EC9C", Length = "0x8")]
		[Token(Token = "0x60012D2")]
		internal get { } //Length: 8
		[Address(RVA = "0x158ECA4", Offset = "0x158ECA4", Length = "0x8")]
		[Token(Token = "0x60012D3")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700051C")]
	internal int Line
	{
		[Address(RVA = "0x158ECE0", Offset = "0x158ECE0", Length = "0x8")]
		[Token(Token = "0x60012DA")]
		internal get { } //Length: 8
		[Address(RVA = "0x158ECE8", Offset = "0x158ECE8", Length = "0x8")]
		[Token(Token = "0x60012DB")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000515")]
	internal XmlQualifiedName Name
	{
		[Address(RVA = "0x158EC6C", Offset = "0x158EC6C", Length = "0x8")]
		[Token(Token = "0x60012CD")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700051A")]
	internal XmlQualifiedName NData
	{
		[Address(RVA = "0x158ECBC", Offset = "0x158ECBC", Length = "0x8")]
		[Token(Token = "0x60012D6")]
		internal get { } //Length: 8
		[Address(RVA = "0x158ECC4", Offset = "0x158ECC4", Length = "0x8")]
		[Token(Token = "0x60012D7")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700051F")]
	internal bool ParsingInProgress
	{
		[Address(RVA = "0x158ED08", Offset = "0x158ED08", Length = "0x8")]
		[Token(Token = "0x60012E0")]
		internal get { } //Length: 8
		[Address(RVA = "0x158ED10", Offset = "0x158ED10", Length = "0x8")]
		[Token(Token = "0x60012E1")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700051D")]
	internal int Pos
	{
		[Address(RVA = "0x158ECF0", Offset = "0x158ECF0", Length = "0x8")]
		[Token(Token = "0x60012DC")]
		internal get { } //Length: 8
		[Address(RVA = "0x158ECF8", Offset = "0x158ECF8", Length = "0x8")]
		[Token(Token = "0x60012DD")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000517")]
	internal string Pubid
	{
		[Address(RVA = "0x158EC8C", Offset = "0x158EC8C", Length = "0x8")]
		[Token(Token = "0x60012D0")]
		internal get { } //Length: 8
		[Address(RVA = "0x158EC94", Offset = "0x158EC94", Length = "0x8")]
		[Token(Token = "0x60012D1")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700050E")]
	private override string System.Xml.IDtdEntityInfo.BaseUriString
	{
		[Address(RVA = "0x158EAB8", Offset = "0x158EAB8", Length = "0x24")]
		[Token(Token = "0x60012C5")]
		private get { } //Length: 36
	}

	[Token(Token = "0x1700050F")]
	private override string System.Xml.IDtdEntityInfo.DeclaredUriString
	{
		[Address(RVA = "0x158EB00", Offset = "0x158EB00", Length = "0x24")]
		[Token(Token = "0x60012C6")]
		private get { } //Length: 36
	}

	[Token(Token = "0x1700050B")]
	private override bool System.Xml.IDtdEntityInfo.IsDeclaredInExternal
	{
		[Address(RVA = "0x158EA80", Offset = "0x158EA80", Length = "0x8")]
		[Token(Token = "0x60012C2")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700050A")]
	private override bool System.Xml.IDtdEntityInfo.IsExternal
	{
		[Address(RVA = "0x158EA78", Offset = "0x158EA78", Length = "0x8")]
		[Token(Token = "0x60012C1")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700050D")]
	private override bool System.Xml.IDtdEntityInfo.IsParameterEntity
	{
		[Address(RVA = "0x158EAB0", Offset = "0x158EAB0", Length = "0x8")]
		[Token(Token = "0x60012C4")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700050C")]
	private override bool System.Xml.IDtdEntityInfo.IsUnparsedEntity
	{
		[Address(RVA = "0x158EA88", Offset = "0x158EA88", Length = "0x28")]
		[Token(Token = "0x60012C3")]
		private get { } //Length: 40
	}

	[Token(Token = "0x17000513")]
	private override int System.Xml.IDtdEntityInfo.LineNumber
	{
		[Address(RVA = "0x158EB60", Offset = "0x158EB60", Length = "0x8")]
		[Token(Token = "0x60012CA")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000514")]
	private override int System.Xml.IDtdEntityInfo.LinePosition
	{
		[Address(RVA = "0x158EB68", Offset = "0x158EB68", Length = "0x8")]
		[Token(Token = "0x60012CB")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000509")]
	private override string System.Xml.IDtdEntityInfo.Name
	{
		[Address(RVA = "0x158EA60", Offset = "0x158EA60", Length = "0x18")]
		[Token(Token = "0x60012C0")]
		private get { } //Length: 24
	}

	[Token(Token = "0x17000511")]
	private override string System.Xml.IDtdEntityInfo.PublicId
	{
		[Address(RVA = "0x158EB50", Offset = "0x158EB50", Length = "0x8")]
		[Token(Token = "0x60012C8")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000510")]
	private override string System.Xml.IDtdEntityInfo.SystemId
	{
		[Address(RVA = "0x158EB48", Offset = "0x158EB48", Length = "0x8")]
		[Token(Token = "0x60012C7")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000512")]
	private override string System.Xml.IDtdEntityInfo.Text
	{
		[Address(RVA = "0x158EB58", Offset = "0x158EB58", Length = "0x8")]
		[Token(Token = "0x60012C9")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700051B")]
	internal string Text
	{
		[Address(RVA = "0x158ECCC", Offset = "0x158ECCC", Length = "0x8")]
		[Token(Token = "0x60012D8")]
		internal get { } //Length: 8
		[Address(RVA = "0x158ECD4", Offset = "0x158ECD4", Length = "0xC")]
		[Token(Token = "0x60012D9")]
		internal set { } //Length: 12
	}

	[Token(Token = "0x17000516")]
	internal string Url
	{
		[Address(RVA = "0x158EC74", Offset = "0x158EC74", Length = "0x8")]
		[Token(Token = "0x60012CE")]
		internal get { } //Length: 8
		[Address(RVA = "0x158EC7C", Offset = "0x158EC7C", Length = "0x10")]
		[Token(Token = "0x60012CF")]
		internal set { } //Length: 16
	}

	[Address(RVA = "0x158E9D8", Offset = "0x158E9D8", Length = "0x88")]
	[Token(Token = "0x60012BF")]
	internal SchemaEntity(XmlQualifiedName qname, bool isParameter) { }

	[Address(RVA = "0x158EADC", Offset = "0x158EADC", Length = "0x24")]
	[Token(Token = "0x60012DE")]
	internal string get_BaseURI() { }

	[Address(RVA = "0x158ECAC", Offset = "0x158ECAC", Length = "0x8")]
	[Token(Token = "0x60012D4")]
	internal bool get_DeclaredInExternal() { }

	[Address(RVA = "0x158EB24", Offset = "0x158EB24", Length = "0x24")]
	[Token(Token = "0x60012E2")]
	internal string get_DeclaredURI() { }

	[Address(RVA = "0x158EC9C", Offset = "0x158EC9C", Length = "0x8")]
	[Token(Token = "0x60012D2")]
	internal bool get_IsExternal() { }

	[Address(RVA = "0x158ECE0", Offset = "0x158ECE0", Length = "0x8")]
	[Token(Token = "0x60012DA")]
	internal int get_Line() { }

	[Address(RVA = "0x158EC6C", Offset = "0x158EC6C", Length = "0x8")]
	[Token(Token = "0x60012CD")]
	internal XmlQualifiedName get_Name() { }

	[Address(RVA = "0x158ECBC", Offset = "0x158ECBC", Length = "0x8")]
	[Token(Token = "0x60012D6")]
	internal XmlQualifiedName get_NData() { }

	[Address(RVA = "0x158ED08", Offset = "0x158ED08", Length = "0x8")]
	[Token(Token = "0x60012E0")]
	internal bool get_ParsingInProgress() { }

	[Address(RVA = "0x158ECF0", Offset = "0x158ECF0", Length = "0x8")]
	[Token(Token = "0x60012DC")]
	internal int get_Pos() { }

	[Address(RVA = "0x158EC8C", Offset = "0x158EC8C", Length = "0x8")]
	[Token(Token = "0x60012D0")]
	internal string get_Pubid() { }

	[Address(RVA = "0x158ECCC", Offset = "0x158ECCC", Length = "0x8")]
	[Token(Token = "0x60012D8")]
	internal string get_Text() { }

	[Address(RVA = "0x158EC74", Offset = "0x158EC74", Length = "0x8")]
	[Token(Token = "0x60012CE")]
	internal string get_Url() { }

	[Address(RVA = "0x158EB70", Offset = "0x158EB70", Length = "0xFC")]
	[Token(Token = "0x60012CC")]
	internal static bool IsPredefinedEntity(string n) { }

	[Address(RVA = "0x158ED00", Offset = "0x158ED00", Length = "0x8")]
	[Token(Token = "0x60012DF")]
	internal void set_BaseURI(string value) { }

	[Address(RVA = "0x158ECB4", Offset = "0x158ECB4", Length = "0x8")]
	[Token(Token = "0x60012D5")]
	internal void set_DeclaredInExternal(bool value) { }

	[Address(RVA = "0x158ED18", Offset = "0x158ED18", Length = "0x8")]
	[Token(Token = "0x60012E3")]
	internal void set_DeclaredURI(string value) { }

	[Address(RVA = "0x158ECA4", Offset = "0x158ECA4", Length = "0x8")]
	[Token(Token = "0x60012D3")]
	internal void set_IsExternal(bool value) { }

	[Address(RVA = "0x158ECE8", Offset = "0x158ECE8", Length = "0x8")]
	[Token(Token = "0x60012DB")]
	internal void set_Line(int value) { }

	[Address(RVA = "0x158ECC4", Offset = "0x158ECC4", Length = "0x8")]
	[Token(Token = "0x60012D7")]
	internal void set_NData(XmlQualifiedName value) { }

	[Address(RVA = "0x158ED10", Offset = "0x158ED10", Length = "0x8")]
	[Token(Token = "0x60012E1")]
	internal void set_ParsingInProgress(bool value) { }

	[Address(RVA = "0x158ECF8", Offset = "0x158ECF8", Length = "0x8")]
	[Token(Token = "0x60012DD")]
	internal void set_Pos(int value) { }

	[Address(RVA = "0x158EC94", Offset = "0x158EC94", Length = "0x8")]
	[Token(Token = "0x60012D1")]
	internal void set_Pubid(string value) { }

	[Address(RVA = "0x158ECD4", Offset = "0x158ECD4", Length = "0xC")]
	[Token(Token = "0x60012D9")]
	internal void set_Text(string value) { }

	[Address(RVA = "0x158EC7C", Offset = "0x158EC7C", Length = "0x10")]
	[Token(Token = "0x60012CF")]
	internal void set_Url(string value) { }

	[Address(RVA = "0x158EAB8", Offset = "0x158EAB8", Length = "0x24")]
	[Token(Token = "0x60012C5")]
	private override string System.Xml.IDtdEntityInfo.get_BaseUriString() { }

	[Address(RVA = "0x158EB00", Offset = "0x158EB00", Length = "0x24")]
	[Token(Token = "0x60012C6")]
	private override string System.Xml.IDtdEntityInfo.get_DeclaredUriString() { }

	[Address(RVA = "0x158EA80", Offset = "0x158EA80", Length = "0x8")]
	[Token(Token = "0x60012C2")]
	private override bool System.Xml.IDtdEntityInfo.get_IsDeclaredInExternal() { }

	[Address(RVA = "0x158EA78", Offset = "0x158EA78", Length = "0x8")]
	[Token(Token = "0x60012C1")]
	private override bool System.Xml.IDtdEntityInfo.get_IsExternal() { }

	[Address(RVA = "0x158EAB0", Offset = "0x158EAB0", Length = "0x8")]
	[Token(Token = "0x60012C4")]
	private override bool System.Xml.IDtdEntityInfo.get_IsParameterEntity() { }

	[Address(RVA = "0x158EA88", Offset = "0x158EA88", Length = "0x28")]
	[Token(Token = "0x60012C3")]
	private override bool System.Xml.IDtdEntityInfo.get_IsUnparsedEntity() { }

	[Address(RVA = "0x158EB60", Offset = "0x158EB60", Length = "0x8")]
	[Token(Token = "0x60012CA")]
	private override int System.Xml.IDtdEntityInfo.get_LineNumber() { }

	[Address(RVA = "0x158EB68", Offset = "0x158EB68", Length = "0x8")]
	[Token(Token = "0x60012CB")]
	private override int System.Xml.IDtdEntityInfo.get_LinePosition() { }

	[Address(RVA = "0x158EA60", Offset = "0x158EA60", Length = "0x18")]
	[Token(Token = "0x60012C0")]
	private override string System.Xml.IDtdEntityInfo.get_Name() { }

	[Address(RVA = "0x158EB50", Offset = "0x158EB50", Length = "0x8")]
	[Token(Token = "0x60012C8")]
	private override string System.Xml.IDtdEntityInfo.get_PublicId() { }

	[Address(RVA = "0x158EB48", Offset = "0x158EB48", Length = "0x8")]
	[Token(Token = "0x60012C7")]
	private override string System.Xml.IDtdEntityInfo.get_SystemId() { }

	[Address(RVA = "0x158EB58", Offset = "0x158EB58", Length = "0x8")]
	[Token(Token = "0x60012C9")]
	private override string System.Xml.IDtdEntityInfo.get_Text() { }

}


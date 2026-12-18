namespace System.Data;

[Token(Token = "0x20000A3")]
internal sealed class DataTextReader : XmlReader
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000347")]
	private XmlReader _xmlreader; //Field offset: 0x10

	[Token(Token = "0x17000130")]
	public virtual int AttributeCount
	{
		[Address(RVA = "0x14D3B9C", Offset = "0x14D3B9C", Length = "0x20")]
		[Token(Token = "0x6000851")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700012A")]
	public virtual string BaseURI
	{
		[Address(RVA = "0x14D3ADC", Offset = "0x14D3ADC", Length = "0x20")]
		[Token(Token = "0x600084B")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000135")]
	public virtual bool CanReadValueChunk
	{
		[Address(RVA = "0x14D3DFC", Offset = "0x14D3DFC", Length = "0x20")]
		[Token(Token = "0x6000864")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000134")]
	public virtual bool CanResolveEntity
	{
		[Address(RVA = "0x14D3DBC", Offset = "0x14D3DBC", Length = "0x20")]
		[Token(Token = "0x6000862")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000129")]
	public virtual int Depth
	{
		[Address(RVA = "0x14D3AC0", Offset = "0x14D3AC0", Length = "0x1C")]
		[Token(Token = "0x600084A")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000131")]
	public virtual bool EOF
	{
		[Address(RVA = "0x14D3CFC", Offset = "0x14D3CFC", Length = "0x20")]
		[Token(Token = "0x600085C")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700012C")]
	public virtual bool IsDefault
	{
		[Address(RVA = "0x14D3B1C", Offset = "0x14D3B1C", Length = "0x20")]
		[Token(Token = "0x600084D")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700012B")]
	public virtual bool IsEmptyElement
	{
		[Address(RVA = "0x14D3AFC", Offset = "0x14D3AFC", Length = "0x20")]
		[Token(Token = "0x600084C")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000125")]
	public virtual string LocalName
	{
		[Address(RVA = "0x14D3A50", Offset = "0x14D3A50", Length = "0x1C")]
		[Token(Token = "0x6000846")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000124")]
	public virtual string Name
	{
		[Address(RVA = "0x14D3A34", Offset = "0x14D3A34", Length = "0x1C")]
		[Token(Token = "0x6000845")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000126")]
	public virtual string NamespaceURI
	{
		[Address(RVA = "0x14D3A6C", Offset = "0x14D3A6C", Length = "0x1C")]
		[Token(Token = "0x6000847")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000133")]
	public virtual XmlNameTable NameTable
	{
		[Address(RVA = "0x14D3D7C", Offset = "0x14D3D7C", Length = "0x20")]
		[Token(Token = "0x6000860")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000123")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x14D3A18", Offset = "0x14D3A18", Length = "0x1C")]
		[Token(Token = "0x6000844")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000127")]
	public virtual string Prefix
	{
		[Address(RVA = "0x14D3A88", Offset = "0x14D3A88", Length = "0x1C")]
		[Token(Token = "0x6000848")]
		 get { } //Length: 28
	}

	[Token(Token = "0x1700012D")]
	public virtual char QuoteChar
	{
		[Address(RVA = "0x14D3B3C", Offset = "0x14D3B3C", Length = "0x20")]
		[Token(Token = "0x600084E")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000132")]
	public virtual ReadState ReadState
	{
		[Address(RVA = "0x14D3D3C", Offset = "0x14D3D3C", Length = "0x20")]
		[Token(Token = "0x600085E")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000122")]
	public virtual XmlReaderSettings Settings
	{
		[Address(RVA = "0x14D39FC", Offset = "0x14D39FC", Length = "0x1C")]
		[Token(Token = "0x6000843")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000128")]
	public virtual string Value
	{
		[Address(RVA = "0x14D3AA4", Offset = "0x14D3AA4", Length = "0x1C")]
		[Token(Token = "0x6000849")]
		 get { } //Length: 28
	}

	[Token(Token = "0x1700012F")]
	public virtual string XmlLang
	{
		[Address(RVA = "0x14D3B7C", Offset = "0x14D3B7C", Length = "0x20")]
		[Token(Token = "0x6000850")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700012E")]
	public virtual XmlSpace XmlSpace
	{
		[Address(RVA = "0x14D3B5C", Offset = "0x14D3B5C", Length = "0x20")]
		[Token(Token = "0x600084F")]
		 get { } //Length: 32
	}

	[Address(RVA = "0x14D3990", Offset = "0x14D3990", Length = "0x6C")]
	[Token(Token = "0x6000842")]
	private DataTextReader(XmlReader input) { }

	[Address(RVA = "0x14D3D1C", Offset = "0x14D3D1C", Length = "0x20")]
	[Token(Token = "0x600085D")]
	public virtual void Close() { }

	[Address(RVA = "0x14D3938", Offset = "0x14D3938", Length = "0x58")]
	[Token(Token = "0x6000841")]
	internal static XmlReader CreateReader(XmlReader xr) { }

	[Address(RVA = "0x14D3B9C", Offset = "0x14D3B9C", Length = "0x20")]
	[Token(Token = "0x6000851")]
	public virtual int get_AttributeCount() { }

	[Address(RVA = "0x14D3ADC", Offset = "0x14D3ADC", Length = "0x20")]
	[Token(Token = "0x600084B")]
	public virtual string get_BaseURI() { }

	[Address(RVA = "0x14D3DFC", Offset = "0x14D3DFC", Length = "0x20")]
	[Token(Token = "0x6000864")]
	public virtual bool get_CanReadValueChunk() { }

	[Address(RVA = "0x14D3DBC", Offset = "0x14D3DBC", Length = "0x20")]
	[Token(Token = "0x6000862")]
	public virtual bool get_CanResolveEntity() { }

	[Address(RVA = "0x14D3AC0", Offset = "0x14D3AC0", Length = "0x1C")]
	[Token(Token = "0x600084A")]
	public virtual int get_Depth() { }

	[Address(RVA = "0x14D3CFC", Offset = "0x14D3CFC", Length = "0x20")]
	[Token(Token = "0x600085C")]
	public virtual bool get_EOF() { }

	[Address(RVA = "0x14D3B1C", Offset = "0x14D3B1C", Length = "0x20")]
	[Token(Token = "0x600084D")]
	public virtual bool get_IsDefault() { }

	[Address(RVA = "0x14D3AFC", Offset = "0x14D3AFC", Length = "0x20")]
	[Token(Token = "0x600084C")]
	public virtual bool get_IsEmptyElement() { }

	[Address(RVA = "0x14D3A50", Offset = "0x14D3A50", Length = "0x1C")]
	[Token(Token = "0x6000846")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x14D3A34", Offset = "0x14D3A34", Length = "0x1C")]
	[Token(Token = "0x6000845")]
	public virtual string get_Name() { }

	[Address(RVA = "0x14D3A6C", Offset = "0x14D3A6C", Length = "0x1C")]
	[Token(Token = "0x6000847")]
	public virtual string get_NamespaceURI() { }

	[Address(RVA = "0x14D3D7C", Offset = "0x14D3D7C", Length = "0x20")]
	[Token(Token = "0x6000860")]
	public virtual XmlNameTable get_NameTable() { }

	[Address(RVA = "0x14D3A18", Offset = "0x14D3A18", Length = "0x1C")]
	[Token(Token = "0x6000844")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x14D3A88", Offset = "0x14D3A88", Length = "0x1C")]
	[Token(Token = "0x6000848")]
	public virtual string get_Prefix() { }

	[Address(RVA = "0x14D3B3C", Offset = "0x14D3B3C", Length = "0x20")]
	[Token(Token = "0x600084E")]
	public virtual char get_QuoteChar() { }

	[Address(RVA = "0x14D3D3C", Offset = "0x14D3D3C", Length = "0x20")]
	[Token(Token = "0x600085E")]
	public virtual ReadState get_ReadState() { }

	[Address(RVA = "0x14D39FC", Offset = "0x14D39FC", Length = "0x1C")]
	[Token(Token = "0x6000843")]
	public virtual XmlReaderSettings get_Settings() { }

	[Address(RVA = "0x14D3AA4", Offset = "0x14D3AA4", Length = "0x1C")]
	[Token(Token = "0x6000849")]
	public virtual string get_Value() { }

	[Address(RVA = "0x14D3B7C", Offset = "0x14D3B7C", Length = "0x20")]
	[Token(Token = "0x6000850")]
	public virtual string get_XmlLang() { }

	[Address(RVA = "0x14D3B5C", Offset = "0x14D3B5C", Length = "0x20")]
	[Token(Token = "0x600084F")]
	public virtual XmlSpace get_XmlSpace() { }

	[Address(RVA = "0x14D3BDC", Offset = "0x14D3BDC", Length = "0x20")]
	[Token(Token = "0x6000853")]
	public virtual string GetAttribute(string localName, string namespaceURI) { }

	[Address(RVA = "0x14D3BFC", Offset = "0x14D3BFC", Length = "0x20")]
	[Token(Token = "0x6000854")]
	public virtual string GetAttribute(int i) { }

	[Address(RVA = "0x14D3BBC", Offset = "0x14D3BBC", Length = "0x20")]
	[Token(Token = "0x6000852")]
	public virtual string GetAttribute(string name) { }

	[Address(RVA = "0x14D3D9C", Offset = "0x14D3D9C", Length = "0x20")]
	[Token(Token = "0x6000861")]
	public virtual string LookupNamespace(string prefix) { }

	[Address(RVA = "0x14D3C3C", Offset = "0x14D3C3C", Length = "0x20")]
	[Token(Token = "0x6000856")]
	public virtual void MoveToAttribute(int i) { }

	[Address(RVA = "0x14D3C1C", Offset = "0x14D3C1C", Length = "0x20")]
	[Token(Token = "0x6000855")]
	public virtual bool MoveToAttribute(string name) { }

	[Address(RVA = "0x14D3C9C", Offset = "0x14D3C9C", Length = "0x20")]
	[Token(Token = "0x6000859")]
	public virtual bool MoveToElement() { }

	[Address(RVA = "0x14D3C5C", Offset = "0x14D3C5C", Length = "0x20")]
	[Token(Token = "0x6000857")]
	public virtual bool MoveToFirstAttribute() { }

	[Address(RVA = "0x14D3C7C", Offset = "0x14D3C7C", Length = "0x20")]
	[Token(Token = "0x6000858")]
	public virtual bool MoveToNextAttribute() { }

	[Address(RVA = "0x14D3CDC", Offset = "0x14D3CDC", Length = "0x20")]
	[Token(Token = "0x600085B")]
	public virtual bool Read() { }

	[Address(RVA = "0x14D3CBC", Offset = "0x14D3CBC", Length = "0x20")]
	[Token(Token = "0x600085A")]
	public virtual bool ReadAttributeValue() { }

	[Address(RVA = "0x14D3E1C", Offset = "0x14D3E1C", Length = "0x20")]
	[Token(Token = "0x6000865")]
	public virtual string ReadString() { }

	[Address(RVA = "0x14D3DDC", Offset = "0x14D3DDC", Length = "0x20")]
	[Token(Token = "0x6000863")]
	public virtual void ResolveEntity() { }

	[Address(RVA = "0x14D3D5C", Offset = "0x14D3D5C", Length = "0x20")]
	[Token(Token = "0x600085F")]
	public virtual void Skip() { }

}


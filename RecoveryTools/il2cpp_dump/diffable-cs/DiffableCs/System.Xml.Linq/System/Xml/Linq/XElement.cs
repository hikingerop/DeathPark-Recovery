namespace System.Xml.Linq;

[Token(Token = "0x200000F")]
[XmlSchemaProvider(null, IsAny = True)]
[XmlTypeConvertor("ConvertForAssignment")]
public class XElement : XContainer, IXmlSerializable
{
	[CompilerGenerated]
	[Token(Token = "0x2000010")]
	private sealed class <GetAttributes>d__116 : IEnumerable<XAttribute>, IEnumerable, IEnumerator<XAttribute>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400001D")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400001E")]
		private XAttribute <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400001F")]
		private int <>l__initialThreadId; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000020")]
		public XElement <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000021")]
		private XName name; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000022")]
		public XName <>3__name; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000023")]
		private XAttribute <a>5__2; //Field offset: 0x40

		[Token(Token = "0x1700001B")]
		private override XAttribute System.Collections.Generic.IEnumerator<System.Xml.Linq.XAttribute>.Current
		{
			[Address(RVA = "0x1549754", Offset = "0x1549754", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000078")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700001C")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1549794", Offset = "0x1549794", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600007A")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x1548DDC", Offset = "0x1548DDC", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x6000075")]
		public <GetAttributes>d__116(int <>1__state) { }

		[Address(RVA = "0x15496AC", Offset = "0x15496AC", Length = "0xA8")]
		[Token(Token = "0x6000077")]
		private override bool MoveNext() { }

		[Address(RVA = "0x154979C", Offset = "0x154979C", Length = "0xA4")]
		[DebuggerHidden]
		[Token(Token = "0x600007B")]
		private override IEnumerator<XAttribute> System.Collections.Generic.IEnumerable<System.Xml.Linq.XAttribute>.GetEnumerator() { }

		[Address(RVA = "0x1549754", Offset = "0x1549754", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000078")]
		private override XAttribute System.Collections.Generic.IEnumerator<System.Xml.Linq.XAttribute>.get_Current() { }

		[Address(RVA = "0x1549840", Offset = "0x1549840", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600007C")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0x1549794", Offset = "0x1549794", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600007A")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x154975C", Offset = "0x154975C", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000079")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x15496A8", Offset = "0x15496A8", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000076")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400001B")]
	internal XName name; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400001C")]
	internal XAttribute lastAttr; //Field offset: 0x38

	[Token(Token = "0x17000016")]
	public bool HasAttributes
	{
		[Address(RVA = "0x15483CC", Offset = "0x15483CC", Length = "0x10")]
		[Token(Token = "0x600005E")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000017")]
	public bool IsEmpty
	{
		[Address(RVA = "0x15483DC", Offset = "0x15483DC", Length = "0x10")]
		[Token(Token = "0x600005F")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000018")]
	public XName Name
	{
		[Address(RVA = "0x15483EC", Offset = "0x15483EC", Length = "0x8")]
		[Token(Token = "0x6000060")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000019")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x15483F4", Offset = "0x15483F4", Length = "0x8")]
		[Token(Token = "0x6000061")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001A")]
	public string Value
	{
		[Address(RVA = "0x15483FC", Offset = "0x15483FC", Length = "0x70")]
		[Token(Token = "0x6000062")]
		 get { } //Length: 112
	}

	[Address(RVA = "0x154725C", Offset = "0x154725C", Length = "0x74")]
	[Token(Token = "0x600005B")]
	public XElement(XName name) { }

	[Address(RVA = "0x1548310", Offset = "0x1548310", Length = "0xBC")]
	[Token(Token = "0x600005C")]
	public XElement(XElement other) { }

	[Address(RVA = "0x1545248", Offset = "0x1545248", Length = "0x7C")]
	[Token(Token = "0x600005D")]
	public XElement(XStreamingElement other) { }

	[Address(RVA = "0x1548A6C", Offset = "0x1548A6C", Length = "0xE8")]
	[Token(Token = "0x600006A")]
	internal virtual void AddAttribute(XAttribute a) { }

	[Address(RVA = "0x1548C7C", Offset = "0x1548C7C", Length = "0x108")]
	[Token(Token = "0x600006B")]
	internal virtual void AddAttributeSkipNotify(XAttribute a) { }

	[Address(RVA = "0x1548B54", Offset = "0x1548B54", Length = "0x128")]
	[Token(Token = "0x600006C")]
	internal void AppendAttribute(XAttribute a) { }

	[Address(RVA = "0x15472D0", Offset = "0x15472D0", Length = "0x34")]
	[Token(Token = "0x600006D")]
	internal void AppendAttributeSkipNotify(XAttribute a) { }

	[Address(RVA = "0x154846C", Offset = "0x154846C", Length = "0x3C")]
	[Token(Token = "0x6000063")]
	public XAttribute Attribute(XName name) { }

	[Address(RVA = "0x15484A8", Offset = "0x15484A8", Length = "0x8")]
	[Token(Token = "0x6000064")]
	public IEnumerable<XAttribute> Attributes() { }

	[Address(RVA = "0x1548D84", Offset = "0x1548D84", Length = "0x58")]
	[Token(Token = "0x600006E")]
	internal virtual XNode CloneNode() { }

	[Address(RVA = "0x15483CC", Offset = "0x15483CC", Length = "0x10")]
	[Token(Token = "0x600005E")]
	public bool get_HasAttributes() { }

	[Address(RVA = "0x15483DC", Offset = "0x15483DC", Length = "0x10")]
	[Token(Token = "0x600005F")]
	public bool get_IsEmpty() { }

	[Address(RVA = "0x15483EC", Offset = "0x15483EC", Length = "0x8")]
	[Token(Token = "0x6000060")]
	public XName get_Name() { }

	[Address(RVA = "0x15483F4", Offset = "0x15483F4", Length = "0x8")]
	[Token(Token = "0x6000061")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x15483FC", Offset = "0x15483FC", Length = "0x70")]
	[Token(Token = "0x6000062")]
	public string get_Value() { }

	[Address(RVA = "0x15484B0", Offset = "0x15484B0", Length = "0x80")]
	[IteratorStateMachine(typeof(<GetAttributes>d__116))]
	[Token(Token = "0x600006F")]
	private IEnumerable<XAttribute> GetAttributes(XName name) { }

	[Address(RVA = "0x154853C", Offset = "0x154853C", Length = "0xF4")]
	[Token(Token = "0x6000070")]
	private string GetNamespaceOfPrefixInScope(string prefix, XElement outOfScope) { }

	[Address(RVA = "0x1543EC0", Offset = "0x1543EC0", Length = "0x214")]
	[Token(Token = "0x6000065")]
	public string GetPrefixOfNamespace(XNamespace ns) { }

	[Address(RVA = "0x15489E8", Offset = "0x15489E8", Length = "0x78")]
	[Token(Token = "0x6000071")]
	private void ReadElementFrom(XmlReader r, LoadOptions o) { }

	[Address(RVA = "0x1548E10", Offset = "0x1548E10", Length = "0x4F4")]
	[Token(Token = "0x6000072")]
	private void ReadElementFromImpl(XmlReader r, LoadOptions o) { }

	[Address(RVA = "0x15474F0", Offset = "0x15474F0", Length = "0x70")]
	[Token(Token = "0x6000073")]
	internal void SetEndElementLineInfo(int lineNumber, int linePosition) { }

	[Address(RVA = "0x154884C", Offset = "0x154884C", Length = "0x8")]
	[Token(Token = "0x6000067")]
	private override XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	[Address(RVA = "0x1548854", Offset = "0x1548854", Length = "0x194")]
	[Token(Token = "0x6000068")]
	private override void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	[Address(RVA = "0x1548A60", Offset = "0x1548A60", Length = "0xC")]
	[Token(Token = "0x6000069")]
	private override void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	[Address(RVA = "0x1549574", Offset = "0x1549574", Length = "0x134")]
	[Token(Token = "0x6000074")]
	internal virtual void ValidateNode(XNode node, XNode previous) { }

	[Address(RVA = "0x1548630", Offset = "0x1548630", Length = "0x80")]
	[Token(Token = "0x6000066")]
	public virtual void WriteTo(XmlWriter writer) { }

}


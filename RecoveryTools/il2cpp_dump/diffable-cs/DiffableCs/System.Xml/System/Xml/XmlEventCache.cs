namespace System.Xml;

[Token(Token = "0x200004C")]
internal sealed class XmlEventCache : XmlRawWriter
{
	[Token(Token = "0x200004E")]
	private struct XmlEvent
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001A2")]
		private XmlEventType eventType; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001A3")]
		private string s1; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001A4")]
		private string s2; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001A5")]
		private string s3; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40001A6")]
		private object o; //Field offset: 0x20

		[Token(Token = "0x1700007A")]
		public XmlEventType EventType
		{
			[Address(RVA = "0x160E7FC", Offset = "0x160E7FC", Length = "0x8")]
			[Token(Token = "0x60002FB")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700007E")]
		public object Object
		{
			[Address(RVA = "0x160E81C", Offset = "0x160E81C", Length = "0x8")]
			[Token(Token = "0x60002FF")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700007B")]
		public string String1
		{
			[Address(RVA = "0x160E804", Offset = "0x160E804", Length = "0x8")]
			[Token(Token = "0x60002FC")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700007C")]
		public string String2
		{
			[Address(RVA = "0x160E80C", Offset = "0x160E80C", Length = "0x8")]
			[Token(Token = "0x60002FD")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700007D")]
		public string String3
		{
			[Address(RVA = "0x160E814", Offset = "0x160E814", Length = "0x8")]
			[Token(Token = "0x60002FE")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x160E7FC", Offset = "0x160E7FC", Length = "0x8")]
		[Token(Token = "0x60002FB")]
		public XmlEventType get_EventType() { }

		[Address(RVA = "0x160E81C", Offset = "0x160E81C", Length = "0x8")]
		[Token(Token = "0x60002FF")]
		public object get_Object() { }

		[Address(RVA = "0x160E804", Offset = "0x160E804", Length = "0x8")]
		[Token(Token = "0x60002FC")]
		public string get_String1() { }

		[Address(RVA = "0x160E80C", Offset = "0x160E80C", Length = "0x8")]
		[Token(Token = "0x60002FD")]
		public string get_String2() { }

		[Address(RVA = "0x160E814", Offset = "0x160E814", Length = "0x8")]
		[Token(Token = "0x60002FE")]
		public string get_String3() { }

		[Address(RVA = "0x160E7F4", Offset = "0x160E7F4", Length = "0x8")]
		[Token(Token = "0x60002F5")]
		public void InitEvent(XmlEventType eventType) { }

		[Address(RVA = "0x160E7B0", Offset = "0x160E7B0", Length = "0xC")]
		[Token(Token = "0x60002F6")]
		public void InitEvent(XmlEventType eventType, string s1) { }

		[Address(RVA = "0x160E7BC", Offset = "0x160E7BC", Length = "0xC")]
		[Token(Token = "0x60002F7")]
		public void InitEvent(XmlEventType eventType, string s1, string s2) { }

		[Address(RVA = "0x160E7C8", Offset = "0x160E7C8", Length = "0x10")]
		[Token(Token = "0x60002F8")]
		public void InitEvent(XmlEventType eventType, string s1, string s2, string s3) { }

		[Address(RVA = "0x160E7D8", Offset = "0x160E7D8", Length = "0x10")]
		[Token(Token = "0x60002F9")]
		public void InitEvent(XmlEventType eventType, string s1, string s2, string s3, object o) { }

		[Address(RVA = "0x160E7E8", Offset = "0x160E7E8", Length = "0xC")]
		[Token(Token = "0x60002FA")]
		public void InitEvent(XmlEventType eventType, object o) { }

	}

	[Token(Token = "0x200004D")]
	private enum XmlEventType
	{
		Unknown = 0,
		DocType = 1,
		StartElem = 2,
		StartAttr = 3,
		EndAttr = 4,
		CData = 5,
		Comment = 6,
		PI = 7,
		Whitespace = 8,
		String = 9,
		Raw = 10,
		EntRef = 11,
		CharEnt = 12,
		SurrCharEnt = 13,
		Base64 = 14,
		BinHex = 15,
		XmlDecl1 = 16,
		XmlDecl2 = 17,
		StartContent = 18,
		EndElem = 19,
		FullEndElem = 20,
		Nmsp = 21,
		EndBase64 = 22,
		Close = 23,
		Flush = 24,
		Dispose = 25,
	}

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000181")]
	private List<XmlEvent[]> pages; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000182")]
	private XmlEvent[] pageCurr; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000183")]
	private int pageSize; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000184")]
	private bool hasRootNode; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000185")]
	private StringConcat singleText; //Field offset: 0x40
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000186")]
	private string baseUri; //Field offset: 0x78

	[Address(RVA = "0x1609630", Offset = "0x1609630", Length = "0x30")]
	[Token(Token = "0x60002CE")]
	public XmlEventCache(string baseUri, bool hasRootNode) { }

	[Address(RVA = "0x160E2C8", Offset = "0x160E2C8", Length = "0x50")]
	[Token(Token = "0x60002F2")]
	private void AddEvent(XmlEventType eventType, object o) { }

	[Address(RVA = "0x160E008", Offset = "0x160E008", Length = "0x70")]
	[Token(Token = "0x60002F1")]
	private void AddEvent(XmlEventType eventType, string s1, string s2, string s3, object o) { }

	[Address(RVA = "0x160E08C", Offset = "0x160E08C", Length = "0x64")]
	[Token(Token = "0x60002F0")]
	private void AddEvent(XmlEventType eventType, string s1, string s2, string s3) { }

	[Address(RVA = "0x160E184", Offset = "0x160E184", Length = "0x5C")]
	[Token(Token = "0x60002EF")]
	private void AddEvent(XmlEventType eventType, string s1, string s2) { }

	[Address(RVA = "0x160E118", Offset = "0x160E118", Length = "0x50")]
	[Token(Token = "0x60002EE")]
	private void AddEvent(XmlEventType eventType, string s1) { }

	[Address(RVA = "0x160DFA8", Offset = "0x160DFA8", Length = "0x48")]
	[Token(Token = "0x60002ED")]
	private void AddEvent(XmlEventType eventType) { }

	[Address(RVA = "0x160E4B0", Offset = "0x160E4B0", Length = "0x8")]
	[Token(Token = "0x60002E2")]
	public virtual void Close() { }

	[Address(RVA = "0x160E4D0", Offset = "0x160E4D0", Length = "0xA8")]
	[Token(Token = "0x60002E5")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x160A110", Offset = "0x160A110", Length = "0x14")]
	[Token(Token = "0x60002CF")]
	public void EndEvents() { }

	[Address(RVA = "0x160A124", Offset = "0x160A124", Length = "0x6F0")]
	[Token(Token = "0x60002D0")]
	public void EventsToWriter(XmlWriter writer) { }

	[Address(RVA = "0x160E4B8", Offset = "0x160E4B8", Length = "0x8")]
	[Token(Token = "0x60002E3")]
	public virtual void Flush() { }

	[Address(RVA = "0x160E638", Offset = "0x160E638", Length = "0x178")]
	[Token(Token = "0x60002F3")]
	private int NewEvent() { }

	[Address(RVA = "0x160E5F0", Offset = "0x160E5F0", Length = "0x8")]
	[Token(Token = "0x60002E8")]
	internal virtual void StartElementContent() { }

	[Address(RVA = "0x160E3D0", Offset = "0x160E3D0", Length = "0xB4")]
	[Token(Token = "0x60002F4")]
	private static Byte[] ToBytes(Byte[] buffer, int index, int count) { }

	[Address(RVA = "0x160E3A4", Offset = "0x160E3A4", Length = "0x2C")]
	[Token(Token = "0x60002E0")]
	public virtual void WriteBase64(Byte[] buffer, int index, int count) { }

	[Address(RVA = "0x160E484", Offset = "0x160E484", Length = "0x2C")]
	[Token(Token = "0x60002E1")]
	public virtual void WriteBinHex(Byte[] buffer, int index, int count) { }

	[Address(RVA = "0x160E10C", Offset = "0x160E10C", Length = "0xC")]
	[Token(Token = "0x60002D5")]
	public virtual void WriteCData(string text) { }

	[Address(RVA = "0x160E288", Offset = "0x160E288", Length = "0x40")]
	[Token(Token = "0x60002DE")]
	public virtual void WriteCharEntity(char ch) { }

	[Address(RVA = "0x160E210", Offset = "0x160E210", Length = "0x30")]
	[Token(Token = "0x60002DA")]
	public virtual void WriteChars(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x160E168", Offset = "0x160E168", Length = "0xC")]
	[Token(Token = "0x60002D6")]
	public virtual void WriteComment(string text) { }

	[Address(RVA = "0x160DFF0", Offset = "0x160DFF0", Length = "0x18")]
	[Token(Token = "0x60002D1")]
	public virtual void WriteDocType(string name, string pubid, string sysid, string subset) { }

	[Address(RVA = "0x160E104", Offset = "0x160E104", Length = "0x8")]
	[Token(Token = "0x60002D4")]
	public virtual void WriteEndAttribute() { }

	[Address(RVA = "0x160E630", Offset = "0x160E630", Length = "0x8")]
	[Token(Token = "0x60002EC")]
	internal virtual void WriteEndBase64() { }

	[Address(RVA = "0x160E5F8", Offset = "0x160E5F8", Length = "0x14")]
	[Token(Token = "0x60002E9")]
	internal virtual void WriteEndElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x160E27C", Offset = "0x160E27C", Length = "0xC")]
	[Token(Token = "0x60002DD")]
	public virtual void WriteEntityRef(string name) { }

	[Address(RVA = "0x160E60C", Offset = "0x160E60C", Length = "0x14")]
	[Token(Token = "0x60002EA")]
	internal virtual void WriteFullEndElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x160E620", Offset = "0x160E620", Length = "0x10")]
	[Token(Token = "0x60002EB")]
	internal virtual void WriteNamespaceDeclaration(string prefix, string ns) { }

	[Address(RVA = "0x160E174", Offset = "0x160E174", Length = "0x10")]
	[Token(Token = "0x60002D7")]
	public virtual void WriteProcessingInstruction(string name, string text) { }

	[Address(RVA = "0x160E270", Offset = "0x160E270", Length = "0xC")]
	[Token(Token = "0x60002DC")]
	public virtual void WriteRaw(string data) { }

	[Address(RVA = "0x160E240", Offset = "0x160E240", Length = "0x30")]
	[Token(Token = "0x60002DB")]
	public virtual void WriteRaw(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x160E0F0", Offset = "0x160E0F0", Length = "0x14")]
	[Token(Token = "0x60002D3")]
	public virtual void WriteStartAttribute(string prefix, string localName, string ns) { }

	[Address(RVA = "0x160E078", Offset = "0x160E078", Length = "0x14")]
	[Token(Token = "0x60002D2")]
	public virtual void WriteStartElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x160E1EC", Offset = "0x160E1EC", Length = "0x24")]
	[Token(Token = "0x60002D9")]
	public virtual void WriteString(string text) { }

	[Address(RVA = "0x160E318", Offset = "0x160E318", Length = "0x8C")]
	[Token(Token = "0x60002DF")]
	public virtual void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	[Address(RVA = "0x160E4C0", Offset = "0x160E4C0", Length = "0x10")]
	[Token(Token = "0x60002E4")]
	public virtual void WriteValue(string value) { }

	[Address(RVA = "0x160E1E0", Offset = "0x160E1E0", Length = "0xC")]
	[Token(Token = "0x60002D8")]
	public virtual void WriteWhitespace(string ws) { }

	[Address(RVA = "0x160E578", Offset = "0x160E578", Length = "0x6C")]
	[Token(Token = "0x60002E6")]
	internal virtual void WriteXmlDeclaration(XmlStandalone standalone) { }

	[Address(RVA = "0x160E5E4", Offset = "0x160E5E4", Length = "0xC")]
	[Token(Token = "0x60002E7")]
	internal virtual void WriteXmlDeclaration(string xmldecl) { }

}


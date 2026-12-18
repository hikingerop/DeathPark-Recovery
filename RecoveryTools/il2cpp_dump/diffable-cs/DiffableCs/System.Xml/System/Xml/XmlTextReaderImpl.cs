namespace System.Xml;

[Token(Token = "0x2000056")]
internal class XmlTextReaderImpl : XmlReader, IXmlLineInfo, IXmlNamespaceResolver
{
	[Token(Token = "0x2000063")]
	private class DtdDefaultAttributeInfoToNodeDataComparer : IComparer<Object>
	{
		[Token(Token = "0x400029C")]
		private static IComparer<Object> s_instance; //Field offset: 0x0

		[Token(Token = "0x17000130")]
		internal static IComparer<Object> Instance
		{
			[Address(RVA = "0x1614168", Offset = "0x1614168", Length = "0x58")]
			[Token(Token = "0x6000540")]
			internal get { } //Length: 88
		}

		[Address(RVA = "0x1614508", Offset = "0x1614508", Length = "0x5C")]
		[Token(Token = "0x6000543")]
		private static DtdDefaultAttributeInfoToNodeDataComparer() { }

		[Address(RVA = "0x1614500", Offset = "0x1614500", Length = "0x8")]
		[Token(Token = "0x6000542")]
		public DtdDefaultAttributeInfoToNodeDataComparer() { }

		[Address(RVA = "0x16141C0", Offset = "0x16141C0", Length = "0x340")]
		[Token(Token = "0x6000541")]
		public override int Compare(object x, object y) { }

		[Address(RVA = "0x1614168", Offset = "0x1614168", Length = "0x58")]
		[Token(Token = "0x6000540")]
		internal static IComparer<Object> get_Instance() { }

	}

	[Token(Token = "0x2000061")]
	public class DtdParserProxy : IDtdParserAdapterV1, IDtdParserAdapterWithValidation, IDtdParserAdapter
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000287")]
		private XmlTextReaderImpl reader; //Field offset: 0x10

		[Token(Token = "0x1700011B")]
		private override Uri System.Xml.IDtdParserAdapter.BaseUri
		{
			[Address(RVA = "0x1613908", Offset = "0x1613908", Length = "0x18")]
			[Token(Token = "0x6000509")]
			private get { } //Length: 24
		}

		[Token(Token = "0x1700011F")]
		private override int System.Xml.IDtdParserAdapter.CurrentPosition
		{
			[Address(RVA = "0x1613968", Offset = "0x1613968", Length = "0x18")]
			[Token(Token = "0x600050D")]
			private get { } //Length: 24
			[Address(RVA = "0x1613980", Offset = "0x1613980", Length = "0x18")]
			[Token(Token = "0x600050E")]
			private set { } //Length: 24
		}

		[Token(Token = "0x17000120")]
		private override int System.Xml.IDtdParserAdapter.EntityStackLength
		{
			[Address(RVA = "0x1613998", Offset = "0x1613998", Length = "0x18")]
			[Token(Token = "0x600050F")]
			private get { } //Length: 24
		}

		[Token(Token = "0x17000121")]
		private override bool System.Xml.IDtdParserAdapter.IsEntityEolNormalized
		{
			[Address(RVA = "0x16139B0", Offset = "0x16139B0", Length = "0x18")]
			[Token(Token = "0x6000510")]
			private get { } //Length: 24
		}

		[Token(Token = "0x1700011C")]
		private override bool System.Xml.IDtdParserAdapter.IsEof
		{
			[Address(RVA = "0x1613920", Offset = "0x1613920", Length = "0x18")]
			[Token(Token = "0x600050A")]
			private get { } //Length: 24
		}

		[Token(Token = "0x17000122")]
		private override int System.Xml.IDtdParserAdapter.LineNo
		{
			[Address(RVA = "0x16139E0", Offset = "0x16139E0", Length = "0x18")]
			[Token(Token = "0x6000512")]
			private get { } //Length: 24
		}

		[Token(Token = "0x17000123")]
		private override int System.Xml.IDtdParserAdapter.LineStartPosition
		{
			[Address(RVA = "0x16139F8", Offset = "0x16139F8", Length = "0x18")]
			[Token(Token = "0x6000513")]
			private get { } //Length: 24
		}

		[Token(Token = "0x1700011A")]
		private override IXmlNamespaceResolver System.Xml.IDtdParserAdapter.NamespaceResolver
		{
			[Address(RVA = "0x16138F0", Offset = "0x16138F0", Length = "0x18")]
			[Token(Token = "0x6000508")]
			private get { } //Length: 24
		}

		[Token(Token = "0x17000119")]
		private override XmlNameTable System.Xml.IDtdParserAdapter.NameTable
		{
			[Address(RVA = "0x16138D8", Offset = "0x16138D8", Length = "0x18")]
			[Token(Token = "0x6000507")]
			private get { } //Length: 24
		}

		[Token(Token = "0x1700011D")]
		private override Char[] System.Xml.IDtdParserAdapter.ParsingBuffer
		{
			[Address(RVA = "0x1613938", Offset = "0x1613938", Length = "0x18")]
			[Token(Token = "0x600050B")]
			private get { } //Length: 24
		}

		[Token(Token = "0x1700011E")]
		private override int System.Xml.IDtdParserAdapter.ParsingBufferLength
		{
			[Address(RVA = "0x1613950", Offset = "0x1613950", Length = "0x18")]
			[Token(Token = "0x600050C")]
			private get { } //Length: 24
		}

		[Token(Token = "0x17000127")]
		private override bool System.Xml.IDtdParserAdapterV1.Namespaces
		{
			[Address(RVA = "0x1613B7C", Offset = "0x1613B7C", Length = "0x18")]
			[Token(Token = "0x6000523")]
			private get { } //Length: 24
		}

		[Token(Token = "0x17000126")]
		private override bool System.Xml.IDtdParserAdapterV1.Normalization
		{
			[Address(RVA = "0x1613B64", Offset = "0x1613B64", Length = "0x18")]
			[Token(Token = "0x6000522")]
			private get { } //Length: 24
		}

		[Token(Token = "0x17000128")]
		private override bool System.Xml.IDtdParserAdapterV1.V1CompatibilityMode
		{
			[Address(RVA = "0x1613B94", Offset = "0x1613B94", Length = "0x18")]
			[Token(Token = "0x6000524")]
			private get { } //Length: 24
		}

		[Token(Token = "0x17000124")]
		private override bool System.Xml.IDtdParserAdapterWithValidation.DtdValidation
		{
			[Address(RVA = "0x1613B34", Offset = "0x1613B34", Length = "0x18")]
			[Token(Token = "0x6000520")]
			private get { } //Length: 24
		}

		[Token(Token = "0x17000125")]
		private override IValidationEventHandling System.Xml.IDtdParserAdapterWithValidation.ValidationEventHandling
		{
			[Address(RVA = "0x1613B4C", Offset = "0x1613B4C", Length = "0x18")]
			[Token(Token = "0x6000521")]
			private get { } //Length: 24
		}

		[Address(RVA = "0x16138B0", Offset = "0x16138B0", Length = "0x28")]
		[Token(Token = "0x6000506")]
		internal DtdParserProxy(XmlTextReaderImpl reader) { }

		[Address(RVA = "0x1613908", Offset = "0x1613908", Length = "0x18")]
		[Token(Token = "0x6000509")]
		private override Uri System.Xml.IDtdParserAdapter.get_BaseUri() { }

		[Address(RVA = "0x1613968", Offset = "0x1613968", Length = "0x18")]
		[Token(Token = "0x600050D")]
		private override int System.Xml.IDtdParserAdapter.get_CurrentPosition() { }

		[Address(RVA = "0x1613998", Offset = "0x1613998", Length = "0x18")]
		[Token(Token = "0x600050F")]
		private override int System.Xml.IDtdParserAdapter.get_EntityStackLength() { }

		[Address(RVA = "0x16139B0", Offset = "0x16139B0", Length = "0x18")]
		[Token(Token = "0x6000510")]
		private override bool System.Xml.IDtdParserAdapter.get_IsEntityEolNormalized() { }

		[Address(RVA = "0x1613920", Offset = "0x1613920", Length = "0x18")]
		[Token(Token = "0x600050A")]
		private override bool System.Xml.IDtdParserAdapter.get_IsEof() { }

		[Address(RVA = "0x16139E0", Offset = "0x16139E0", Length = "0x18")]
		[Token(Token = "0x6000512")]
		private override int System.Xml.IDtdParserAdapter.get_LineNo() { }

		[Address(RVA = "0x16139F8", Offset = "0x16139F8", Length = "0x18")]
		[Token(Token = "0x6000513")]
		private override int System.Xml.IDtdParserAdapter.get_LineStartPosition() { }

		[Address(RVA = "0x16138F0", Offset = "0x16138F0", Length = "0x18")]
		[Token(Token = "0x6000508")]
		private override IXmlNamespaceResolver System.Xml.IDtdParserAdapter.get_NamespaceResolver() { }

		[Address(RVA = "0x16138D8", Offset = "0x16138D8", Length = "0x18")]
		[Token(Token = "0x6000507")]
		private override XmlNameTable System.Xml.IDtdParserAdapter.get_NameTable() { }

		[Address(RVA = "0x1613938", Offset = "0x1613938", Length = "0x18")]
		[Token(Token = "0x600050B")]
		private override Char[] System.Xml.IDtdParserAdapter.get_ParsingBuffer() { }

		[Address(RVA = "0x1613950", Offset = "0x1613950", Length = "0x18")]
		[Token(Token = "0x600050C")]
		private override int System.Xml.IDtdParserAdapter.get_ParsingBufferLength() { }

		[Address(RVA = "0x16139C8", Offset = "0x16139C8", Length = "0x18")]
		[Token(Token = "0x6000511")]
		private override void System.Xml.IDtdParserAdapter.OnNewLine(int pos) { }

		[Address(RVA = "0x1613B1C", Offset = "0x1613B1C", Length = "0x18")]
		[Token(Token = "0x600051F")]
		private override void System.Xml.IDtdParserAdapter.OnPublicId(string publicId, LineInfo keywordLineInfo, LineInfo publicLiteralLineInfo) { }

		[Address(RVA = "0x1613B04", Offset = "0x1613B04", Length = "0x18")]
		[Token(Token = "0x600051E")]
		private override void System.Xml.IDtdParserAdapter.OnSystemId(string systemId, LineInfo keywordLineInfo, LineInfo systemLiteralLineInfo) { }

		[Address(RVA = "0x1613A74", Offset = "0x1613A74", Length = "0x18")]
		[Token(Token = "0x6000518")]
		private override void System.Xml.IDtdParserAdapter.ParseComment(StringBuilder sb) { }

		[Address(RVA = "0x1613A40", Offset = "0x1613A40", Length = "0x1C")]
		[Token(Token = "0x6000516")]
		private override int System.Xml.IDtdParserAdapter.ParseNamedCharRef(bool expand, StringBuilder internalSubsetBuilder) { }

		[Address(RVA = "0x1613A28", Offset = "0x1613A28", Length = "0x18")]
		[Token(Token = "0x6000515")]
		private override int System.Xml.IDtdParserAdapter.ParseNumericCharRef(StringBuilder internalSubsetBuilder) { }

		[Address(RVA = "0x1613A5C", Offset = "0x1613A5C", Length = "0x18")]
		[Token(Token = "0x6000517")]
		private override void System.Xml.IDtdParserAdapter.ParsePI(StringBuilder sb) { }

		[Address(RVA = "0x1613AA4", Offset = "0x1613AA4", Length = "0x18")]
		[Token(Token = "0x600051A")]
		private override bool System.Xml.IDtdParserAdapter.PopEntity(out IDtdEntityInfo oldEntity, out int newEntityId) { }

		[Address(RVA = "0x1613A8C", Offset = "0x1613A8C", Length = "0x18")]
		[Token(Token = "0x6000519")]
		private override bool System.Xml.IDtdParserAdapter.PushEntity(IDtdEntityInfo entity, out int entityId) { }

		[Address(RVA = "0x1613ABC", Offset = "0x1613ABC", Length = "0x18")]
		[Token(Token = "0x600051B")]
		private override bool System.Xml.IDtdParserAdapter.PushExternalSubset(string systemId, string publicId) { }

		[Address(RVA = "0x1613AD4", Offset = "0x1613AD4", Length = "0x18")]
		[Token(Token = "0x600051C")]
		private override void System.Xml.IDtdParserAdapter.PushInternalDtd(string baseUri, string internalDtd) { }

		[Address(RVA = "0x1613A10", Offset = "0x1613A10", Length = "0x18")]
		[Token(Token = "0x6000514")]
		private override int System.Xml.IDtdParserAdapter.ReadData() { }

		[Address(RVA = "0x1613980", Offset = "0x1613980", Length = "0x18")]
		[Token(Token = "0x600050E")]
		private override void System.Xml.IDtdParserAdapter.set_CurrentPosition(int value) { }

		[Address(RVA = "0x1613AEC", Offset = "0x1613AEC", Length = "0x18")]
		[Token(Token = "0x600051D")]
		private override void System.Xml.IDtdParserAdapter.Throw(Exception e) { }

		[Address(RVA = "0x1613B7C", Offset = "0x1613B7C", Length = "0x18")]
		[Token(Token = "0x6000523")]
		private override bool System.Xml.IDtdParserAdapterV1.get_Namespaces() { }

		[Address(RVA = "0x1613B64", Offset = "0x1613B64", Length = "0x18")]
		[Token(Token = "0x6000522")]
		private override bool System.Xml.IDtdParserAdapterV1.get_Normalization() { }

		[Address(RVA = "0x1613B94", Offset = "0x1613B94", Length = "0x18")]
		[Token(Token = "0x6000524")]
		private override bool System.Xml.IDtdParserAdapterV1.get_V1CompatibilityMode() { }

		[Address(RVA = "0x1613B34", Offset = "0x1613B34", Length = "0x18")]
		[Token(Token = "0x6000520")]
		private override bool System.Xml.IDtdParserAdapterWithValidation.get_DtdValidation() { }

		[Address(RVA = "0x1613B4C", Offset = "0x1613B4C", Length = "0x18")]
		[Token(Token = "0x6000521")]
		private override IValidationEventHandling System.Xml.IDtdParserAdapterWithValidation.get_ValidationEventHandling() { }

	}

	[Token(Token = "0x200005A")]
	private enum EntityExpandType
	{
		All = 0,
		OnlyGeneral = 1,
		OnlyCharacter = 2,
	}

	[Token(Token = "0x2000059")]
	private enum EntityType
	{
		CharacterDec = 0,
		CharacterHex = 1,
		CharacterNamed = 2,
		Expanded = 3,
		Skipped = 4,
		FakeExpanded = 5,
		Unexpanded = 6,
		ExpandedInAttribute = 7,
	}

	[Token(Token = "0x200005B")]
	private enum IncrementalReadState
	{
		Text = 0,
		StartTag = 1,
		PI = 2,
		CDATA = 3,
		Comment = 4,
		Attributes = 5,
		AttributeValue = 6,
		ReadData = 7,
		EndElement = 8,
		End = 9,
		ReadValueChunk_OnCachedValue = 10,
		ReadValueChunk_OnPartialValue = 11,
		ReadContentAsBinary_OnCachedValue = 12,
		ReadContentAsBinary_OnPartialValue = 13,
		ReadContentAsBinary_End = 14,
	}

	[Token(Token = "0x200005D")]
	private enum InitInputType
	{
		UriString = 0,
		Stream = 1,
		TextReader = 2,
		Invalid = 3,
	}

	[Token(Token = "0x200005C")]
	private class LaterInitParam
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400025F")]
		public bool useAsync; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000260")]
		public Stream inputStream; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000261")]
		public Byte[] inputBytes; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000262")]
		public int inputByteCount; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000263")]
		public Uri inputbaseUri; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000264")]
		public string inputUriStr; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000265")]
		public XmlResolver inputUriResolver; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000266")]
		public XmlParserContext inputContext; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000267")]
		public TextReader inputTextReader; //Field offset: 0x50
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000268")]
		public InitInputType initType; //Field offset: 0x58

		[Address(RVA = "0x1613728", Offset = "0x1613728", Length = "0x10")]
		[Token(Token = "0x60004F5")]
		public LaterInitParam() { }

	}

	[Token(Token = "0x2000062")]
	private class NodeData : IComparable
	{
		[Token(Token = "0x4000288")]
		private static NodeData s_None; //Field offset: 0x0
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000289")]
		internal XmlNodeType type; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400028A")]
		internal string localName; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400028B")]
		internal string prefix; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400028C")]
		internal string ns; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400028D")]
		internal string nameWPrefix; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400028E")]
		private string value; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400028F")]
		private Char[] chars; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000290")]
		private int valueStartPos; //Field offset: 0x48
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000291")]
		private int valueLength; //Field offset: 0x4C
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000292")]
		internal LineInfo lineInfo; //Field offset: 0x50
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000293")]
		internal LineInfo lineInfo2; //Field offset: 0x58
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000294")]
		internal char quoteChar; //Field offset: 0x60
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000295")]
		internal int depth; //Field offset: 0x64
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000296")]
		private bool isEmptyOrDefault; //Field offset: 0x68
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000297")]
		internal int entityId; //Field offset: 0x6C
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000298")]
		internal bool xmlContextPushed; //Field offset: 0x70
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000299")]
		internal NodeData nextAttrValueChunk; //Field offset: 0x78
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x400029A")]
		internal object schemaType; //Field offset: 0x80
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x400029B")]
		internal object typedValue; //Field offset: 0x88

		[Token(Token = "0x1700012D")]
		internal bool IsDefaultAttribute
		{
			[Address(RVA = "0x1613D24", Offset = "0x1613D24", Length = "0x24")]
			[Token(Token = "0x600052B")]
			internal get { } //Length: 36
			[Address(RVA = "0x1613D48", Offset = "0x1613D48", Length = "0x8")]
			[Token(Token = "0x600052C")]
			internal set { } //Length: 8
		}

		[Token(Token = "0x1700012C")]
		internal bool IsEmptyElement
		{
			[Address(RVA = "0x1613CF8", Offset = "0x1613CF8", Length = "0x24")]
			[Token(Token = "0x6000529")]
			internal get { } //Length: 36
			[Address(RVA = "0x1613D1C", Offset = "0x1613D1C", Length = "0x8")]
			[Token(Token = "0x600052A")]
			internal set { } //Length: 8
		}

		[Token(Token = "0x1700012A")]
		internal int LineNo
		{
			[Address(RVA = "0x1613CE8", Offset = "0x1613CE8", Length = "0x8")]
			[Token(Token = "0x6000527")]
			internal get { } //Length: 8
		}

		[Token(Token = "0x1700012B")]
		internal int LinePos
		{
			[Address(RVA = "0x1613CF0", Offset = "0x1613CF0", Length = "0x8")]
			[Token(Token = "0x6000528")]
			internal get { } //Length: 8
		}

		[Token(Token = "0x17000129")]
		internal static NodeData None
		{
			[Address(RVA = "0x1613BAC", Offset = "0x1613BAC", Length = "0xBC")]
			[Token(Token = "0x6000525")]
			internal get { } //Length: 188
		}

		[Token(Token = "0x1700012F")]
		internal string StringValue
		{
			[Address(RVA = "0x1613D60", Offset = "0x1613D60", Length = "0x2C")]
			[Token(Token = "0x600052E")]
			internal get { } //Length: 44
		}

		[Token(Token = "0x1700012E")]
		internal bool ValueBuffered
		{
			[Address(RVA = "0x1613D50", Offset = "0x1613D50", Length = "0x10")]
			[Token(Token = "0x600052D")]
			internal get { } //Length: 16
		}

		[Address(RVA = "0x1613C68", Offset = "0x1613C68", Length = "0x4C")]
		[Token(Token = "0x6000526")]
		internal NodeData() { }

		[Address(RVA = "0x1613CB4", Offset = "0x1613CB4", Length = "0x34")]
		[Token(Token = "0x6000530")]
		internal void Clear(XmlNodeType type) { }

		[Address(RVA = "0x1613DC8", Offset = "0x1613DC8", Length = "0x20")]
		[Token(Token = "0x6000531")]
		internal void ClearName() { }

		[Address(RVA = "0x1613F8C", Offset = "0x1613F8C", Length = "0x60")]
		[Token(Token = "0x600053C")]
		internal int CopyTo(int valueOffset, Char[] buffer, int offset, int length) { }

		[Address(RVA = "0x1613F10", Offset = "0x1613F10", Length = "0x7C")]
		[Token(Token = "0x600053B")]
		internal void CopyTo(int valueOffset, StringBuilder sb) { }

		[Address(RVA = "0x1614000", Offset = "0x1614000", Length = "0x8C")]
		[Token(Token = "0x600053E")]
		internal string CreateNameWPrefix(XmlNameTable nt) { }

		[Address(RVA = "0x1613D24", Offset = "0x1613D24", Length = "0x24")]
		[Token(Token = "0x600052B")]
		internal bool get_IsDefaultAttribute() { }

		[Address(RVA = "0x1613CF8", Offset = "0x1613CF8", Length = "0x24")]
		[Token(Token = "0x6000529")]
		internal bool get_IsEmptyElement() { }

		[Address(RVA = "0x1613CE8", Offset = "0x1613CE8", Length = "0x8")]
		[Token(Token = "0x6000527")]
		internal int get_LineNo() { }

		[Address(RVA = "0x1613CF0", Offset = "0x1613CF0", Length = "0x8")]
		[Token(Token = "0x6000528")]
		internal int get_LinePos() { }

		[Address(RVA = "0x1613BAC", Offset = "0x1613BAC", Length = "0xBC")]
		[Token(Token = "0x6000525")]
		internal static NodeData get_None() { }

		[Address(RVA = "0x1613D60", Offset = "0x1613D60", Length = "0x2C")]
		[Token(Token = "0x600052E")]
		internal string get_StringValue() { }

		[Address(RVA = "0x1613D50", Offset = "0x1613D50", Length = "0x10")]
		[Token(Token = "0x600052D")]
		internal bool get_ValueBuffered() { }

		[Address(RVA = "0x1613FEC", Offset = "0x1613FEC", Length = "0x14")]
		[Token(Token = "0x600053D")]
		internal string GetNameWPrefix(XmlNameTable nt) { }

		[Address(RVA = "0x1613ED8", Offset = "0x1613ED8", Length = "0x38")]
		[Token(Token = "0x600053A")]
		internal void OnBufferInvalidated() { }

		[Address(RVA = "0x1613D48", Offset = "0x1613D48", Length = "0x8")]
		[Token(Token = "0x600052C")]
		internal void set_IsDefaultAttribute(bool value) { }

		[Address(RVA = "0x1613D1C", Offset = "0x1613D1C", Length = "0x8")]
		[Token(Token = "0x600052A")]
		internal void set_IsEmptyElement(bool value) { }

		[Address(RVA = "0x1613DE8", Offset = "0x1613DE8", Length = "0xC")]
		[Token(Token = "0x6000532")]
		internal void SetLineInfo(int lineNo, int linePos) { }

		[Address(RVA = "0x1613DF4", Offset = "0x1613DF4", Length = "0xC")]
		[Token(Token = "0x6000533")]
		internal void SetLineInfo2(int lineNo, int linePos) { }

		[Address(RVA = "0x1613E8C", Offset = "0x1613E8C", Length = "0x30")]
		[Token(Token = "0x6000537")]
		internal void SetNamedNode(XmlNodeType type, string localName, string prefix, string nameWPrefix) { }

		[Address(RVA = "0x1613E5C", Offset = "0x1613E5C", Length = "0x30")]
		[Token(Token = "0x6000536")]
		internal void SetNamedNode(XmlNodeType type, string localName) { }

		[Address(RVA = "0x1613EBC", Offset = "0x1613EBC", Length = "0x10")]
		[Token(Token = "0x6000538")]
		internal void SetValue(string value) { }

		[Address(RVA = "0x1613ECC", Offset = "0x1613ECC", Length = "0xC")]
		[Token(Token = "0x6000539")]
		internal void SetValue(Char[] chars, int startPos, int len) { }

		[Address(RVA = "0x1613E30", Offset = "0x1613E30", Length = "0x2C")]
		[Token(Token = "0x6000535")]
		internal void SetValueNode(XmlNodeType type, Char[] chars, int startPos, int len) { }

		[Address(RVA = "0x1613E00", Offset = "0x1613E00", Length = "0x30")]
		[Token(Token = "0x6000534")]
		internal void SetValueNode(XmlNodeType type, string value) { }

		[Address(RVA = "0x161408C", Offset = "0x161408C", Length = "0xDC")]
		[Token(Token = "0x600053F")]
		private override int System.IComparable.CompareTo(object obj) { }

		[Address(RVA = "0x1613D8C", Offset = "0x1613D8C", Length = "0x3C")]
		[Token(Token = "0x600052F")]
		internal void TrimSpacesInValue() { }

	}

	[Token(Token = "0x2000060")]
	private class NoNamespaceManager : XmlNamespaceManager
	{

		[Token(Token = "0x17000118")]
		public virtual string DefaultNamespace
		{
			[Address(RVA = "0x1613854", Offset = "0x1613854", Length = "0x18")]
			[Token(Token = "0x60004FD")]
			 get { } //Length: 24
		}

		[Address(RVA = "0x161384C", Offset = "0x161384C", Length = "0x8")]
		[Token(Token = "0x60004FC")]
		public NoNamespaceManager() { }

		[Address(RVA = "0x1613878", Offset = "0x1613878", Length = "0x4")]
		[Token(Token = "0x6000500")]
		public virtual void AddNamespace(string prefix, string uri) { }

		[Address(RVA = "0x1613854", Offset = "0x1613854", Length = "0x18")]
		[Token(Token = "0x60004FD")]
		public virtual string get_DefaultNamespace() { }

		[Address(RVA = "0x1613880", Offset = "0x1613880", Length = "0x8")]
		[Token(Token = "0x6000502")]
		public virtual IEnumerator GetEnumerator() { }

		[Address(RVA = "0x1613888", Offset = "0x1613888", Length = "0x8")]
		[Token(Token = "0x6000503")]
		public virtual IDictionary<String, String> GetNamespacesInScope(XmlNamespaceScope scope) { }

		[Address(RVA = "0x1613890", Offset = "0x1613890", Length = "0x18")]
		[Token(Token = "0x6000504")]
		public virtual string LookupNamespace(string prefix) { }

		[Address(RVA = "0x16138A8", Offset = "0x16138A8", Length = "0x8")]
		[Token(Token = "0x6000505")]
		public virtual string LookupPrefix(string uri) { }

		[Address(RVA = "0x1613870", Offset = "0x1613870", Length = "0x8")]
		[Token(Token = "0x60004FF")]
		public virtual bool PopScope() { }

		[Address(RVA = "0x161386C", Offset = "0x161386C", Length = "0x4")]
		[Token(Token = "0x60004FE")]
		public virtual void PushScope() { }

		[Address(RVA = "0x161387C", Offset = "0x161387C", Length = "0x4")]
		[Token(Token = "0x6000501")]
		public virtual void RemoveNamespace(string prefix, string uri) { }

	}

	[Token(Token = "0x2000064")]
	public sealed class OnDefaultAttributeUseDelegate : MulticastDelegate
	{

		[Address(RVA = "0x1614564", Offset = "0x1614564", Length = "0x104")]
		[Token(Token = "0x6000544")]
		public OnDefaultAttributeUseDelegate(object object, IntPtr method) { }

		[Address(RVA = "0x1614668", Offset = "0x1614668", Length = "0x14")]
		[Token(Token = "0x6000545")]
		public override void Invoke(IDtdDefaultAttributeInfo defaultAttribute, XmlTextReaderImpl coreReader) { }

	}

	[Token(Token = "0x2000057")]
	private enum ParsingFunction
	{
		ElementContent = 0,
		NoData = 1,
		OpenUrl = 2,
		SwitchToInteractive = 3,
		SwitchToInteractiveXmlDecl = 4,
		DocumentContent = 5,
		MoveToElementContent = 6,
		PopElementContext = 7,
		PopEmptyElementContext = 8,
		ResetAttributesRootLevel = 9,
		Error = 10,
		Eof = 11,
		ReaderClosed = 12,
		EntityReference = 13,
		InIncrementalRead = 14,
		FragmentAttribute = 15,
		ReportEndEntity = 16,
		AfterResolveEntityInContent = 17,
		AfterResolveEmptyEntityInContent = 18,
		XmlDeclarationFragment = 19,
		GoToEof = 20,
		PartialTextValue = 21,
		InReadAttributeValue = 22,
		InReadValueChunk = 23,
		InReadContentAsBinary = 24,
		InReadElementContentAsBinary = 25,
	}

	[Token(Token = "0x2000058")]
	private enum ParsingMode
	{
		Full = 0,
		SkipNode = 1,
		SkipContent = 2,
	}

	[Token(Token = "0x200005E")]
	private struct ParsingState
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400026E")]
		internal Char[] chars; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400026F")]
		internal int charPos; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000270")]
		internal int charsUsed; //Field offset: 0xC
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000271")]
		internal Encoding encoding; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000272")]
		internal bool appendMode; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000273")]
		internal Stream stream; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000274")]
		internal Decoder decoder; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000275")]
		internal Byte[] bytes; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000276")]
		internal int bytePos; //Field offset: 0x38
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000277")]
		internal int bytesUsed; //Field offset: 0x3C
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000278")]
		internal TextReader textReader; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000279")]
		internal int lineNo; //Field offset: 0x48
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400027A")]
		internal int lineStartPos; //Field offset: 0x4C
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400027B")]
		internal string baseUriStr; //Field offset: 0x50
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x400027C")]
		internal Uri baseUri; //Field offset: 0x58
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400027D")]
		internal bool isEof; //Field offset: 0x60
		[FieldOffset(Offset = "0x61")]
		[Token(Token = "0x400027E")]
		internal bool isStreamEof; //Field offset: 0x61
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x400027F")]
		internal IDtdEntityInfo entity; //Field offset: 0x68
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000280")]
		internal int entityId; //Field offset: 0x70
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000281")]
		internal bool eolNormalized; //Field offset: 0x74
		[FieldOffset(Offset = "0x75")]
		[Token(Token = "0x4000282")]
		internal bool entityResolvedManually; //Field offset: 0x75

		[Token(Token = "0x17000116")]
		internal int LineNo
		{
			[Address(RVA = "0x16137BC", Offset = "0x16137BC", Length = "0x8")]
			[Token(Token = "0x60004F8")]
			internal get { } //Length: 8
		}

		[Token(Token = "0x17000117")]
		internal int LinePos
		{
			[Address(RVA = "0x16137C4", Offset = "0x16137C4", Length = "0x10")]
			[Token(Token = "0x60004F9")]
			internal get { } //Length: 16
		}

		[Address(RVA = "0x1613738", Offset = "0x1613738", Length = "0x4C")]
		[Token(Token = "0x60004F6")]
		internal void Clear() { }

		[Address(RVA = "0x1613784", Offset = "0x1613784", Length = "0x38")]
		[Token(Token = "0x60004F7")]
		internal void Close(bool closeInput) { }

		[Address(RVA = "0x16137BC", Offset = "0x16137BC", Length = "0x8")]
		[Token(Token = "0x60004F8")]
		internal int get_LineNo() { }

		[Address(RVA = "0x16137C4", Offset = "0x16137C4", Length = "0x10")]
		[Token(Token = "0x60004F9")]
		internal int get_LinePos() { }

	}

	[Token(Token = "0x200005F")]
	private class XmlContext
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000283")]
		internal XmlSpace xmlSpace; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000284")]
		internal string xmlLang; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000285")]
		internal string defaultNamespace; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000286")]
		internal XmlContext previousContext; //Field offset: 0x28

		[Address(RVA = "0x16137D4", Offset = "0x16137D4", Length = "0x38")]
		[Token(Token = "0x60004FA")]
		internal XmlContext() { }

		[Address(RVA = "0x161380C", Offset = "0x161380C", Length = "0x40")]
		[Token(Token = "0x60004FB")]
		internal XmlContext(XmlContext previousContext) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001D6")]
	private readonly bool useAsync; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001D7")]
	private LaterInitParam laterInitParam; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001D8")]
	private XmlCharType xmlCharType; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001D9")]
	private ParsingState ps; //Field offset: 0x28
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40001DA")]
	private ParsingFunction parsingFunction; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x40001DB")]
	private ParsingFunction nextParsingFunction; //Field offset: 0xA4
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40001DC")]
	private ParsingFunction nextNextParsingFunction; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40001DD")]
	private NodeData[] nodes; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40001DE")]
	private NodeData curNode; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x40001DF")]
	private int index; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC4")]
	[Token(Token = "0x40001E0")]
	private int curAttrIndex; //Field offset: 0xC4
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x40001E1")]
	private int attrCount; //Field offset: 0xC8
	[FieldOffset(Offset = "0xCC")]
	[Token(Token = "0x40001E2")]
	private int attrHashtable; //Field offset: 0xCC
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x40001E3")]
	private int attrDuplWalkCount; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD4")]
	[Token(Token = "0x40001E4")]
	private bool attrNeedNamespaceLookup; //Field offset: 0xD4
	[FieldOffset(Offset = "0xD5")]
	[Token(Token = "0x40001E5")]
	private bool fullAttrCleanup; //Field offset: 0xD5
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x40001E6")]
	private NodeData[] attrDuplSortingArray; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x40001E7")]
	private XmlNameTable nameTable; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x40001E8")]
	private bool nameTableFromSettings; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x40001E9")]
	private XmlResolver xmlResolver; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x40001EA")]
	private string url; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x40001EB")]
	private bool normalize; //Field offset: 0x100
	[FieldOffset(Offset = "0x101")]
	[Token(Token = "0x40001EC")]
	private bool supportNamespaces; //Field offset: 0x101
	[FieldOffset(Offset = "0x104")]
	[Token(Token = "0x40001ED")]
	private WhitespaceHandling whitespaceHandling; //Field offset: 0x104
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x40001EE")]
	private DtdProcessing dtdProcessing; //Field offset: 0x108
	[FieldOffset(Offset = "0x10C")]
	[Token(Token = "0x40001EF")]
	private EntityHandling entityHandling; //Field offset: 0x10C
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x40001F0")]
	private bool ignorePIs; //Field offset: 0x110
	[FieldOffset(Offset = "0x111")]
	[Token(Token = "0x40001F1")]
	private bool ignoreComments; //Field offset: 0x111
	[FieldOffset(Offset = "0x112")]
	[Token(Token = "0x40001F2")]
	private bool checkCharacters; //Field offset: 0x112
	[FieldOffset(Offset = "0x114")]
	[Token(Token = "0x40001F3")]
	private int lineNumberOffset; //Field offset: 0x114
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x40001F4")]
	private int linePositionOffset; //Field offset: 0x118
	[FieldOffset(Offset = "0x11C")]
	[Token(Token = "0x40001F5")]
	private bool closeInput; //Field offset: 0x11C
	[FieldOffset(Offset = "0x120")]
	[Token(Token = "0x40001F6")]
	private long maxCharactersInDocument; //Field offset: 0x120
	[FieldOffset(Offset = "0x128")]
	[Token(Token = "0x40001F7")]
	private long maxCharactersFromEntities; //Field offset: 0x128
	[FieldOffset(Offset = "0x130")]
	[Token(Token = "0x40001F8")]
	private bool v1Compat; //Field offset: 0x130
	[FieldOffset(Offset = "0x138")]
	[Token(Token = "0x40001F9")]
	private XmlNamespaceManager namespaceManager; //Field offset: 0x138
	[FieldOffset(Offset = "0x140")]
	[Token(Token = "0x40001FA")]
	private string lastPrefix; //Field offset: 0x140
	[FieldOffset(Offset = "0x148")]
	[Token(Token = "0x40001FB")]
	private XmlContext xmlContext; //Field offset: 0x148
	[FieldOffset(Offset = "0x150")]
	[Token(Token = "0x40001FC")]
	private ParsingState[] parsingStatesStack; //Field offset: 0x150
	[FieldOffset(Offset = "0x158")]
	[Token(Token = "0x40001FD")]
	private int parsingStatesStackTop; //Field offset: 0x158
	[FieldOffset(Offset = "0x160")]
	[Token(Token = "0x40001FE")]
	private string reportedBaseUri; //Field offset: 0x160
	[FieldOffset(Offset = "0x168")]
	[Token(Token = "0x40001FF")]
	private Encoding reportedEncoding; //Field offset: 0x168
	[FieldOffset(Offset = "0x170")]
	[Token(Token = "0x4000200")]
	private IDtdInfo dtdInfo; //Field offset: 0x170
	[FieldOffset(Offset = "0x178")]
	[Token(Token = "0x4000201")]
	private XmlNodeType fragmentType; //Field offset: 0x178
	[FieldOffset(Offset = "0x180")]
	[Token(Token = "0x4000202")]
	private XmlParserContext fragmentParserContext; //Field offset: 0x180
	[FieldOffset(Offset = "0x188")]
	[Token(Token = "0x4000203")]
	private bool fragment; //Field offset: 0x188
	[FieldOffset(Offset = "0x190")]
	[Token(Token = "0x4000204")]
	private IncrementalReadDecoder incReadDecoder; //Field offset: 0x190
	[FieldOffset(Offset = "0x198")]
	[Token(Token = "0x4000205")]
	private IncrementalReadState incReadState; //Field offset: 0x198
	[FieldOffset(Offset = "0x19C")]
	[Token(Token = "0x4000206")]
	private LineInfo incReadLineInfo; //Field offset: 0x19C
	[FieldOffset(Offset = "0x1A4")]
	[Token(Token = "0x4000207")]
	private int incReadDepth; //Field offset: 0x1A4
	[FieldOffset(Offset = "0x1A8")]
	[Token(Token = "0x4000208")]
	private int incReadLeftStartPos; //Field offset: 0x1A8
	[FieldOffset(Offset = "0x1AC")]
	[Token(Token = "0x4000209")]
	private int incReadLeftEndPos; //Field offset: 0x1AC
	[FieldOffset(Offset = "0x1B0")]
	[Token(Token = "0x400020A")]
	private int attributeValueBaseEntityId; //Field offset: 0x1B0
	[FieldOffset(Offset = "0x1B4")]
	[Token(Token = "0x400020B")]
	private bool emptyEntityInAttributeResolved; //Field offset: 0x1B4
	[FieldOffset(Offset = "0x1B8")]
	[Token(Token = "0x400020C")]
	private IValidationEventHandling validationEventHandling; //Field offset: 0x1B8
	[FieldOffset(Offset = "0x1C0")]
	[Token(Token = "0x400020D")]
	private OnDefaultAttributeUseDelegate onDefaultAttributeUse; //Field offset: 0x1C0
	[FieldOffset(Offset = "0x1C8")]
	[Token(Token = "0x400020E")]
	private bool validatingReaderCompatFlag; //Field offset: 0x1C8
	[FieldOffset(Offset = "0x1C9")]
	[Token(Token = "0x400020F")]
	private bool addDefaultAttributesAndNormalize; //Field offset: 0x1C9
	[FieldOffset(Offset = "0x1D0")]
	[Token(Token = "0x4000210")]
	private StringBuilder stringBuilder; //Field offset: 0x1D0
	[FieldOffset(Offset = "0x1D8")]
	[Token(Token = "0x4000211")]
	private bool rootElementParsed; //Field offset: 0x1D8
	[FieldOffset(Offset = "0x1D9")]
	[Token(Token = "0x4000212")]
	private bool standalone; //Field offset: 0x1D9
	[FieldOffset(Offset = "0x1DC")]
	[Token(Token = "0x4000213")]
	private int nextEntityId; //Field offset: 0x1DC
	[FieldOffset(Offset = "0x1E0")]
	[Token(Token = "0x4000214")]
	private ParsingMode parsingMode; //Field offset: 0x1E0
	[FieldOffset(Offset = "0x1E4")]
	[Token(Token = "0x4000215")]
	private ReadState readState; //Field offset: 0x1E4
	[FieldOffset(Offset = "0x1E8")]
	[Token(Token = "0x4000216")]
	private IDtdEntityInfo lastEntity; //Field offset: 0x1E8
	[FieldOffset(Offset = "0x1F0")]
	[Token(Token = "0x4000217")]
	private bool afterResetState; //Field offset: 0x1F0
	[FieldOffset(Offset = "0x1F4")]
	[Token(Token = "0x4000218")]
	private int documentStartBytePos; //Field offset: 0x1F4
	[FieldOffset(Offset = "0x1F8")]
	[Token(Token = "0x4000219")]
	private int readValueOffset; //Field offset: 0x1F8
	[FieldOffset(Offset = "0x200")]
	[Token(Token = "0x400021A")]
	private long charactersInDocument; //Field offset: 0x200
	[FieldOffset(Offset = "0x208")]
	[Token(Token = "0x400021B")]
	private long charactersFromEntities; //Field offset: 0x208
	[FieldOffset(Offset = "0x210")]
	[Token(Token = "0x400021C")]
	private Dictionary<IDtdEntityInfo, IDtdEntityInfo> currentEntities; //Field offset: 0x210
	[FieldOffset(Offset = "0x218")]
	[Token(Token = "0x400021D")]
	private bool disableUndeclaredEntityCheck; //Field offset: 0x218
	[FieldOffset(Offset = "0x220")]
	[Token(Token = "0x400021E")]
	private XmlReader outerReader; //Field offset: 0x220
	[FieldOffset(Offset = "0x228")]
	[Token(Token = "0x400021F")]
	private bool xmlResolverIsSet; //Field offset: 0x228
	[FieldOffset(Offset = "0x230")]
	[Token(Token = "0x4000220")]
	private string Xml; //Field offset: 0x230
	[FieldOffset(Offset = "0x238")]
	[Token(Token = "0x4000221")]
	private string XmlNs; //Field offset: 0x238
	[FieldOffset(Offset = "0x240")]
	[Token(Token = "0x4000222")]
	private Task<Tuple`4<Int32, Int32, Int32, Boolean>> parseText_dummyTask; //Field offset: 0x240

	[Token(Token = "0x170000EC")]
	public virtual int AttributeCount
	{
		[Address(RVA = "0x154D940", Offset = "0x154D940", Length = "0x8")]
		[Token(Token = "0x6000408")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000E2")]
	public virtual string BaseURI
	{
		[Address(RVA = "0x154D884", Offset = "0x154D884", Length = "0x8")]
		[Token(Token = "0x60003FE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000EE")]
	public virtual bool CanReadValueChunk
	{
		[Address(RVA = "0x1551254", Offset = "0x1551254", Length = "0x8")]
		[Token(Token = "0x600041B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000EB")]
	public virtual bool CanResolveEntity
	{
		[Address(RVA = "0x154D938", Offset = "0x154D938", Length = "0x8")]
		[Token(Token = "0x6000407")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000E1")]
	public virtual int Depth
	{
		[Address(RVA = "0x154D86C", Offset = "0x154D86C", Length = "0x18")]
		[Token(Token = "0x60003FD")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000115")]
	internal bool DisableUndeclaredEntityCheck
	{
		[Address(RVA = "0x155DE48", Offset = "0x155DE48", Length = "0x8")]
		[Token(Token = "0x60004EE")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700010B")]
	internal virtual IDtdInfo DtdInfo
	{
		[Address(RVA = "0x155D728", Offset = "0x155D728", Length = "0x8")]
		[Token(Token = "0x60004DD")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170000FD")]
	internal Uri DtdParserProxy_BaseUri
	{
		[Address(RVA = "0x155225C", Offset = "0x155225C", Length = "0xA4")]
		[Token(Token = "0x6000433")]
		internal get { } //Length: 164
	}

	[Token(Token = "0x17000101")]
	internal int DtdParserProxy_CurrentPosition
	{
		[Address(RVA = "0x1552318", Offset = "0x1552318", Length = "0x8")]
		[Token(Token = "0x6000437")]
		internal get { } //Length: 8
		[Address(RVA = "0x1552320", Offset = "0x1552320", Length = "0x8")]
		[Token(Token = "0x6000438")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170000F9")]
	internal bool DtdParserProxy_DtdValidation
	{
		[Address(RVA = "0x1552224", Offset = "0x1552224", Length = "0x10")]
		[Token(Token = "0x600042F")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x17000102")]
	internal int DtdParserProxy_EntityStackLength
	{
		[Address(RVA = "0x1552328", Offset = "0x1552328", Length = "0xC")]
		[Token(Token = "0x6000439")]
		internal get { } //Length: 12
	}

	[Token(Token = "0x17000103")]
	internal bool DtdParserProxy_IsEntityEolNormalized
	{
		[Address(RVA = "0x1552334", Offset = "0x1552334", Length = "0x8")]
		[Token(Token = "0x600043A")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170000FE")]
	internal bool DtdParserProxy_IsEof
	{
		[Address(RVA = "0x1552300", Offset = "0x1552300", Length = "0x8")]
		[Token(Token = "0x6000434")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000105")]
	internal int DtdParserProxy_LineNo
	{
		[Address(RVA = "0x155236C", Offset = "0x155236C", Length = "0x8")]
		[Token(Token = "0x600043D")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000106")]
	internal int DtdParserProxy_LineStartPosition
	{
		[Address(RVA = "0x1552374", Offset = "0x1552374", Length = "0x8")]
		[Token(Token = "0x600043E")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170000F8")]
	internal IXmlNamespaceResolver DtdParserProxy_NamespaceResolver
	{
		[Address(RVA = "0x155221C", Offset = "0x155221C", Length = "0x8")]
		[Token(Token = "0x600042E")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170000FB")]
	internal bool DtdParserProxy_Namespaces
	{
		[Address(RVA = "0x155224C", Offset = "0x155224C", Length = "0x8")]
		[Token(Token = "0x6000431")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170000F7")]
	internal XmlNameTable DtdParserProxy_NameTable
	{
		[Address(RVA = "0x1552214", Offset = "0x1552214", Length = "0x8")]
		[Token(Token = "0x600042D")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170000FA")]
	internal bool DtdParserProxy_Normalization
	{
		[Address(RVA = "0x1552244", Offset = "0x1552244", Length = "0x8")]
		[Token(Token = "0x6000430")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170000FF")]
	internal Char[] DtdParserProxy_ParsingBuffer
	{
		[Address(RVA = "0x1552308", Offset = "0x1552308", Length = "0x8")]
		[Token(Token = "0x6000435")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000100")]
	internal int DtdParserProxy_ParsingBufferLength
	{
		[Address(RVA = "0x1552310", Offset = "0x1552310", Length = "0x8")]
		[Token(Token = "0x6000436")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170000FC")]
	internal bool DtdParserProxy_V1CompatibilityMode
	{
		[Address(RVA = "0x1552254", Offset = "0x1552254", Length = "0x8")]
		[Token(Token = "0x6000432")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000104")]
	internal IValidationEventHandling DtdParserProxy_ValidationEventHandling
	{
		[Address(RVA = "0x155233C", Offset = "0x155233C", Length = "0x8")]
		[Token(Token = "0x600043B")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000109")]
	private bool DtdValidation
	{
		[Address(RVA = "0x1552234", Offset = "0x1552234", Length = "0x10")]
		[Token(Token = "0x6000462")]
		private get { } //Length: 16
	}

	[Token(Token = "0x170000F4")]
	internal EntityHandling EntityHandling
	{
		[Address(RVA = "0x1552130", Offset = "0x1552130", Length = "0x7C")]
		[Token(Token = "0x600042A")]
		internal set { } //Length: 124
	}

	[Token(Token = "0x170000E9")]
	public virtual bool EOF
	{
		[Address(RVA = "0x154D920", Offset = "0x154D920", Length = "0x10")]
		[Token(Token = "0x6000405")]
		 get { } //Length: 16
	}

	[Token(Token = "0x1700010F")]
	internal XmlNodeType FragmentType
	{
		[Address(RVA = "0x155D94C", Offset = "0x155D94C", Length = "0x8")]
		[Token(Token = "0x60004E2")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000108")]
	private bool InAttributeValueIterator
	{
		[Address(RVA = "0x154DE18", Offset = "0x154DE18", Length = "0x24")]
		[Token(Token = "0x6000460")]
		private get { } //Length: 36
	}

	[Token(Token = "0x1700010A")]
	private bool InEntity
	{
		[Address(RVA = "0x15558D0", Offset = "0x15558D0", Length = "0x10")]
		[Token(Token = "0x6000497")]
		private get { } //Length: 16
	}

	[Token(Token = "0x17000110")]
	internal object InternalSchemaType
	{
		[Address(RVA = "0x155D9AC", Offset = "0x155D9AC", Length = "0x18")]
		[Token(Token = "0x60004E5")]
		internal set { } //Length: 24
	}

	[Token(Token = "0x17000111")]
	internal object InternalTypedValue
	{
		[Address(RVA = "0x155D9C4", Offset = "0x155D9C4", Length = "0x18")]
		[Token(Token = "0x60004E6")]
		internal get { } //Length: 24
		[Address(RVA = "0x155D9DC", Offset = "0x155D9DC", Length = "0x18")]
		[Token(Token = "0x60004E7")]
		internal set { } //Length: 24
	}

	[Token(Token = "0x170000E4")]
	public virtual bool IsDefault
	{
		[Address(RVA = "0x154D8A4", Offset = "0x154D8A4", Length = "0x18")]
		[Token(Token = "0x6000400")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170000E3")]
	public virtual bool IsEmptyElement
	{
		[Address(RVA = "0x154D88C", Offset = "0x154D88C", Length = "0x18")]
		[Token(Token = "0x60003FF")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000107")]
	private bool IsResolverNull
	{
		[Address(RVA = "0x155301C", Offset = "0x155301C", Length = "0x40")]
		[Token(Token = "0x6000444")]
		private get { } //Length: 64
	}

	[Token(Token = "0x170000F5")]
	internal bool IsResolverSet
	{
		[Address(RVA = "0x15521AC", Offset = "0x15521AC", Length = "0x8")]
		[Token(Token = "0x600042B")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170000EF")]
	public override int LineNumber
	{
		[Address(RVA = "0x1551CB0", Offset = "0x1551CB0", Length = "0x18")]
		[Token(Token = "0x600041E")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170000F0")]
	public override int LinePosition
	{
		[Address(RVA = "0x1551CC8", Offset = "0x1551CC8", Length = "0x18")]
		[Token(Token = "0x600041F")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170000DD")]
	public virtual string LocalName
	{
		[Address(RVA = "0x154D618", Offset = "0x154D618", Length = "0x18")]
		[Token(Token = "0x60003F9")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170000DC")]
	public virtual string Name
	{
		[Address(RVA = "0x154D5F8", Offset = "0x154D5F8", Length = "0x20")]
		[Token(Token = "0x60003F8")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000113")]
	internal virtual XmlNamespaceManager NamespaceManager
	{
		[Address(RVA = "0x155D9FC", Offset = "0x155D9FC", Length = "0x8")]
		[Token(Token = "0x60004E9")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170000F1")]
	internal bool Namespaces
	{
		[Address(RVA = "0x1551D70", Offset = "0x1551D70", Length = "0x8")]
		[Token(Token = "0x6000425")]
		internal get { } //Length: 8
		[Address(RVA = "0x1551D78", Offset = "0x1551D78", Length = "0x1CC")]
		[Token(Token = "0x6000426")]
		internal set { } //Length: 460
	}

	[Token(Token = "0x170000DE")]
	public virtual string NamespaceURI
	{
		[Address(RVA = "0x154D630", Offset = "0x154D630", Length = "0x18")]
		[Token(Token = "0x60003FA")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170000EA")]
	public virtual XmlNameTable NameTable
	{
		[Address(RVA = "0x154D930", Offset = "0x154D930", Length = "0x8")]
		[Token(Token = "0x6000406")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000DB")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x154D5E0", Offset = "0x154D5E0", Length = "0x18")]
		[Token(Token = "0x60003F7")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170000F2")]
	internal bool Normalization
	{
		[Address(RVA = "0x1551F44", Offset = "0x1551F44", Length = "0x8")]
		[Token(Token = "0x6000427")]
		internal get { } //Length: 8
		[Address(RVA = "0x1551F4C", Offset = "0x1551F4C", Length = "0x11C")]
		[Token(Token = "0x6000428")]
		internal set { } //Length: 284
	}

	[Token(Token = "0x1700010D")]
	internal OnDefaultAttributeUseDelegate OnDefaultAttributeUse
	{
		[Address(RVA = "0x155D86C", Offset = "0x155D86C", Length = "0x8")]
		[Token(Token = "0x60004E0")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170000ED")]
	internal XmlReader OuterReader
	{
		[Address(RVA = "0x1551180", Offset = "0x1551180", Length = "0x8")]
		[Token(Token = "0x6000418")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170000DF")]
	public virtual string Prefix
	{
		[Address(RVA = "0x154D648", Offset = "0x154D648", Length = "0x18")]
		[Token(Token = "0x60003FB")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170000E5")]
	public virtual char QuoteChar
	{
		[Address(RVA = "0x154D8BC", Offset = "0x154D8BC", Length = "0x2C")]
		[Token(Token = "0x6000401")]
		 get { } //Length: 44
	}

	[Token(Token = "0x170000E8")]
	public virtual ReadState ReadState
	{
		[Address(RVA = "0x154D918", Offset = "0x154D918", Length = "0x8")]
		[Token(Token = "0x6000404")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000DA")]
	public virtual XmlReaderSettings Settings
	{
		[Address(RVA = "0x154D46C", Offset = "0x154D46C", Length = "0x174")]
		[Token(Token = "0x60003F6")]
		 get { } //Length: 372
	}

	[Token(Token = "0x17000112")]
	internal bool StandAlone
	{
		[Address(RVA = "0x155D9F4", Offset = "0x155D9F4", Length = "0x8")]
		[Token(Token = "0x60004E8")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000114")]
	internal bool V1Compat
	{
		[Address(RVA = "0x155DA04", Offset = "0x155DA04", Length = "0x8")]
		[Token(Token = "0x60004EA")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700010C")]
	internal IValidationEventHandling ValidationEventHandling
	{
		[Address(RVA = "0x155D864", Offset = "0x155D864", Length = "0x8")]
		[Token(Token = "0x60004DF")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170000E0")]
	public virtual string Value
	{
		[Address(RVA = "0x154D660", Offset = "0x154D660", Length = "0x48")]
		[Token(Token = "0x60003FC")]
		 get { } //Length: 72
	}

	[Token(Token = "0x170000F3")]
	internal WhitespaceHandling WhitespaceHandling
	{
		[Address(RVA = "0x1552068", Offset = "0x1552068", Length = "0xC8")]
		[Token(Token = "0x6000429")]
		internal set { } //Length: 200
	}

	[Token(Token = "0x170000E7")]
	public virtual string XmlLang
	{
		[Address(RVA = "0x154D900", Offset = "0x154D900", Length = "0x18")]
		[Token(Token = "0x6000403")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170000F6")]
	internal XmlResolver XmlResolver
	{
		[Address(RVA = "0x15521B4", Offset = "0x15521B4", Length = "0x60")]
		[Token(Token = "0x600042C")]
		internal set { } //Length: 96
	}

	[Token(Token = "0x170000E6")]
	public virtual XmlSpace XmlSpace
	{
		[Address(RVA = "0x154D8E8", Offset = "0x154D8E8", Length = "0x18")]
		[Token(Token = "0x6000402")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700010E")]
	internal bool XmlValidatingReaderCompatibilityMode
	{
		[Address(RVA = "0x155D874", Offset = "0x155D874", Length = "0xD8")]
		[Token(Token = "0x60004E1")]
		internal set { } //Length: 216
	}

	[Address(RVA = "0x154B7AC", Offset = "0x154B7AC", Length = "0x378")]
	[Token(Token = "0x60003E7")]
	internal XmlTextReaderImpl(XmlNameTable nt) { }

	[Address(RVA = "0x154D400", Offset = "0x154D400", Length = "0x6C")]
	[Token(Token = "0x60003F5")]
	internal XmlTextReaderImpl(string xmlFragment, XmlParserContext context, XmlReaderSettings settings) { }

	[Address(RVA = "0x154CFB8", Offset = "0x154CFB8", Length = "0x17C")]
	[Token(Token = "0x60003F1")]
	internal XmlTextReaderImpl(Stream stream, Byte[] bytes, int byteCount, XmlReaderSettings settings, Uri baseUri, string baseUriStr, XmlParserContext context, bool closeInput) { }

	[Address(RVA = "0x154C874", Offset = "0x154C874", Length = "0x148")]
	[Token(Token = "0x60003EF")]
	internal XmlTextReaderImpl(string xmlFragment, XmlParserContext context) { }

	[Address(RVA = "0x154C4C8", Offset = "0x154C4C8", Length = "0xF8")]
	[Token(Token = "0x60003EE")]
	internal XmlTextReaderImpl(string xmlFragment, XmlNodeType fragType, XmlParserContext context) { }

	[Address(RVA = "0x154C3DC", Offset = "0x154C3DC", Length = "0xBC")]
	[Token(Token = "0x60003ED")]
	internal XmlTextReaderImpl(string url, TextReader input, XmlNameTable nt) { }

	[Address(RVA = "0x154D2B4", Offset = "0x154D2B4", Length = "0xE8")]
	[Token(Token = "0x60003F3")]
	internal XmlTextReaderImpl(TextReader input, XmlReaderSettings settings, string baseUriStr, XmlParserContext context) { }

	[Address(RVA = "0x154C358", Offset = "0x154C358", Length = "0x84")]
	[Token(Token = "0x60003EB")]
	internal XmlTextReaderImpl(TextReader input) { }

	[Address(RVA = "0x154C234", Offset = "0x154C234", Length = "0xDC")]
	[Token(Token = "0x60003EA")]
	internal XmlTextReaderImpl(string url, Stream input, XmlNameTable nt) { }

	[Address(RVA = "0x154C1B0", Offset = "0x154C1B0", Length = "0x84")]
	[Token(Token = "0x60003E9")]
	internal XmlTextReaderImpl(Stream input) { }

	[Address(RVA = "0x154BB24", Offset = "0x154BB24", Length = "0x468")]
	[Token(Token = "0x60003E8")]
	private XmlTextReaderImpl(XmlResolver resolver, XmlReaderSettings settings, XmlParserContext context) { }

	[Address(RVA = "0x154C498", Offset = "0x154C498", Length = "0x24")]
	[Token(Token = "0x60003EC")]
	internal XmlTextReaderImpl(TextReader input, XmlNameTable nt) { }

	[Address(RVA = "0x155C658", Offset = "0x155C658", Length = "0x120")]
	[Token(Token = "0x60004B6")]
	private NodeData AddAttribute(string localName, string prefix, string nameWPrefix) { }

	[Address(RVA = "0x1558D08", Offset = "0x1558D08", Length = "0x198")]
	[Token(Token = "0x60004B5")]
	private NodeData AddAttribute(int endNamePos, int colonPos) { }

	[Address(RVA = "0x155A25C", Offset = "0x155A25C", Length = "0x2C")]
	[Token(Token = "0x600048A")]
	private void AddAttributeChunkToList(NodeData attr, NodeData chunk, ref NodeData lastChunk) { }

	[Address(RVA = "0x1554368", Offset = "0x1554368", Length = "0x7C")]
	[Token(Token = "0x60004B4")]
	private NodeData AddAttributeNoChecks(string name, int attrDepth) { }

	[Address(RVA = "0x15583C4", Offset = "0x15583C4", Length = "0x66C")]
	[Token(Token = "0x60004EB")]
	private bool AddDefaultAttributeDtd(IDtdDefaultAttributeInfo defAttrInfo, bool definedInDtd, NodeData[] nameSortedNodeData) { }

	[Address(RVA = "0x155DA0C", Offset = "0x155DA0C", Length = "0x244")]
	[Token(Token = "0x60004ED")]
	private NodeData AddDefaultAttributeInternal(string localName, string ns, string prefix, string value, int lineNo, int linePos, int valueLineNo, int valueLinePos, bool isXmlAttribute) { }

	[Address(RVA = "0x155DC50", Offset = "0x155DC50", Length = "0x1F8")]
	[Token(Token = "0x60004EC")]
	internal bool AddDefaultAttributeNonDtd(SchemaAttDef attrDef) { }

	[Address(RVA = "0x155799C", Offset = "0x155799C", Length = "0x9E4")]
	[Token(Token = "0x600047F")]
	private void AddDefaultAttributesAndNormalize() { }

	[Address(RVA = "0x155A05C", Offset = "0x155A05C", Length = "0x200")]
	[Token(Token = "0x60004BB")]
	private void AddNamespace(string prefix, string uri, NodeData attr) { }

	[Address(RVA = "0x154FB38", Offset = "0x154FB38", Length = "0x44")]
	[Token(Token = "0x60004B2")]
	private NodeData AddNode(int nodeIndex, int nodeDepth) { }

	[Address(RVA = "0x155C50C", Offset = "0x155C50C", Length = "0x14C")]
	[Token(Token = "0x60004B3")]
	private NodeData AllocNode(int nodeIndex, int nodeDepth) { }

	[Address(RVA = "0x1559BCC", Offset = "0x1559BCC", Length = "0x370")]
	[Token(Token = "0x6000485")]
	private void AttributeDuplCheck() { }

	[Address(RVA = "0x1558A30", Offset = "0x1558A30", Length = "0xB4")]
	[Token(Token = "0x6000484")]
	private void AttributeNamespaceLookup() { }

	[Address(RVA = "0x1555944", Offset = "0x1555944", Length = "0x8")]
	[Token(Token = "0x60004F4")]
	internal static void BlockCopy(Byte[] src, int srcOffset, Byte[] dst, int dstOffset, int count) { }

	[Address(RVA = "0x1551C94", Offset = "0x1551C94", Length = "0x14")]
	[Token(Token = "0x60004F3")]
	internal static void BlockCopyChars(Char[] src, int srcOffset, Char[] dst, int dstOffset, int count) { }

	[Address(RVA = "0x155D954", Offset = "0x155D954", Length = "0x18")]
	[Token(Token = "0x60004E3")]
	internal void ChangeCurrentNodeType(XmlNodeType newNodeType) { }

	[Address(RVA = "0x1555598", Offset = "0x1555598", Length = "0x338")]
	[Token(Token = "0x6000472")]
	private Encoding CheckEncoding(string newEncodingName) { }

	[Address(RVA = "0x155017C", Offset = "0x155017C", Length = "0x94")]
	[Token(Token = "0x6000478")]
	internal void Close(bool closeInput) { }

	[Address(RVA = "0x1550174", Offset = "0x1550174", Length = "0x8")]
	[Token(Token = "0x6000413")]
	public virtual void Close() { }

	[Address(RVA = "0x1554CBC", Offset = "0x1554CBC", Length = "0x218")]
	[Token(Token = "0x600046F")]
	private Encoding DetectEncoding() { }

	[Address(RVA = "0x1552344", Offset = "0x1552344", Length = "0x14")]
	[Token(Token = "0x600043C")]
	internal void DtdParserProxy_OnNewLine(int pos) { }

	[Address(RVA = "0x15543E4", Offset = "0x15543E4", Length = "0x8C")]
	[Token(Token = "0x600044C")]
	internal void DtdParserProxy_OnPublicId(string publicId, LineInfo keywordLineInfo, LineInfo publicLiteralLineInfo) { }

	[Address(RVA = "0x15542DC", Offset = "0x15542DC", Length = "0x8C")]
	[Token(Token = "0x600044B")]
	internal void DtdParserProxy_OnSystemId(string systemId, LineInfo keywordLineInfo, LineInfo systemLiteralLineInfo) { }

	[Address(RVA = "0x1552C98", Offset = "0x1552C98", Length = "0x184")]
	[Token(Token = "0x6000443")]
	internal void DtdParserProxy_ParseComment(StringBuilder sb) { }

	[Address(RVA = "0x1552888", Offset = "0x1552888", Length = "0x4")]
	[Token(Token = "0x6000441")]
	internal int DtdParserProxy_ParseNamedCharRef(bool expand, StringBuilder internalSubsetBuilder) { }

	[Address(RVA = "0x15527A8", Offset = "0x15527A8", Length = "0x20")]
	[Token(Token = "0x6000440")]
	internal int DtdParserProxy_ParseNumericCharRef(StringBuilder internalSubsetBuilder) { }

	[Address(RVA = "0x15528F0", Offset = "0x15528F0", Length = "0x44")]
	[Token(Token = "0x6000442")]
	internal void DtdParserProxy_ParsePI(StringBuilder sb) { }

	[Address(RVA = "0x1553868", Offset = "0x1553868", Length = "0x50")]
	[Token(Token = "0x6000447")]
	internal bool DtdParserProxy_PopEntity(out IDtdEntityInfo oldEntity, out int newEntityId) { }

	[Address(RVA = "0x15530BC", Offset = "0x15530BC", Length = "0x10C")]
	[Token(Token = "0x6000446")]
	internal bool DtdParserProxy_PushEntity(IDtdEntityInfo entity, out int entityId) { }

	[Address(RVA = "0x1553904", Offset = "0x1553904", Length = "0x128")]
	[Token(Token = "0x6000448")]
	internal bool DtdParserProxy_PushExternalSubset(string systemId, string publicId) { }

	[Address(RVA = "0x1553FD0", Offset = "0x1553FD0", Length = "0x64")]
	[Token(Token = "0x6000449")]
	internal void DtdParserProxy_PushInternalDtd(string baseUri, string internalDtd) { }

	[Address(RVA = "0x155237C", Offset = "0x155237C", Length = "0x4")]
	[Token(Token = "0x600043F")]
	internal int DtdParserProxy_ReadData() { }

	[Address(RVA = "0x155424C", Offset = "0x155424C", Length = "0x8")]
	[Token(Token = "0x600044A")]
	internal void DtdParserProxy_Throw(Exception e) { }

	[Address(RVA = "0x1553D64", Offset = "0x1553D64", Length = "0x26C")]
	[Token(Token = "0x60004A7")]
	private int EatWhitespaces(StringBuilder sb) { }

	[Address(RVA = "0x1558380", Offset = "0x1558380", Length = "0x44")]
	[Token(Token = "0x6000483")]
	private void ElementNamespaceLookup() { }

	[Address(RVA = "0x154DE3C", Offset = "0x154DE3C", Length = "0xA0")]
	[Token(Token = "0x6000461")]
	private void FinishAttributeValueIterator() { }

	[Address(RVA = "0x154FD68", Offset = "0x154FD68", Length = "0x64")]
	[Token(Token = "0x60004CC")]
	private void FinishIncrementalRead() { }

	[Address(RVA = "0x154E134", Offset = "0x154E134", Length = "0x38")]
	[Token(Token = "0x6000411")]
	private void FinishInit() { }

	[Address(RVA = "0x154D234", Offset = "0x154D234", Length = "0x80")]
	[Token(Token = "0x60003F2")]
	private void FinishInitStream() { }

	[Address(RVA = "0x154D39C", Offset = "0x154D39C", Length = "0x64")]
	[Token(Token = "0x60003F4")]
	private void FinishInitTextReader() { }

	[Address(RVA = "0x154C9BC", Offset = "0x154C9BC", Length = "0x318")]
	[Token(Token = "0x60003F0")]
	private void FinishInitUriString() { }

	[Address(RVA = "0x154D77C", Offset = "0x154D77C", Length = "0xF0")]
	[Token(Token = "0x600048E")]
	private void FinishOtherValueIterator() { }

	[Address(RVA = "0x154D6A8", Offset = "0x154D6A8", Length = "0xD4")]
	[Token(Token = "0x600048D")]
	private void FinishPartialValue() { }

	[Address(RVA = "0x1550068", Offset = "0x1550068", Length = "0x50")]
	[Token(Token = "0x6000491")]
	private void FinishReadContentAsBinary() { }

	[Address(RVA = "0x15500B8", Offset = "0x15500B8", Length = "0xBC")]
	[Token(Token = "0x6000492")]
	private void FinishReadElementContentAsBinary() { }

	[Address(RVA = "0x1550048", Offset = "0x1550048", Length = "0x20")]
	[Token(Token = "0x6000490")]
	private void FinishReadValueChunk() { }

	[Address(RVA = "0x155C7A4", Offset = "0x155C7A4", Length = "0x6C")]
	[Token(Token = "0x60004BD")]
	private void FullAttributeCleanup() { }

	[Address(RVA = "0x154D940", Offset = "0x154D940", Length = "0x8")]
	[Token(Token = "0x6000408")]
	public virtual int get_AttributeCount() { }

	[Address(RVA = "0x154D884", Offset = "0x154D884", Length = "0x8")]
	[Token(Token = "0x60003FE")]
	public virtual string get_BaseURI() { }

	[Address(RVA = "0x1551254", Offset = "0x1551254", Length = "0x8")]
	[Token(Token = "0x600041B")]
	public virtual bool get_CanReadValueChunk() { }

	[Address(RVA = "0x154D938", Offset = "0x154D938", Length = "0x8")]
	[Token(Token = "0x6000407")]
	public virtual bool get_CanResolveEntity() { }

	[Address(RVA = "0x154D86C", Offset = "0x154D86C", Length = "0x18")]
	[Token(Token = "0x60003FD")]
	public virtual int get_Depth() { }

	[Address(RVA = "0x155D728", Offset = "0x155D728", Length = "0x8")]
	[Token(Token = "0x60004DD")]
	internal virtual IDtdInfo get_DtdInfo() { }

	[Address(RVA = "0x155225C", Offset = "0x155225C", Length = "0xA4")]
	[Token(Token = "0x6000433")]
	internal Uri get_DtdParserProxy_BaseUri() { }

	[Address(RVA = "0x1552318", Offset = "0x1552318", Length = "0x8")]
	[Token(Token = "0x6000437")]
	internal int get_DtdParserProxy_CurrentPosition() { }

	[Address(RVA = "0x1552224", Offset = "0x1552224", Length = "0x10")]
	[Token(Token = "0x600042F")]
	internal bool get_DtdParserProxy_DtdValidation() { }

	[Address(RVA = "0x1552328", Offset = "0x1552328", Length = "0xC")]
	[Token(Token = "0x6000439")]
	internal int get_DtdParserProxy_EntityStackLength() { }

	[Address(RVA = "0x1552334", Offset = "0x1552334", Length = "0x8")]
	[Token(Token = "0x600043A")]
	internal bool get_DtdParserProxy_IsEntityEolNormalized() { }

	[Address(RVA = "0x1552300", Offset = "0x1552300", Length = "0x8")]
	[Token(Token = "0x6000434")]
	internal bool get_DtdParserProxy_IsEof() { }

	[Address(RVA = "0x155236C", Offset = "0x155236C", Length = "0x8")]
	[Token(Token = "0x600043D")]
	internal int get_DtdParserProxy_LineNo() { }

	[Address(RVA = "0x1552374", Offset = "0x1552374", Length = "0x8")]
	[Token(Token = "0x600043E")]
	internal int get_DtdParserProxy_LineStartPosition() { }

	[Address(RVA = "0x155221C", Offset = "0x155221C", Length = "0x8")]
	[Token(Token = "0x600042E")]
	internal IXmlNamespaceResolver get_DtdParserProxy_NamespaceResolver() { }

	[Address(RVA = "0x155224C", Offset = "0x155224C", Length = "0x8")]
	[Token(Token = "0x6000431")]
	internal bool get_DtdParserProxy_Namespaces() { }

	[Address(RVA = "0x1552214", Offset = "0x1552214", Length = "0x8")]
	[Token(Token = "0x600042D")]
	internal XmlNameTable get_DtdParserProxy_NameTable() { }

	[Address(RVA = "0x1552244", Offset = "0x1552244", Length = "0x8")]
	[Token(Token = "0x6000430")]
	internal bool get_DtdParserProxy_Normalization() { }

	[Address(RVA = "0x1552308", Offset = "0x1552308", Length = "0x8")]
	[Token(Token = "0x6000435")]
	internal Char[] get_DtdParserProxy_ParsingBuffer() { }

	[Address(RVA = "0x1552310", Offset = "0x1552310", Length = "0x8")]
	[Token(Token = "0x6000436")]
	internal int get_DtdParserProxy_ParsingBufferLength() { }

	[Address(RVA = "0x1552254", Offset = "0x1552254", Length = "0x8")]
	[Token(Token = "0x6000432")]
	internal bool get_DtdParserProxy_V1CompatibilityMode() { }

	[Address(RVA = "0x155233C", Offset = "0x155233C", Length = "0x8")]
	[Token(Token = "0x600043B")]
	internal IValidationEventHandling get_DtdParserProxy_ValidationEventHandling() { }

	[Address(RVA = "0x1552234", Offset = "0x1552234", Length = "0x10")]
	[Token(Token = "0x6000462")]
	private bool get_DtdValidation() { }

	[Address(RVA = "0x154D920", Offset = "0x154D920", Length = "0x10")]
	[Token(Token = "0x6000405")]
	public virtual bool get_EOF() { }

	[Address(RVA = "0x155D94C", Offset = "0x155D94C", Length = "0x8")]
	[Token(Token = "0x60004E2")]
	internal XmlNodeType get_FragmentType() { }

	[Address(RVA = "0x154DE18", Offset = "0x154DE18", Length = "0x24")]
	[Token(Token = "0x6000460")]
	private bool get_InAttributeValueIterator() { }

	[Address(RVA = "0x15558D0", Offset = "0x15558D0", Length = "0x10")]
	[Token(Token = "0x6000497")]
	private bool get_InEntity() { }

	[Address(RVA = "0x155D9C4", Offset = "0x155D9C4", Length = "0x18")]
	[Token(Token = "0x60004E6")]
	internal object get_InternalTypedValue() { }

	[Address(RVA = "0x154D8A4", Offset = "0x154D8A4", Length = "0x18")]
	[Token(Token = "0x6000400")]
	public virtual bool get_IsDefault() { }

	[Address(RVA = "0x154D88C", Offset = "0x154D88C", Length = "0x18")]
	[Token(Token = "0x60003FF")]
	public virtual bool get_IsEmptyElement() { }

	[Address(RVA = "0x155301C", Offset = "0x155301C", Length = "0x40")]
	[Token(Token = "0x6000444")]
	private bool get_IsResolverNull() { }

	[Address(RVA = "0x15521AC", Offset = "0x15521AC", Length = "0x8")]
	[Token(Token = "0x600042B")]
	internal bool get_IsResolverSet() { }

	[Address(RVA = "0x1551CB0", Offset = "0x1551CB0", Length = "0x18")]
	[Token(Token = "0x600041E")]
	public override int get_LineNumber() { }

	[Address(RVA = "0x1551CC8", Offset = "0x1551CC8", Length = "0x18")]
	[Token(Token = "0x600041F")]
	public override int get_LinePosition() { }

	[Address(RVA = "0x154D618", Offset = "0x154D618", Length = "0x18")]
	[Token(Token = "0x60003F9")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x154D5F8", Offset = "0x154D5F8", Length = "0x20")]
	[Token(Token = "0x60003F8")]
	public virtual string get_Name() { }

	[Address(RVA = "0x155D9FC", Offset = "0x155D9FC", Length = "0x8")]
	[Token(Token = "0x60004E9")]
	internal virtual XmlNamespaceManager get_NamespaceManager() { }

	[Address(RVA = "0x1551D70", Offset = "0x1551D70", Length = "0x8")]
	[Token(Token = "0x6000425")]
	internal bool get_Namespaces() { }

	[Address(RVA = "0x154D630", Offset = "0x154D630", Length = "0x18")]
	[Token(Token = "0x60003FA")]
	public virtual string get_NamespaceURI() { }

	[Address(RVA = "0x154D930", Offset = "0x154D930", Length = "0x8")]
	[Token(Token = "0x6000406")]
	public virtual XmlNameTable get_NameTable() { }

	[Address(RVA = "0x154D5E0", Offset = "0x154D5E0", Length = "0x18")]
	[Token(Token = "0x60003F7")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x1551F44", Offset = "0x1551F44", Length = "0x8")]
	[Token(Token = "0x6000427")]
	internal bool get_Normalization() { }

	[Address(RVA = "0x154D648", Offset = "0x154D648", Length = "0x18")]
	[Token(Token = "0x60003FB")]
	public virtual string get_Prefix() { }

	[Address(RVA = "0x154D8BC", Offset = "0x154D8BC", Length = "0x2C")]
	[Token(Token = "0x6000401")]
	public virtual char get_QuoteChar() { }

	[Address(RVA = "0x154D918", Offset = "0x154D918", Length = "0x8")]
	[Token(Token = "0x6000404")]
	public virtual ReadState get_ReadState() { }

	[Address(RVA = "0x154D46C", Offset = "0x154D46C", Length = "0x174")]
	[Token(Token = "0x60003F6")]
	public virtual XmlReaderSettings get_Settings() { }

	[Address(RVA = "0x155D9F4", Offset = "0x155D9F4", Length = "0x8")]
	[Token(Token = "0x60004E8")]
	internal bool get_StandAlone() { }

	[Address(RVA = "0x155DA04", Offset = "0x155DA04", Length = "0x8")]
	[Token(Token = "0x60004EA")]
	internal bool get_V1Compat() { }

	[Address(RVA = "0x154D660", Offset = "0x154D660", Length = "0x48")]
	[Token(Token = "0x60003FC")]
	public virtual string get_Value() { }

	[Address(RVA = "0x154D900", Offset = "0x154D900", Length = "0x18")]
	[Token(Token = "0x6000403")]
	public virtual string get_XmlLang() { }

	[Address(RVA = "0x154D8E8", Offset = "0x154D8E8", Length = "0x18")]
	[Token(Token = "0x6000402")]
	public virtual XmlSpace get_XmlSpace() { }

	[Address(RVA = "0x154DCC0", Offset = "0x154DCC0", Length = "0x9C")]
	[Token(Token = "0x600040B")]
	public virtual string GetAttribute(int i) { }

	[Address(RVA = "0x154DB68", Offset = "0x154DB68", Length = "0x158")]
	[Token(Token = "0x600040A")]
	public virtual string GetAttribute(string localName, string namespaceURI) { }

	[Address(RVA = "0x154D948", Offset = "0x154D948", Length = "0x94")]
	[Token(Token = "0x6000409")]
	public virtual string GetAttribute(string name) { }

	[Address(RVA = "0x155594C", Offset = "0x155594C", Length = "0x138")]
	[Token(Token = "0x6000476")]
	private int GetChars(int maxCharsCount) { }

	[Address(RVA = "0x154D9DC", Offset = "0x154D9DC", Length = "0xE8")]
	[Token(Token = "0x60004D7")]
	private int GetIndexOfAttributeWithoutPrefix(string name) { }

	[Address(RVA = "0x154DAC4", Offset = "0x154DAC4", Length = "0xA4")]
	[Token(Token = "0x60004D8")]
	private int GetIndexOfAttributeWithPrefix(string name) { }

	[Address(RVA = "0x1551D00", Offset = "0x1551D00", Length = "0x20")]
	[Token(Token = "0x6000423")]
	internal IDictionary<String, String> GetNamespacesInScope(XmlNamespaceScope scope) { }

	[Address(RVA = "0x155D96C", Offset = "0x155D96C", Length = "0x40")]
	[Token(Token = "0x60004E4")]
	internal XmlResolver GetResolver() { }

	[Address(RVA = "0x155305C", Offset = "0x155305C", Length = "0x60")]
	[Token(Token = "0x6000445")]
	private XmlResolver GetTempResolver() { }

	[Address(RVA = "0x155A3E8", Offset = "0x155A3E8", Length = "0x54")]
	[Token(Token = "0x60004C1")]
	private XmlNodeType GetTextNodeType(int orChars) { }

	[Address(RVA = "0x155A5F0", Offset = "0x155A5F0", Length = "0x44")]
	[Token(Token = "0x60004C0")]
	private XmlNodeType GetWhitespaceType() { }

	[Address(RVA = "0x1554B00", Offset = "0x1554B00", Length = "0x14C")]
	[Token(Token = "0x6000498")]
	private bool HandleEntityEnd(bool checkEntityNesting) { }

	[Address(RVA = "0x15565F0", Offset = "0x15565F0", Length = "0x2C0")]
	[Token(Token = "0x6000495")]
	private EntityType HandleEntityReference(bool isInAttributeValue, EntityExpandType expandType, out int charRefEndPos) { }

	[Address(RVA = "0x1550CA4", Offset = "0x1550CA4", Length = "0x4DC")]
	[Token(Token = "0x6000496")]
	private EntityType HandleGeneralEntityReference(string name, bool isInAttributeValue, bool pushFakeEntityIfNullResolver, int entityStartLinePos) { }

	[Address(RVA = "0x1551CA8", Offset = "0x1551CA8", Length = "0x8")]
	[Token(Token = "0x600041D")]
	public override bool HasLineInfo() { }

	[Address(RVA = "0x155CCF8", Offset = "0x155CCF8", Length = "0x968")]
	[Token(Token = "0x60004CB")]
	private int IncrementalRead() { }

	[Address(RVA = "0x154C68C", Offset = "0x154C68C", Length = "0x1E8")]
	[Token(Token = "0x600046B")]
	private void InitFragmentReader(XmlNodeType fragmentType, XmlParserContext parserContext, bool allowXmlDeclFragment) { }

	[Address(RVA = "0x154CCD4", Offset = "0x154CCD4", Length = "0x278")]
	[Token(Token = "0x6000467")]
	private void InitStreamInput(Uri baseUri, string baseUriStr, Stream stream, Byte[] bytes, int byteCount, Encoding encoding) { }

	[Address(RVA = "0x1554CAC", Offset = "0x1554CAC", Length = "0x10")]
	[Token(Token = "0x6000466")]
	private void InitStreamInput(Uri baseUri, string baseUriStr, Stream stream, Encoding encoding) { }

	[Address(RVA = "0x1554C4C", Offset = "0x1554C4C", Length = "0x60")]
	[Token(Token = "0x6000465")]
	private void InitStreamInput(Uri baseUri, Stream stream, Encoding encoding) { }

	[Address(RVA = "0x154C33C", Offset = "0x154C33C", Length = "0x1C")]
	[Token(Token = "0x6000464")]
	private void InitStreamInput(string baseUriStr, Stream stream, Encoding encoding) { }

	[Address(RVA = "0x154C310", Offset = "0x154C310", Length = "0x2C")]
	[Token(Token = "0x6000463")]
	private void InitStreamInput(Stream stream, Encoding encoding) { }

	[Address(RVA = "0x154C5C0", Offset = "0x154C5C0", Length = "0xCC")]
	[Token(Token = "0x600046A")]
	private void InitStringInput(string baseUriStr, Encoding originalEncoding, string str) { }

	[Address(RVA = "0x154C4BC", Offset = "0x154C4BC", Length = "0xC")]
	[Token(Token = "0x6000468")]
	private void InitTextReaderInput(string baseUriStr, TextReader input) { }

	[Address(RVA = "0x1555010", Offset = "0x1555010", Length = "0xB0")]
	[Token(Token = "0x6000469")]
	private void InitTextReaderInput(string baseUriStr, Uri baseUri, TextReader input) { }

	[Address(RVA = "0x1555A84", Offset = "0x1555A84", Length = "0x1B4")]
	[Token(Token = "0x6000477")]
	private void InvalidCharRecovery(ref int bytesCount, out int charsCount) { }

	[Address(RVA = "0x1559F3C", Offset = "0x1559F3C", Length = "0xAC")]
	[Token(Token = "0x60004BA")]
	private string LookupNamespace(NodeData node) { }

	[Address(RVA = "0x15503A0", Offset = "0x15503A0", Length = "0x30")]
	[Token(Token = "0x6000415")]
	public virtual string LookupNamespace(string prefix) { }

	[Address(RVA = "0x1551D50", Offset = "0x1551D50", Length = "0x20")]
	[Token(Token = "0x6000424")]
	internal string LookupPrefix(string namespaceName) { }

	[Address(RVA = "0x1551188", Offset = "0x1551188", Length = "0xB0")]
	[Token(Token = "0x6000419")]
	internal void MoveOffEntityReference() { }

	[Address(RVA = "0x154DEDC", Offset = "0x154DEDC", Length = "0xC0")]
	[Token(Token = "0x600040D")]
	public virtual void MoveToAttribute(int i) { }

	[Address(RVA = "0x154DD5C", Offset = "0x154DD5C", Length = "0xBC")]
	[Token(Token = "0x600040C")]
	public virtual bool MoveToAttribute(string name) { }

	[Address(RVA = "0x154E0AC", Offset = "0x154E0AC", Length = "0x88")]
	[Token(Token = "0x6000410")]
	public virtual bool MoveToElement() { }

	[Address(RVA = "0x154DF9C", Offset = "0x154DF9C", Length = "0x78")]
	[Token(Token = "0x600040E")]
	public virtual bool MoveToFirstAttribute() { }

	[Address(RVA = "0x154E014", Offset = "0x154E014", Length = "0x98")]
	[Token(Token = "0x600040F")]
	public virtual bool MoveToNextAttribute() { }

	[Address(RVA = "0x155A524", Offset = "0x155A524", Length = "0xCC")]
	[Token(Token = "0x60004DB")]
	private bool MoveToNextContentNode(bool moveIfOnContentNode) { }

	[Address(RVA = "0x1559864", Offset = "0x1559864", Length = "0xF0")]
	[Token(Token = "0x6000486")]
	private void OnDefaultNamespaceDecl(NodeData attr) { }

	[Address(RVA = "0x154FF00", Offset = "0x154FF00", Length = "0x88")]
	[Token(Token = "0x60004B9")]
	private void OnEof() { }

	[Address(RVA = "0x1559954", Offset = "0x1559954", Length = "0xB8")]
	[Token(Token = "0x6000487")]
	private void OnNamespaceDecl(NodeData attr) { }

	[Address(RVA = "0x1552358", Offset = "0x1552358", Length = "0x14")]
	[Token(Token = "0x60004B8")]
	private void OnNewLine(int pos) { }

	[Address(RVA = "0x1559A0C", Offset = "0x1559A0C", Length = "0x1C0")]
	[Token(Token = "0x6000488")]
	private void OnXmlReservedAttribute(NodeData attr) { }

	[Address(RVA = "0x155C810", Offset = "0x155C810", Length = "0x224")]
	[Token(Token = "0x60004C3")]
	private bool OpenAndPush(Uri uri) { }

	[Address(RVA = "0x154ED30", Offset = "0x154ED30", Length = "0x18C")]
	[Token(Token = "0x600046D")]
	private void OpenUrl() { }

	[Address(RVA = "0x15552E4", Offset = "0x15552E4", Length = "0x11C")]
	[Token(Token = "0x600046E")]
	private void OpenUrlDelegate(object xmlResolver) { }

	[Address(RVA = "0x1557364", Offset = "0x1557364", Length = "0x638")]
	[Token(Token = "0x6000482")]
	private void ParseAttributes() { }

	[Address(RVA = "0x1550610", Offset = "0x1550610", Length = "0x44C")]
	[Token(Token = "0x60004CE")]
	private bool ParseAttributeValueChunk() { }

	[Address(RVA = "0x1558EA0", Offset = "0x1558EA0", Length = "0x9C4")]
	[Token(Token = "0x6000489")]
	private void ParseAttributeValueSlow(int curPos, char quoteChar, NodeData attr) { }

	[Address(RVA = "0x1555E78", Offset = "0x1555E78", Length = "0x8")]
	[Token(Token = "0x600049F")]
	private void ParseCData() { }

	[Address(RVA = "0x1552E1C", Offset = "0x1552E1C", Length = "0x15C")]
	[Token(Token = "0x60004A0")]
	private void ParseCDataOrComment(XmlNodeType type) { }

	[Address(RVA = "0x155AA18", Offset = "0x155AA18", Length = "0x418")]
	[Token(Token = "0x60004A1")]
	private bool ParseCDataOrComment(XmlNodeType type, out int outStartPos, out int outEndPos) { }

	[Address(RVA = "0x155A43C", Offset = "0x155A43C", Length = "0x6C")]
	[Token(Token = "0x60004A8")]
	private int ParseCharRefInline(int startPos, out int charCount, out EntityType entityType) { }

	[Address(RVA = "0x1555E10", Offset = "0x1555E10", Length = "0x54")]
	[Token(Token = "0x600049E")]
	private bool ParseComment() { }

	[Address(RVA = "0x1555E80", Offset = "0x1555E80", Length = "0x28C")]
	[Token(Token = "0x60004A2")]
	private bool ParseDoctypeDecl() { }

	[Address(RVA = "0x154E81C", Offset = "0x154E81C", Length = "0x514")]
	[Token(Token = "0x600047B")]
	private bool ParseDocumentContent() { }

	[Address(RVA = "0x155AE30", Offset = "0x155AE30", Length = "0x30C")]
	[Token(Token = "0x60004A3")]
	private void ParseDtd() { }

	[Address(RVA = "0x15550C0", Offset = "0x15550C0", Length = "0x224")]
	[Token(Token = "0x60004DA")]
	private void ParseDtdFromParserContext() { }

	[Address(RVA = "0x1556128", Offset = "0x1556128", Length = "0x4C8")]
	[Token(Token = "0x600047E")]
	private void ParseElement() { }

	[Address(RVA = "0x154E4F8", Offset = "0x154E4F8", Length = "0x324")]
	[Token(Token = "0x600047C")]
	private bool ParseElementContent() { }

	[Address(RVA = "0x1556E30", Offset = "0x1556E30", Length = "0x388")]
	[Token(Token = "0x6000480")]
	private void ParseEndElement() { }

	[Address(RVA = "0x155A288", Offset = "0x155A288", Length = "0x160")]
	[Token(Token = "0x60004B1")]
	private string ParseEntityName() { }

	[Address(RVA = "0x154FBC0", Offset = "0x154FBC0", Length = "0x74")]
	[Token(Token = "0x6000494")]
	private void ParseEntityReference() { }

	[Address(RVA = "0x154FDCC", Offset = "0x154FDCC", Length = "0x88")]
	[Token(Token = "0x60004CD")]
	private bool ParseFragmentAttribute() { }

	[Address(RVA = "0x1555CC0", Offset = "0x1555CC0", Length = "0x20")]
	[Token(Token = "0x60004AD")]
	private int ParseName() { }

	[Address(RVA = "0x155288C", Offset = "0x155288C", Length = "0x64")]
	[Token(Token = "0x60004AB")]
	private int ParseNamedCharRef(bool expand, StringBuilder internalSubsetBuilder) { }

	[Address(RVA = "0x155BF8C", Offset = "0x155BF8C", Length = "0x2D8")]
	[Token(Token = "0x60004AC")]
	private int ParseNamedCharRefInline(int startPos, bool expand, StringBuilder internalSubsetBuilder) { }

	[Address(RVA = "0x15527C8", Offset = "0x15527C8", Length = "0xC0")]
	[Token(Token = "0x60004A9")]
	private int ParseNumericCharRef(bool expand, StringBuilder internalSubsetBuilder, out EntityType entityType) { }

	[Address(RVA = "0x155B99C", Offset = "0x155B99C", Length = "0x5F0")]
	[Token(Token = "0x60004AA")]
	private int ParseNumericCharRefInline(int startPos, bool expand, StringBuilder internalSubsetBuilder, out int charCount, out EntityType entityType) { }

	[Address(RVA = "0x1552934", Offset = "0x1552934", Length = "0x364")]
	[Token(Token = "0x600049C")]
	private bool ParsePI(StringBuilder piInDtdStringBuilder) { }

	[Address(RVA = "0x1555E08", Offset = "0x1555E08", Length = "0x8")]
	[Token(Token = "0x600049B")]
	private bool ParsePI() { }

	[Address(RVA = "0x155A69C", Offset = "0x155A69C", Length = "0x37C")]
	[Token(Token = "0x600049D")]
	private bool ParsePIValue(out int outStartPos, out int outEndPos) { }

	[Address(RVA = "0x155C264", Offset = "0x155C264", Length = "0x268")]
	[Token(Token = "0x60004AF")]
	private int ParseQName(bool isQName, int startOffset, out int colonPos) { }

	[Address(RVA = "0x1557354", Offset = "0x1557354", Length = "0x10")]
	[Token(Token = "0x60004AE")]
	private int ParseQName(out int colonPos) { }

	[Address(RVA = "0x1556C20", Offset = "0x1556C20", Length = "0x210")]
	[Token(Token = "0x6000493")]
	private bool ParseRootLevelWhitespace() { }

	[Address(RVA = "0x15568B0", Offset = "0x15568B0", Length = "0x370")]
	[Token(Token = "0x600048B")]
	private bool ParseText() { }

	[Address(RVA = "0x15516B8", Offset = "0x15516B8", Length = "0x5DC")]
	[Token(Token = "0x600048C")]
	private bool ParseText(out int startPos, out int endPos, ref int outOrChars) { }

	[Address(RVA = "0x155610C", Offset = "0x155610C", Length = "0x8")]
	[Token(Token = "0x60004D4")]
	private string ParseUnexpectedToken(int pos) { }

	[Address(RVA = "0x155D660", Offset = "0x155D660", Length = "0xC8")]
	[Token(Token = "0x60004D5")]
	private string ParseUnexpectedToken() { }

	[Address(RVA = "0x154EEBC", Offset = "0x154EEBC", Length = "0xC50")]
	[Token(Token = "0x600047A")]
	private bool ParseXmlDeclaration(bool isTextDecl) { }

	[Address(RVA = "0x154FE54", Offset = "0x154FE54", Length = "0xAC")]
	[Token(Token = "0x60004CF")]
	private void ParseXmlDeclarationFragment() { }

	[Address(RVA = "0x154FB7C", Offset = "0x154FB7C", Length = "0x44")]
	[Token(Token = "0x60004B7")]
	private void PopElementContext() { }

	[Address(RVA = "0x15538B8", Offset = "0x15538B8", Length = "0x4C")]
	[Token(Token = "0x60004C6")]
	private void PopEntity() { }

	[Address(RVA = "0x1555C38", Offset = "0x1555C38", Length = "0x5C")]
	[Token(Token = "0x60004CA")]
	private void PopParsingState() { }

	[Address(RVA = "0x155C778", Offset = "0x155C778", Length = "0x2C")]
	[Token(Token = "0x60004BF")]
	private void PopXmlContext() { }

	[Address(RVA = "0x154CF4C", Offset = "0x154CF4C", Length = "0x6C")]
	[Token(Token = "0x600046C")]
	private void ProcessDtdFromParserContext(XmlParserContext context) { }

	[Address(RVA = "0x15531C8", Offset = "0x15531C8", Length = "0x384")]
	[Token(Token = "0x60004C4")]
	private bool PushExternalEntity(IDtdEntityInfo entity) { }

	[Address(RVA = "0x1553A2C", Offset = "0x1553A2C", Length = "0x338")]
	[Token(Token = "0x60004C2")]
	private void PushExternalEntityOrSubset(string publicId, string systemId, Uri baseUri, string entityName) { }

	[Address(RVA = "0x155354C", Offset = "0x155354C", Length = "0x31C")]
	[Token(Token = "0x60004C5")]
	private void PushInternalEntity(IDtdEntityInfo entity) { }

	[Address(RVA = "0x1554034", Offset = "0x1554034", Length = "0x130")]
	[Token(Token = "0x60004C9")]
	private void PushParsingState() { }

	[Address(RVA = "0x1559FE8", Offset = "0x1559FE8", Length = "0x74")]
	[Token(Token = "0x60004BE")]
	private void PushXmlContext() { }

	[Address(RVA = "0x154E16C", Offset = "0x154E16C", Length = "0x38C")]
	[Token(Token = "0x6000412")]
	public virtual bool Read() { }

	[Address(RVA = "0x15503D0", Offset = "0x15503D0", Length = "0x240")]
	[Token(Token = "0x6000416")]
	public virtual bool ReadAttributeValue() { }

	[Address(RVA = "0x1552380", Offset = "0x1552380", Length = "0x428")]
	[Token(Token = "0x6000475")]
	private int ReadData() { }

	[Address(RVA = "0x155C4CC", Offset = "0x155C4CC", Length = "0x40")]
	[Token(Token = "0x60004B0")]
	private bool ReadDataInName(ref int pos) { }

	[Address(RVA = "0x1551238", Offset = "0x1551238", Length = "0x1C")]
	[Token(Token = "0x600041A")]
	public virtual string ReadString() { }

	[Address(RVA = "0x155125C", Offset = "0x155125C", Length = "0x45C")]
	[Token(Token = "0x600041C")]
	public virtual int ReadValueChunk(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x1554164", Offset = "0x1554164", Length = "0xE8")]
	[Token(Token = "0x60004F0")]
	private void RegisterConsumedCharacters(long characters, bool inEntityReference) { }

	[Address(RVA = "0x155CA34", Offset = "0x155CA34", Length = "0x260")]
	[Token(Token = "0x60004C7")]
	private void RegisterEntity(IDtdEntityInfo entity) { }

	[Address(RVA = "0x154FB0C", Offset = "0x154FB0C", Length = "0x2C")]
	[Token(Token = "0x60004BC")]
	private void ResetAttributes() { }

	[Address(RVA = "0x1550A5C", Offset = "0x1550A5C", Length = "0x248")]
	[Token(Token = "0x6000417")]
	public virtual void ResolveEntity() { }

	[Address(RVA = "0x1554834", Offset = "0x1554834", Length = "0xA0")]
	[Token(Token = "0x6000458")]
	private void ReThrow(Exception e, int lineNo, int linePos) { }

	[Address(RVA = "0x1554A38", Offset = "0x1554A38", Length = "0xC8")]
	[Token(Token = "0x600045F")]
	private void SendValidationEvent(XmlSeverityType severity, XmlSchemaException exception) { }

	[Address(RVA = "0x1552F78", Offset = "0x1552F78", Length = "0xA4")]
	[Token(Token = "0x600045E")]
	private void SendValidationEvent(XmlSeverityType severity, string code, string arg, int lineNo, int linePos) { }

	[Address(RVA = "0x155DE48", Offset = "0x155DE48", Length = "0x8")]
	[Token(Token = "0x60004EE")]
	internal void set_DisableUndeclaredEntityCheck(bool value) { }

	[Address(RVA = "0x1552320", Offset = "0x1552320", Length = "0x8")]
	[Token(Token = "0x6000438")]
	internal void set_DtdParserProxy_CurrentPosition(int value) { }

	[Address(RVA = "0x1552130", Offset = "0x1552130", Length = "0x7C")]
	[Token(Token = "0x600042A")]
	internal void set_EntityHandling(EntityHandling value) { }

	[Address(RVA = "0x155D9AC", Offset = "0x155D9AC", Length = "0x18")]
	[Token(Token = "0x60004E5")]
	internal void set_InternalSchemaType(object value) { }

	[Address(RVA = "0x155D9DC", Offset = "0x155D9DC", Length = "0x18")]
	[Token(Token = "0x60004E7")]
	internal void set_InternalTypedValue(object value) { }

	[Address(RVA = "0x1551D78", Offset = "0x1551D78", Length = "0x1CC")]
	[Token(Token = "0x6000426")]
	internal void set_Namespaces(bool value) { }

	[Address(RVA = "0x1551F4C", Offset = "0x1551F4C", Length = "0x11C")]
	[Token(Token = "0x6000428")]
	internal void set_Normalization(bool value) { }

	[Address(RVA = "0x155D86C", Offset = "0x155D86C", Length = "0x8")]
	[Token(Token = "0x60004E0")]
	internal void set_OnDefaultAttributeUse(OnDefaultAttributeUseDelegate value) { }

	[Address(RVA = "0x1551180", Offset = "0x1551180", Length = "0x8")]
	[Token(Token = "0x6000418")]
	internal void set_OuterReader(XmlReader value) { }

	[Address(RVA = "0x155D864", Offset = "0x155D864", Length = "0x8")]
	[Token(Token = "0x60004DF")]
	internal void set_ValidationEventHandling(IValidationEventHandling value) { }

	[Address(RVA = "0x1552068", Offset = "0x1552068", Length = "0xC8")]
	[Token(Token = "0x6000429")]
	internal void set_WhitespaceHandling(WhitespaceHandling value) { }

	[Address(RVA = "0x15521B4", Offset = "0x15521B4", Length = "0x60")]
	[Token(Token = "0x600042C")]
	internal void set_XmlResolver(XmlResolver value) { }

	[Address(RVA = "0x155D874", Offset = "0x155D874", Length = "0xD8")]
	[Token(Token = "0x60004E1")]
	internal void set_XmlValidatingReaderCompatibilityMode(bool value) { }

	[Address(RVA = "0x155D730", Offset = "0x155D730", Length = "0x134")]
	[Token(Token = "0x60004DE")]
	internal void SetDtdInfo(IDtdInfo newDtdInfo) { }

	[Address(RVA = "0x1554820", Offset = "0x1554820", Length = "0x14")]
	[Token(Token = "0x600045D")]
	private void SetErrorState() { }

	[Address(RVA = "0x1554ED4", Offset = "0x1554ED4", Length = "0x13C")]
	[Token(Token = "0x6000470")]
	private void SetupEncoding(Encoding encoding) { }

	[Address(RVA = "0x155A634", Offset = "0x155A634", Length = "0x68")]
	[Token(Token = "0x600049A")]
	private void SetupEndEntityNodeInAttribute() { }

	[Address(RVA = "0x154FC34", Offset = "0x154FC34", Length = "0x134")]
	[Token(Token = "0x6000499")]
	private void SetupEndEntityNodeInContent() { }

	[Address(RVA = "0x154BF8C", Offset = "0x154BF8C", Length = "0x224")]
	[Token(Token = "0x60004DC")]
	private void SetupFromParserContext(XmlParserContext context, XmlReaderSettings settings) { }

	[Address(RVA = "0x1555C94", Offset = "0x1555C94", Length = "0x20")]
	[Token(Token = "0x6000479")]
	private void ShiftBuffer(int sourcePos, int destPos, int count) { }

	[Address(RVA = "0x1550210", Offset = "0x1550210", Length = "0x190")]
	[Token(Token = "0x6000414")]
	public virtual void Skip() { }

	[Address(RVA = "0x155B13C", Offset = "0x155B13C", Length = "0x348")]
	[Token(Token = "0x60004A4")]
	private void SkipDtd() { }

	[Address(RVA = "0x1550008", Offset = "0x1550008", Length = "0x40")]
	[Token(Token = "0x600048F")]
	private void SkipPartialTextValue() { }

	[Address(RVA = "0x155B484", Offset = "0x155B484", Length = "0xAC")]
	[Token(Token = "0x60004A5")]
	private void SkipPublicOrSystemIdLiteral() { }

	[Address(RVA = "0x155B530", Offset = "0x155B530", Length = "0x46C")]
	[Token(Token = "0x60004A6")]
	private void SkipUntil(char stopChar, bool recognizeLiterals) { }

	[Address(RVA = "0x155E068", Offset = "0x155E068", Length = "0x128")]
	[Token(Token = "0x60004F2")]
	internal static void StripSpaces(Char[] value, int index, ref int len) { }

	[Address(RVA = "0x155DE50", Offset = "0x155DE50", Length = "0x218")]
	[Token(Token = "0x60004F1")]
	internal static string StripSpaces(string value) { }

	[Address(RVA = "0x1555400", Offset = "0x1555400", Length = "0xF0")]
	[Token(Token = "0x6000471")]
	private void SwitchEncoding(Encoding newEncoding) { }

	[Address(RVA = "0x15558E0", Offset = "0x15558E0", Length = "0x64")]
	[Token(Token = "0x6000474")]
	private void SwitchEncodingToUTF8() { }

	[Address(RVA = "0x1551CE0", Offset = "0x1551CE0", Length = "0x20")]
	[Token(Token = "0x6000420")]
	private override IDictionary<String, String> System.Xml.IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope) { }

	[Address(RVA = "0x1551D20", Offset = "0x1551D20", Length = "0x10")]
	[Token(Token = "0x6000421")]
	private override string System.Xml.IXmlNamespaceResolver.LookupNamespace(string prefix) { }

	[Address(RVA = "0x1551D30", Offset = "0x1551D30", Length = "0x20")]
	[Token(Token = "0x6000422")]
	private override string System.Xml.IXmlNamespaceResolver.LookupPrefix(string namespaceName) { }

	[Address(RVA = "0x1554780", Offset = "0x1554780", Length = "0xA0")]
	[Token(Token = "0x6000456")]
	private void Throw(string res, String[] args, Exception innerException) { }

	[Address(RVA = "0x1554254", Offset = "0x1554254", Length = "0x88")]
	[Token(Token = "0x6000457")]
	private void Throw(Exception e) { }

	[Address(RVA = "0x155452C", Offset = "0x155452C", Length = "0x94")]
	[Token(Token = "0x6000454")]
	private void Throw(string res, String[] args) { }

	[Address(RVA = "0x1554700", Offset = "0x1554700", Length = "0x80")]
	[Token(Token = "0x6000455")]
	private void Throw(string res, string arg, Exception innerException) { }

	[Address(RVA = "0x1554484", Offset = "0x1554484", Length = "0x94")]
	[Token(Token = "0x6000452")]
	private void Throw(string res, string arg) { }

	[Address(RVA = "0x1554470", Offset = "0x1554470", Length = "0x14")]
	[Token(Token = "0x600044D")]
	private void Throw(int pos, string res, string arg) { }

	[Address(RVA = "0x15545E8", Offset = "0x15545E8", Length = "0x94")]
	[Token(Token = "0x6000451")]
	private void Throw(string res, int lineNo, int linePos) { }

	[Address(RVA = "0x1554518", Offset = "0x1554518", Length = "0x14")]
	[Token(Token = "0x600044E")]
	private void Throw(int pos, string res, String[] args) { }

	[Address(RVA = "0x155467C", Offset = "0x155467C", Length = "0x84")]
	[Token(Token = "0x6000453")]
	private void Throw(string res, string arg, int lineNo, int linePos) { }

	[Address(RVA = "0x154D218", Offset = "0x154D218", Length = "0x1C")]
	[Token(Token = "0x6000450")]
	private void Throw(string res) { }

	[Address(RVA = "0x15545C0", Offset = "0x15545C0", Length = "0x28")]
	[Token(Token = "0x600044F")]
	private void Throw(int pos, string res) { }

	[Address(RVA = "0x1558C7C", Offset = "0x1558C7C", Length = "0x8C")]
	[Token(Token = "0x60004D6")]
	private void ThrowExpectingWhitespace(int pos) { }

	[Address(RVA = "0x15549C8", Offset = "0x15549C8", Length = "0x70")]
	[Token(Token = "0x600045C")]
	private void ThrowInvalidChar(Char[] data, int length, int invCharPos) { }

	[Address(RVA = "0x1558AE4", Offset = "0x1558AE4", Length = "0x198")]
	[Token(Token = "0x6000481")]
	private void ThrowTagMismatch(NodeData startTag) { }

	[Address(RVA = "0x15571B8", Offset = "0x15571B8", Length = "0x19C")]
	[Token(Token = "0x600047D")]
	private void ThrowUnclosedElements() { }

	[Address(RVA = "0x1555CE0", Offset = "0x1555CE0", Length = "0x128")]
	[Token(Token = "0x60004D3")]
	private void ThrowUnexpectedToken(string expectedToken1, string expectedToken2) { }

	[Address(RVA = "0x1556114", Offset = "0x1556114", Length = "0x14")]
	[Token(Token = "0x60004D2")]
	private void ThrowUnexpectedToken(int pos, string expectedToken1, string expectedToken2) { }

	[Address(RVA = "0x1555CB4", Offset = "0x1555CB4", Length = "0xC")]
	[Token(Token = "0x60004D1")]
	private void ThrowUnexpectedToken(string expectedToken1) { }

	[Address(RVA = "0x1555E64", Offset = "0x1555E64", Length = "0x14")]
	[Token(Token = "0x60004D0")]
	private void ThrowUnexpectedToken(int pos, string expectedToken) { }

	[Address(RVA = "0x1554944", Offset = "0x1554944", Length = "0x84")]
	[Token(Token = "0x600045B")]
	private void ThrowWithoutLineInfo(string res, String[] args, Exception innerException) { }

	[Address(RVA = "0x15548D4", Offset = "0x15548D4", Length = "0x70")]
	[Token(Token = "0x600045A")]
	private void ThrowWithoutLineInfo(string res, string arg) { }

	[Address(RVA = "0x154FF88", Offset = "0x154FF88", Length = "0x80")]
	[Token(Token = "0x6000459")]
	private void ThrowWithoutLineInfo(string res) { }

	[Address(RVA = "0x15554F0", Offset = "0x15554F0", Length = "0xA8")]
	[Token(Token = "0x6000473")]
	private void UnDecodeChars() { }

	[Address(RVA = "0x155CC94", Offset = "0x155CC94", Length = "0x64")]
	[Token(Token = "0x60004C8")]
	private void UnregisterEntity() { }

	[Address(RVA = "0x154D134", Offset = "0x154D134", Length = "0xE4")]
	[Token(Token = "0x60004EF")]
	private bool UriEqual(Uri uri1, string uri1Str, string uri2Str, XmlResolver resolver) { }

	[Address(RVA = "0x155A4A8", Offset = "0x155A4A8", Length = "0x7C")]
	[Token(Token = "0x60004D9")]
	private bool ZeroEndingStream(int pos) { }

}


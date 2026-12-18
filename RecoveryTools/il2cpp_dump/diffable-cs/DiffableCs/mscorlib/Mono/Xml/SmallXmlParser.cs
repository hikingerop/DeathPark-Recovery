namespace Mono.Xml;

[Token(Token = "0x200002A")]
internal class SmallXmlParser
{
	[Token(Token = "0x200002D")]
	private class AttrListImpl : IAttrList
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000CC")]
		private List<String> attrNames; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000CD")]
		private List<String> attrValues; //Field offset: 0x18

		[Token(Token = "0x17000013")]
		public override int Length
		{
			[Address(RVA = "0x112A414", Offset = "0x112A414", Length = "0x48")]
			[Token(Token = "0x600008F")]
			 get { } //Length: 72
		}

		[Token(Token = "0x17000014")]
		public override String[] Names
		{
			[Address(RVA = "0x112A5FC", Offset = "0x112A5FC", Length = "0x50")]
			[Token(Token = "0x6000093")]
			 get { } //Length: 80
		}

		[Token(Token = "0x17000015")]
		public override String[] Values
		{
			[Address(RVA = "0x112A64C", Offset = "0x112A64C", Length = "0x50")]
			[Token(Token = "0x6000094")]
			 get { } //Length: 80
		}

		[Address(RVA = "0x1128B00", Offset = "0x1128B00", Length = "0x94")]
		[Token(Token = "0x6000097")]
		public AttrListImpl() { }

		[Address(RVA = "0x112A39C", Offset = "0x112A39C", Length = "0x78")]
		[Token(Token = "0x6000096")]
		internal void Add(string name, string value) { }

		[Address(RVA = "0x1129E4C", Offset = "0x1129E4C", Length = "0xF0")]
		[Token(Token = "0x6000095")]
		internal void Clear() { }

		[Address(RVA = "0x112A414", Offset = "0x112A414", Length = "0x48")]
		[Token(Token = "0x600008F")]
		public override int get_Length() { }

		[Address(RVA = "0x112A5FC", Offset = "0x112A5FC", Length = "0x50")]
		[Token(Token = "0x6000093")]
		public override String[] get_Names() { }

		[Address(RVA = "0x112A64C", Offset = "0x112A64C", Length = "0x50")]
		[Token(Token = "0x6000094")]
		public override String[] get_Values() { }

		[Address(RVA = "0x112A45C", Offset = "0x112A45C", Length = "0x6C")]
		[Token(Token = "0x6000090")]
		public override string GetName(int i) { }

		[Address(RVA = "0x112A4C8", Offset = "0x112A4C8", Length = "0x6C")]
		[Token(Token = "0x6000091")]
		public override string GetValue(int i) { }

		[Address(RVA = "0x112A534", Offset = "0x112A534", Length = "0xC8")]
		[Token(Token = "0x6000092")]
		public override string GetValue(string name) { }

	}

	[Token(Token = "0x200002C")]
	internal interface IAttrList
	{

		[Token(Token = "0x17000010")]
		public int Length
		{
			[Token(Token = "0x6000089")]
			 get { } //Length: 0
		}

		[Token(Token = "0x17000011")]
		public String[] Names
		{
			[Token(Token = "0x600008D")]
			 get { } //Length: 0
		}

		[Token(Token = "0x17000012")]
		public String[] Values
		{
			[Token(Token = "0x600008E")]
			 get { } //Length: 0
		}

		[Token(Token = "0x6000089")]
		public int get_Length() { }

		[Token(Token = "0x600008D")]
		public String[] get_Names() { }

		[Token(Token = "0x600008E")]
		public String[] get_Values() { }

		[Token(Token = "0x600008A")]
		public string GetName(int i) { }

		[Token(Token = "0x600008B")]
		public string GetValue(int i) { }

		[Token(Token = "0x600008C")]
		public string GetValue(string name) { }

	}

	[Token(Token = "0x200002B")]
	internal interface IContentHandler
	{

		[Token(Token = "0x6000087")]
		public void OnChars(string text) { }

		[Token(Token = "0x6000085")]
		public void OnEndElement(string name) { }

		[Token(Token = "0x6000083")]
		public void OnEndParsing(SmallXmlParser parser) { }

		[Token(Token = "0x6000088")]
		public void OnIgnorableWhitespace(string text) { }

		[Token(Token = "0x6000086")]
		public void OnProcessingInstruction(string name, string text) { }

		[Token(Token = "0x6000084")]
		public void OnStartElement(string name, IAttrList attrs) { }

		[Token(Token = "0x6000082")]
		public void OnStartParsing(SmallXmlParser parser) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000C0")]
	private IContentHandler handler; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000C1")]
	private TextReader reader; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000C2")]
	private Stack elementNames; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000C3")]
	private Stack xmlSpaces; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000C4")]
	private string xmlSpace; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000C5")]
	private StringBuilder buffer; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000C6")]
	private Char[] nameBuffer; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000C7")]
	private bool isWhitespace; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000C8")]
	private AttrListImpl attributes; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000C9")]
	private int line; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x40000CA")]
	private int column; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40000CB")]
	private bool resetColumn; //Field offset: 0x60

	[Address(RVA = "0x1128408", Offset = "0x1128408", Length = "0x110")]
	[Token(Token = "0x600006B")]
	public SmallXmlParser() { }

	[Address(RVA = "0x1129DD0", Offset = "0x1129DD0", Length = "0x7C")]
	[Token(Token = "0x6000079")]
	private void Cleanup() { }

	[Address(RVA = "0x1128B94", Offset = "0x1128B94", Length = "0x70")]
	[Token(Token = "0x600006C")]
	private Exception Error(string msg) { }

	[Address(RVA = "0x112909C", Offset = "0x112909C", Length = "0xBC")]
	[Token(Token = "0x6000075")]
	public void Expect(int c) { }

	[Address(RVA = "0x1129C70", Offset = "0x1129C70", Length = "0x160")]
	[Token(Token = "0x600007B")]
	private void HandleBufferedContent() { }

	[Address(RVA = "0x1128F5C", Offset = "0x1128F5C", Length = "0xBC")]
	[Token(Token = "0x6000071")]
	private void HandleWhitespaces() { }

	[Address(RVA = "0x1128DB0", Offset = "0x1128DB0", Length = "0xDC")]
	[Token(Token = "0x600006E")]
	private bool IsNameChar(char c, bool start) { }

	[Address(RVA = "0x1128E8C", Offset = "0x1128E8C", Length = "0x1C")]
	[Token(Token = "0x600006F")]
	private bool IsWhitespace(int c) { }

	[Address(RVA = "0x11285A0", Offset = "0x11285A0", Length = "0x1C8")]
	[Token(Token = "0x6000078")]
	public void Parse(TextReader input, IContentHandler handler) { }

	[Address(RVA = "0x1129080", Offset = "0x1129080", Length = "0x1C")]
	[Token(Token = "0x6000073")]
	private int Peek() { }

	[Address(RVA = "0x1129018", Offset = "0x1129018", Length = "0x68")]
	[Token(Token = "0x6000074")]
	private int Read() { }

	[Address(RVA = "0x112A0C0", Offset = "0x112A0C0", Length = "0x164")]
	[Token(Token = "0x600007F")]
	private void ReadAttribute(AttrListImpl a) { }

	[Address(RVA = "0x1129F3C", Offset = "0x1129F3C", Length = "0xFC")]
	[Token(Token = "0x6000080")]
	private void ReadCDATASection() { }

	[Address(RVA = "0x112A2AC", Offset = "0x112A2AC", Length = "0xF0")]
	[Token(Token = "0x600007E")]
	private int ReadCharacterReference() { }

	[Address(RVA = "0x112A224", Offset = "0x112A224", Length = "0x88")]
	[Token(Token = "0x600007C")]
	private void ReadCharacters() { }

	[Address(RVA = "0x112A038", Offset = "0x112A038", Length = "0x88")]
	[Token(Token = "0x6000081")]
	private void ReadComment() { }

	[Address(RVA = "0x11295A0", Offset = "0x11295A0", Length = "0x6D0")]
	[Token(Token = "0x600007A")]
	public void ReadContent() { }

	[Address(RVA = "0x11293FC", Offset = "0x11293FC", Length = "0x1A4")]
	[Token(Token = "0x6000077")]
	public string ReadName() { }

	[Address(RVA = "0x1129234", Offset = "0x1129234", Length = "0x1C8")]
	[Token(Token = "0x600007D")]
	private void ReadReference() { }

	[Address(RVA = "0x1129158", Offset = "0x1129158", Length = "0xDC")]
	[Token(Token = "0x6000076")]
	private string ReadUntil(char until, bool handleReferences) { }

	[Address(RVA = "0x1128EB0", Offset = "0x1128EB0", Length = "0xAC")]
	[Token(Token = "0x6000072")]
	public void SkipWhitespaces(bool expected) { }

	[Address(RVA = "0x1128EA8", Offset = "0x1128EA8", Length = "0x8")]
	[Token(Token = "0x6000070")]
	public void SkipWhitespaces() { }

	[Address(RVA = "0x1128CC4", Offset = "0x1128CC4", Length = "0xEC")]
	[Token(Token = "0x600006D")]
	private Exception UnexpectedEndError() { }

}


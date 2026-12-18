namespace System.Xml;

[Token(Token = "0x20000A1")]
public class XmlNamedNodeMap : IEnumerable
{
	[DefaultMember("Item")]
	[Token(Token = "0x20000A2")]
	public struct SmallXmlNodeList
	{
		[Token(Token = "0x20000A3")]
		private class SingleObjectEnumerator : IEnumerator
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000485")]
			private object loneValue; //Field offset: 0x10
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000486")]
			private int position; //Field offset: 0x18

			[Token(Token = "0x17000252")]
			public override object Current
			{
				[Address(RVA = "0x163BEF0", Offset = "0x163BEF0", Length = "0x48")]
				[Token(Token = "0x60008DB")]
				 get { } //Length: 72
			}

			[Address(RVA = "0x163BEC0", Offset = "0x163BEC0", Length = "0x30")]
			[Token(Token = "0x60008DA")]
			public SingleObjectEnumerator(object value) { }

			[Address(RVA = "0x163BEF0", Offset = "0x163BEF0", Length = "0x48")]
			[Token(Token = "0x60008DB")]
			public override object get_Current() { }

			[Address(RVA = "0x163BF38", Offset = "0x163BF38", Length = "0x1C")]
			[Token(Token = "0x60008DC")]
			public override bool MoveNext() { }

			[Address(RVA = "0x163BF54", Offset = "0x163BF54", Length = "0xC")]
			[Token(Token = "0x60008DD")]
			public override void Reset() { }

		}

		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000484")]
		private object field; //Field offset: 0x0

		[Token(Token = "0x17000250")]
		public int Count
		{
			[Address(RVA = "0x163B45C", Offset = "0x163B45C", Length = "0x8C")]
			[Token(Token = "0x60008D4")]
			 get { } //Length: 140
		}

		[Token(Token = "0x17000251")]
		public object Item
		{
			[Address(RVA = "0x163B14C", Offset = "0x163B14C", Length = "0xDC")]
			[Token(Token = "0x60008D5")]
			 get { } //Length: 220
		}

		[Address(RVA = "0x163B778", Offset = "0x163B778", Length = "0x11C")]
		[Token(Token = "0x60008D6")]
		public void Add(object value) { }

		[Address(RVA = "0x163B45C", Offset = "0x163B45C", Length = "0x8C")]
		[Token(Token = "0x60008D4")]
		public int get_Count() { }

		[Address(RVA = "0x163B14C", Offset = "0x163B14C", Length = "0xDC")]
		[Token(Token = "0x60008D5")]
		public object get_Item(int index) { }

		[Address(RVA = "0x163B4F0", Offset = "0x163B4F0", Length = "0xF8")]
		[Token(Token = "0x60008D9")]
		public IEnumerator GetEnumerator() { }

		[Address(RVA = "0x163BD20", Offset = "0x163BD20", Length = "0x1A0")]
		[Token(Token = "0x60008D8")]
		public void Insert(int index, object value) { }

		[Address(RVA = "0x163BA9C", Offset = "0x163BA9C", Length = "0xE0")]
		[Token(Token = "0x60008D7")]
		public void RemoveAt(int index) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000482")]
	internal XmlNode parent; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000483")]
	internal SmallXmlNodeList nodes; //Field offset: 0x18

	[Token(Token = "0x1700024F")]
	public override int Count
	{
		[Address(RVA = "0x163B454", Offset = "0x163B454", Length = "0x8")]
		[Token(Token = "0x60008CB")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x163AFAC", Offset = "0x163AFAC", Length = "0x28")]
	[Token(Token = "0x60008C8")]
	internal XmlNamedNodeMap(XmlNode parent) { }

	[Address(RVA = "0x163B5E8", Offset = "0x163B5E8", Length = "0x190")]
	[Token(Token = "0x60008CF")]
	internal override XmlNode AddNode(XmlNode node) { }

	[Address(RVA = "0x163B894", Offset = "0x163B894", Length = "0xA8")]
	[Token(Token = "0x60008D0")]
	internal override XmlNode AddNodeForLoad(XmlNode node, XmlDocument doc) { }

	[Address(RVA = "0x163B06C", Offset = "0x163B06C", Length = "0xE0")]
	[Token(Token = "0x60008CD")]
	internal int FindNodeOffset(string name) { }

	[Address(RVA = "0x163B2E4", Offset = "0x163B2E4", Length = "0x11C")]
	[Token(Token = "0x60008CE")]
	internal int FindNodeOffset(string localName, string namespaceURI) { }

	[Address(RVA = "0x163B454", Offset = "0x163B454", Length = "0x8")]
	[Token(Token = "0x60008CB")]
	public override int get_Count() { }

	[Address(RVA = "0x163B4E8", Offset = "0x163B4E8", Length = "0x8")]
	[Token(Token = "0x60008CC")]
	public override IEnumerator GetEnumerator() { }

	[Address(RVA = "0x163AFD4", Offset = "0x163AFD4", Length = "0x98")]
	[Token(Token = "0x60008C9")]
	public override XmlNode GetNamedItem(string name) { }

	[Address(RVA = "0x163BB7C", Offset = "0x163BB7C", Length = "0x1A4")]
	[Token(Token = "0x60008D3")]
	internal override XmlNode InsertNodeAt(int i, XmlNode node) { }

	[Address(RVA = "0x163B93C", Offset = "0x163B93C", Length = "0x160")]
	[Token(Token = "0x60008D1")]
	internal override XmlNode RemoveNodeAt(int i) { }

	[Address(RVA = "0x163B400", Offset = "0x163B400", Length = "0x54")]
	[Token(Token = "0x60008D2")]
	internal XmlNode ReplaceNodeAt(int i, XmlNode node) { }

	[Address(RVA = "0x163B228", Offset = "0x163B228", Length = "0xBC")]
	[Token(Token = "0x60008CA")]
	public override XmlNode SetNamedItem(XmlNode node) { }

}


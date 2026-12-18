namespace System.Xml.Linq;

[Token(Token = "0x2000009")]
public abstract class XContainer : XNode
{
	[CompilerGenerated]
	[Token(Token = "0x200000B")]
	private sealed class <Nodes>d__18 : IEnumerable<XNode>, IEnumerable, IEnumerator<XNode>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400000E")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400000F")]
		private XNode <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000010")]
		private int <>l__initialThreadId; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000011")]
		public XContainer <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000012")]
		private XNode <n>5__2; //Field offset: 0x30

		[Token(Token = "0x17000009")]
		private override XNode System.Collections.Generic.IEnumerator<System.Xml.Linq.XNode>.Current
		{
			[Address(RVA = "0x15476C8", Offset = "0x15476C8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000038")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700000A")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1547708", Offset = "0x1547708", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600003A")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x1545338", Offset = "0x1545338", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x6000035")]
		public <Nodes>d__18(int <>1__state) { }

		[Address(RVA = "0x1547638", Offset = "0x1547638", Length = "0x90")]
		[Token(Token = "0x6000037")]
		private override bool MoveNext() { }

		[Address(RVA = "0x1547710", Offset = "0x1547710", Length = "0x9C")]
		[DebuggerHidden]
		[Token(Token = "0x600003B")]
		private override IEnumerator<XNode> System.Collections.Generic.IEnumerable<System.Xml.Linq.XNode>.GetEnumerator() { }

		[Address(RVA = "0x15476C8", Offset = "0x15476C8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000038")]
		private override XNode System.Collections.Generic.IEnumerator<System.Xml.Linq.XNode>.get_Current() { }

		[Address(RVA = "0x15477AC", Offset = "0x15477AC", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600003C")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0x1547708", Offset = "0x1547708", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600003A")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x15476D0", Offset = "0x15476D0", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000039")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x1547634", Offset = "0x1547634", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000036")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x200000A")]
	private sealed class ContentReader
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000009")]
		private readonly NamespaceCache _eCache; //Field offset: 0x10
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400000A")]
		private readonly NamespaceCache _aCache; //Field offset: 0x20
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400000B")]
		private readonly IXmlLineInfo _lineInfo; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400000C")]
		private XContainer _currentContainer; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400000D")]
		private string _baseUri; //Field offset: 0x40

		[Address(RVA = "0x1545B04", Offset = "0x1545B04", Length = "0x28")]
		[Token(Token = "0x6000031")]
		public ContentReader(XContainer rootContainer) { }

		[Address(RVA = "0x1546238", Offset = "0x1546238", Length = "0xA8")]
		[Token(Token = "0x6000032")]
		public ContentReader(XContainer rootContainer, XmlReader r, LoadOptions o) { }

		[Address(RVA = "0x1545B2C", Offset = "0x1545B2C", Length = "0x5E4")]
		[Token(Token = "0x6000033")]
		public bool ReadContentFrom(XContainer rootContainer, XmlReader r) { }

		[Address(RVA = "0x15462E0", Offset = "0x15462E0", Length = "0xC08")]
		[Token(Token = "0x6000034")]
		public bool ReadContentFrom(XContainer rootContainer, XmlReader r, LoadOptions o) { }

	}

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000008")]
	internal object content; //Field offset: 0x28

	[Token(Token = "0x17000008")]
	public XNode LastNode
	{
		[Address(RVA = "0x1544640", Offset = "0x1544640", Length = "0x130")]
		[Token(Token = "0x600001C")]
		 get { } //Length: 304
	}

	[Address(RVA = "0x154445C", Offset = "0x154445C", Length = "0x8")]
	[Token(Token = "0x600001A")]
	internal XContainer() { }

	[Address(RVA = "0x1544464", Offset = "0x1544464", Length = "0x128")]
	[Token(Token = "0x600001B")]
	internal XContainer(XContainer other) { }

	[Address(RVA = "0x1544770", Offset = "0x1544770", Length = "0x3E0")]
	[Token(Token = "0x600001D")]
	public void Add(object content) { }

	[Address(RVA = "0x154536C", Offset = "0x154536C", Length = "0x4")]
	[Token(Token = "0x600001F")]
	internal override void AddAttribute(XAttribute a) { }

	[Address(RVA = "0x1545370", Offset = "0x1545370", Length = "0x4")]
	[Token(Token = "0x6000020")]
	internal override void AddAttributeSkipNotify(XAttribute a) { }

	[Address(RVA = "0x1544BC0", Offset = "0x1544BC0", Length = "0x3B8")]
	[Token(Token = "0x6000021")]
	internal void AddContentSkipNotify(object content) { }

	[Address(RVA = "0x1544F78", Offset = "0x1544F78", Length = "0x80")]
	[Token(Token = "0x6000022")]
	internal void AddNode(XNode n) { }

	[Address(RVA = "0x1545374", Offset = "0x1545374", Length = "0x80")]
	[Token(Token = "0x6000023")]
	internal void AddNodeSkipNotify(XNode n) { }

	[Address(RVA = "0x1544FF8", Offset = "0x1544FF8", Length = "0x250")]
	[Token(Token = "0x6000024")]
	internal void AddString(string s) { }

	[Address(RVA = "0x15453F4", Offset = "0x15453F4", Length = "0x144")]
	[Token(Token = "0x6000025")]
	internal void AddStringSkipNotify(string s) { }

	[Address(RVA = "0x15455D8", Offset = "0x15455D8", Length = "0x114")]
	[Token(Token = "0x6000026")]
	internal void AppendNode(XNode n) { }

	[Address(RVA = "0x154458C", Offset = "0x154458C", Length = "0xB4")]
	[Token(Token = "0x6000027")]
	internal void AppendNodeSkipNotify(XNode n) { }

	[Address(RVA = "0x1545934", Offset = "0x1545934", Length = "0xDC")]
	[Token(Token = "0x6000028")]
	internal virtual void AppendText(StringBuilder sb) { }

	[Address(RVA = "0x1545538", Offset = "0x1545538", Length = "0xA0")]
	[Token(Token = "0x6000029")]
	internal void ConvertTextToNode() { }

	[Address(RVA = "0x1544640", Offset = "0x1544640", Length = "0x130")]
	[Token(Token = "0x600001C")]
	public XNode get_LastNode() { }

	[Address(RVA = "0x1543368", Offset = "0x1543368", Length = "0x384")]
	[Token(Token = "0x600002A")]
	internal static string GetStringValue(object value) { }

	[Address(RVA = "0x15452C4", Offset = "0x15452C4", Length = "0x74")]
	[IteratorStateMachine(typeof(<Nodes>d__18))]
	[Token(Token = "0x600001E")]
	public IEnumerable<XNode> Nodes() { }

	[Address(RVA = "0x1545A10", Offset = "0x1545A10", Length = "0xF4")]
	[Token(Token = "0x600002B")]
	internal void ReadContentFrom(XmlReader r) { }

	[Address(RVA = "0x1546110", Offset = "0x1546110", Length = "0x128")]
	[Token(Token = "0x600002C")]
	internal void ReadContentFrom(XmlReader r, LoadOptions o) { }

	[Address(RVA = "0x1546EE8", Offset = "0x1546EE8", Length = "0x19C")]
	[Token(Token = "0x600002D")]
	internal void RemoveNode(XNode n) { }

	[Address(RVA = "0x1547084", Offset = "0x1547084", Length = "0x4")]
	[Token(Token = "0x600002E")]
	internal override void ValidateNode(XNode node, XNode previous) { }

	[Address(RVA = "0x1547088", Offset = "0x1547088", Length = "0x4")]
	[Token(Token = "0x600002F")]
	internal override void ValidateString(string s) { }

	[Address(RVA = "0x154708C", Offset = "0x154708C", Length = "0x140")]
	[Token(Token = "0x6000030")]
	internal void WriteContentTo(XmlWriter writer) { }

}


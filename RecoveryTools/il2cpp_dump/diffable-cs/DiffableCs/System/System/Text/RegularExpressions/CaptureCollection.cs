namespace System.Text.RegularExpressions;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(System.Text.RegularExpressions.CollectionDebuggerProxy`1<System.Text.RegularExpressions.Capture>))]
[DefaultMember("Item")]
[Token(Token = "0x200009A")]
public class CaptureCollection : IList<Capture>, ICollection<Capture>, IEnumerable<Capture>, IEnumerable, IReadOnlyList<Capture>, IReadOnlyCollection<Capture>, IList, ICollection
{
	[Token(Token = "0x200009B")]
	private sealed class Enumerator : IEnumerator<Capture>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400026C")]
		private readonly CaptureCollection _collection; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400026D")]
		private int _index; //Field offset: 0x18

		[Token(Token = "0x17000092")]
		public override Capture Current
		{
			[Address(RVA = "0x16E5554", Offset = "0x16E5554", Length = "0x74")]
			[Token(Token = "0x60002D2")]
			 get { } //Length: 116
		}

		[Token(Token = "0x17000093")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x16E55C8", Offset = "0x16E55C8", Length = "0x4")]
			[Token(Token = "0x60002D3")]
			private get { } //Length: 4
		}

		[Address(RVA = "0x16E49E4", Offset = "0x16E49E4", Length = "0x30")]
		[Token(Token = "0x60002D0")]
		internal Enumerator(CaptureCollection collection) { }

		[Address(RVA = "0x16E5554", Offset = "0x16E5554", Length = "0x74")]
		[Token(Token = "0x60002D2")]
		public override Capture get_Current() { }

		[Address(RVA = "0x16E5518", Offset = "0x16E5518", Length = "0x3C")]
		[Token(Token = "0x60002D1")]
		public override bool MoveNext() { }

		[Address(RVA = "0x16E55C8", Offset = "0x16E55C8", Length = "0x4")]
		[Token(Token = "0x60002D3")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x16E55CC", Offset = "0x16E55CC", Length = "0xC")]
		[Token(Token = "0x60002D4")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x16E55D8", Offset = "0x16E55D8", Length = "0x4")]
		[Token(Token = "0x60002D5")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000269")]
	private readonly Group _group; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400026A")]
	private readonly int _capcount; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400026B")]
	private Capture[] _captures; //Field offset: 0x20

	[Token(Token = "0x1700008B")]
	public override int Count
	{
		[Address(RVA = "0x16E48B0", Offset = "0x16E48B0", Length = "0x8")]
		[Token(Token = "0x60002B2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700008A")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0x16E48A8", Offset = "0x16E48A8", Length = "0x8")]
		[Token(Token = "0x60002B1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700008D")]
	public override bool IsSynchronized
	{
		[Address(RVA = "0x16E4BCC", Offset = "0x16E4BCC", Length = "0x8")]
		[Token(Token = "0x60002B8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700008C")]
	public override Capture Item
	{
		[Address(RVA = "0x16E48B8", Offset = "0x16E48B8", Length = "0x4")]
		[Token(Token = "0x60002B3")]
		 get { } //Length: 4
	}

	[Token(Token = "0x1700008E")]
	public override object SyncRoot
	{
		[Address(RVA = "0x16E4BD4", Offset = "0x16E4BD4", Length = "0x8")]
		[Token(Token = "0x60002B9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700008F")]
	private override Capture System.Collections.Generic.IList<System.Text.RegularExpressions.Capture>.Item
	{
		[Address(RVA = "0x16E4F3C", Offset = "0x16E4F3C", Length = "0x4")]
		[Token(Token = "0x60002BF")]
		private get { } //Length: 4
		[Address(RVA = "0x16E4F40", Offset = "0x16E4F40", Length = "0x4C")]
		[Token(Token = "0x60002C0")]
		private set { } //Length: 76
	}

	[Token(Token = "0x17000090")]
	private override bool System.Collections.IList.IsFixedSize
	{
		[Address(RVA = "0x16E53F0", Offset = "0x16E53F0", Length = "0x8")]
		[Token(Token = "0x60002CA")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000091")]
	private override object System.Collections.IList.Item
	{
		[Address(RVA = "0x16E5490", Offset = "0x16E5490", Length = "0x4")]
		[Token(Token = "0x60002CD")]
		private get { } //Length: 4
		[Address(RVA = "0x16E5494", Offset = "0x16E5494", Length = "0x4C")]
		[Token(Token = "0x60002CE")]
		private set { } //Length: 76
	}

	[Address(RVA = "0x16E54E0", Offset = "0x16E54E0", Length = "0x38")]
	[Token(Token = "0x60002CF")]
	internal CaptureCollection() { }

	[Address(RVA = "0x16E4C90", Offset = "0x16E4C90", Length = "0x164")]
	[Token(Token = "0x60002BB")]
	public override void CopyTo(Capture[] array, int arrayIndex) { }

	[Address(RVA = "0x16E4BDC", Offset = "0x16E4BDC", Length = "0xB4")]
	[Token(Token = "0x60002BA")]
	public override void CopyTo(Array array, int arrayIndex) { }

	[Address(RVA = "0x16E4A78", Offset = "0x16E4A78", Length = "0x154")]
	[Token(Token = "0x60002B7")]
	internal void ForceInitialized() { }

	[Address(RVA = "0x16E48B0", Offset = "0x16E48B0", Length = "0x8")]
	[Token(Token = "0x60002B2")]
	public override int get_Count() { }

	[Address(RVA = "0x16E48A8", Offset = "0x16E48A8", Length = "0x8")]
	[Token(Token = "0x60002B1")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0x16E4BCC", Offset = "0x16E4BCC", Length = "0x8")]
	[Token(Token = "0x60002B8")]
	public override bool get_IsSynchronized() { }

	[Address(RVA = "0x16E48B8", Offset = "0x16E48B8", Length = "0x4")]
	[Token(Token = "0x60002B3")]
	public override Capture get_Item(int i) { }

	[Address(RVA = "0x16E4BD4", Offset = "0x16E4BD4", Length = "0x8")]
	[Token(Token = "0x60002B9")]
	public override object get_SyncRoot() { }

	[Address(RVA = "0x16E48BC", Offset = "0x16E48BC", Length = "0xC4")]
	[Token(Token = "0x60002B6")]
	private Capture GetCapture(int i) { }

	[Address(RVA = "0x16E4980", Offset = "0x16E4980", Length = "0x64")]
	[Token(Token = "0x60002B4")]
	public override IEnumerator GetEnumerator() { }

	[Address(RVA = "0x16E4F8C", Offset = "0x16E4F8C", Length = "0x4C")]
	[Token(Token = "0x60002C1")]
	private override void System.Collections.Generic.ICollection<System.Text.RegularExpressions.Capture>.Add(Capture item) { }

	[Address(RVA = "0x16E4FD8", Offset = "0x16E4FD8", Length = "0x4C")]
	[Token(Token = "0x60002C2")]
	private override void System.Collections.Generic.ICollection<System.Text.RegularExpressions.Capture>.Clear() { }

	[Address(RVA = "0x16E5024", Offset = "0x16E5024", Length = "0xB4")]
	[Token(Token = "0x60002C3")]
	private override bool System.Collections.Generic.ICollection<System.Text.RegularExpressions.Capture>.Contains(Capture item) { }

	[Address(RVA = "0x16E50D8", Offset = "0x16E50D8", Length = "0x4C")]
	[Token(Token = "0x60002C4")]
	private override bool System.Collections.Generic.ICollection<System.Text.RegularExpressions.Capture>.Remove(Capture item) { }

	[Address(RVA = "0x16E4A14", Offset = "0x16E4A14", Length = "0x64")]
	[Token(Token = "0x60002B5")]
	private override IEnumerator<Capture> System.Collections.Generic.IEnumerable<System.Text.RegularExpressions.Capture>.GetEnumerator() { }

	[Address(RVA = "0x16E4F3C", Offset = "0x16E4F3C", Length = "0x4")]
	[Token(Token = "0x60002BF")]
	private override Capture System.Collections.Generic.IList<System.Text.RegularExpressions.Capture>.get_Item(int index) { }

	[Address(RVA = "0x16E4DF4", Offset = "0x16E4DF4", Length = "0xB0")]
	[Token(Token = "0x60002BC")]
	private override int System.Collections.Generic.IList<System.Text.RegularExpressions.Capture>.IndexOf(Capture item) { }

	[Address(RVA = "0x16E4EA4", Offset = "0x16E4EA4", Length = "0x4C")]
	[Token(Token = "0x60002BD")]
	private override void System.Collections.Generic.IList<System.Text.RegularExpressions.Capture>.Insert(int index, Capture item) { }

	[Address(RVA = "0x16E4EF0", Offset = "0x16E4EF0", Length = "0x4C")]
	[Token(Token = "0x60002BE")]
	private override void System.Collections.Generic.IList<System.Text.RegularExpressions.Capture>.RemoveAt(int index) { }

	[Address(RVA = "0x16E4F40", Offset = "0x16E4F40", Length = "0x4C")]
	[Token(Token = "0x60002C0")]
	private override void System.Collections.Generic.IList<System.Text.RegularExpressions.Capture>.set_Item(int index, Capture value) { }

	[Address(RVA = "0x16E5124", Offset = "0x16E5124", Length = "0x4C")]
	[Token(Token = "0x60002C5")]
	private override int System.Collections.IList.Add(object value) { }

	[Address(RVA = "0x16E5170", Offset = "0x16E5170", Length = "0x4C")]
	[Token(Token = "0x60002C6")]
	private override void System.Collections.IList.Clear() { }

	[Address(RVA = "0x16E51BC", Offset = "0x16E51BC", Length = "0xF4")]
	[Token(Token = "0x60002C7")]
	private override bool System.Collections.IList.Contains(object value) { }

	[Address(RVA = "0x16E53F0", Offset = "0x16E53F0", Length = "0x8")]
	[Token(Token = "0x60002CA")]
	private override bool System.Collections.IList.get_IsFixedSize() { }

	[Address(RVA = "0x16E5490", Offset = "0x16E5490", Length = "0x4")]
	[Token(Token = "0x60002CD")]
	private override object System.Collections.IList.get_Item(int index) { }

	[Address(RVA = "0x16E52B0", Offset = "0x16E52B0", Length = "0xF4")]
	[Token(Token = "0x60002C8")]
	private override int System.Collections.IList.IndexOf(object value) { }

	[Address(RVA = "0x16E53A4", Offset = "0x16E53A4", Length = "0x4C")]
	[Token(Token = "0x60002C9")]
	private override void System.Collections.IList.Insert(int index, object value) { }

	[Address(RVA = "0x16E53F8", Offset = "0x16E53F8", Length = "0x4C")]
	[Token(Token = "0x60002CB")]
	private override void System.Collections.IList.Remove(object value) { }

	[Address(RVA = "0x16E5444", Offset = "0x16E5444", Length = "0x4C")]
	[Token(Token = "0x60002CC")]
	private override void System.Collections.IList.RemoveAt(int index) { }

	[Address(RVA = "0x16E5494", Offset = "0x16E5494", Length = "0x4C")]
	[Token(Token = "0x60002CE")]
	private override void System.Collections.IList.set_Item(int index, object value) { }

}


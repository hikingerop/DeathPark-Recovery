namespace System.Text.RegularExpressions;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(System.Text.RegularExpressions.CollectionDebuggerProxy`1<System.Text.RegularExpressions.Match>))]
[DefaultMember("Item")]
[Token(Token = "0x20000A2")]
public class MatchCollection : IList<Match>, ICollection<Match>, IEnumerable<Match>, IEnumerable, IReadOnlyList<Match>, IReadOnlyCollection<Match>, IList, ICollection
{
	[Token(Token = "0x20000A3")]
	private sealed class Enumerator : IEnumerator<Match>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400028B")]
		private readonly MatchCollection _collection; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400028C")]
		private int _index; //Field offset: 0x18

		[Token(Token = "0x170000AB")]
		public override Match Current
		{
			[Address(RVA = "0x16E843C", Offset = "0x16E843C", Length = "0x68")]
			[Token(Token = "0x6000335")]
			 get { } //Length: 104
		}

		[Token(Token = "0x170000AC")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x16E84A4", Offset = "0x16E84A4", Length = "0x4")]
			[Token(Token = "0x6000336")]
			private get { } //Length: 4
		}

		[Address(RVA = "0x16E7B54", Offset = "0x16E7B54", Length = "0x30")]
		[Token(Token = "0x6000333")]
		internal Enumerator(MatchCollection collection) { }

		[Address(RVA = "0x16E843C", Offset = "0x16E843C", Length = "0x68")]
		[Token(Token = "0x6000335")]
		public override Match get_Current() { }

		[Address(RVA = "0x16E83EC", Offset = "0x16E83EC", Length = "0x50")]
		[Token(Token = "0x6000334")]
		public override bool MoveNext() { }

		[Address(RVA = "0x16E84A4", Offset = "0x16E84A4", Length = "0x4")]
		[Token(Token = "0x6000336")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x16E84A8", Offset = "0x16E84A8", Length = "0xC")]
		[Token(Token = "0x6000337")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x16E84B4", Offset = "0x16E84B4", Length = "0x4")]
		[Token(Token = "0x6000338")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000283")]
	private readonly Regex _regex; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000284")]
	private readonly List<Match> _matches; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000285")]
	private bool _done; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000286")]
	private readonly string _input; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000287")]
	private readonly int _beginning; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000288")]
	private readonly int _length; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000289")]
	private int _startat; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400028A")]
	private int _prevlen; //Field offset: 0x3C

	[Token(Token = "0x170000A4")]
	public override int Count
	{
		[Address(RVA = "0x16E7900", Offset = "0x16E7900", Length = "0x5C")]
		[Token(Token = "0x6000315")]
		 get { } //Length: 92
	}

	[Token(Token = "0x170000A3")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0x16E78F8", Offset = "0x16E78F8", Length = "0x8")]
		[Token(Token = "0x6000314")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000A6")]
	public override bool IsSynchronized
	{
		[Address(RVA = "0x16E7BE8", Offset = "0x16E7BE8", Length = "0x8")]
		[Token(Token = "0x600031B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000A5")]
	public override Match Item
	{
		[Address(RVA = "0x16E7970", Offset = "0x16E7970", Length = "0x60")]
		[Token(Token = "0x6000316")]
		 get { } //Length: 96
	}

	[Token(Token = "0x170000A7")]
	public override object SyncRoot
	{
		[Address(RVA = "0x16E7BF0", Offset = "0x16E7BF0", Length = "0x4")]
		[Token(Token = "0x600031C")]
		 get { } //Length: 4
	}

	[Token(Token = "0x170000A8")]
	private override Match System.Collections.Generic.IList<System.Text.RegularExpressions.Match>.Item
	{
		[Address(RVA = "0x16E7E40", Offset = "0x16E7E40", Length = "0x10")]
		[Token(Token = "0x6000322")]
		private get { } //Length: 16
		[Address(RVA = "0x16E7E50", Offset = "0x16E7E50", Length = "0x4C")]
		[Token(Token = "0x6000323")]
		private set { } //Length: 76
	}

	[Token(Token = "0x170000A9")]
	private override bool System.Collections.IList.IsFixedSize
	{
		[Address(RVA = "0x16E82B8", Offset = "0x16E82B8", Length = "0x8")]
		[Token(Token = "0x600032D")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170000AA")]
	private override object System.Collections.IList.Item
	{
		[Address(RVA = "0x16E8358", Offset = "0x16E8358", Length = "0x10")]
		[Token(Token = "0x6000330")]
		private get { } //Length: 16
		[Address(RVA = "0x16E8368", Offset = "0x16E8368", Length = "0x4C")]
		[Token(Token = "0x6000331")]
		private set { } //Length: 76
	}

	[Address(RVA = "0x16E77CC", Offset = "0x16E77CC", Length = "0x12C")]
	[Token(Token = "0x6000313")]
	internal MatchCollection(Regex regex, string input, int beginning, int length, int startat) { }

	[Address(RVA = "0x16E83B4", Offset = "0x16E83B4", Length = "0x38")]
	[Token(Token = "0x6000332")]
	internal MatchCollection() { }

	[Address(RVA = "0x16E7BF4", Offset = "0x16E7BF4", Length = "0xCC")]
	[Token(Token = "0x600031D")]
	public override void CopyTo(Array array, int arrayIndex) { }

	[Address(RVA = "0x16E7CC0", Offset = "0x16E7CC0", Length = "0x7C")]
	[Token(Token = "0x600031E")]
	public override void CopyTo(Match[] array, int arrayIndex) { }

	[Address(RVA = "0x16E795C", Offset = "0x16E795C", Length = "0x14")]
	[Token(Token = "0x600031A")]
	private void EnsureInitialized() { }

	[Address(RVA = "0x16E7900", Offset = "0x16E7900", Length = "0x5C")]
	[Token(Token = "0x6000315")]
	public override int get_Count() { }

	[Address(RVA = "0x16E78F8", Offset = "0x16E78F8", Length = "0x8")]
	[Token(Token = "0x6000314")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0x16E7BE8", Offset = "0x16E7BE8", Length = "0x8")]
	[Token(Token = "0x600031B")]
	public override bool get_IsSynchronized() { }

	[Address(RVA = "0x16E7970", Offset = "0x16E7970", Length = "0x60")]
	[Token(Token = "0x6000316")]
	public override Match get_Item(int i) { }

	[Address(RVA = "0x16E7BF0", Offset = "0x16E7BF0", Length = "0x4")]
	[Token(Token = "0x600031C")]
	public override object get_SyncRoot() { }

	[Address(RVA = "0x16E7AF0", Offset = "0x16E7AF0", Length = "0x64")]
	[Token(Token = "0x6000317")]
	public override IEnumerator GetEnumerator() { }

	[Address(RVA = "0x16E79D0", Offset = "0x16E79D0", Length = "0x120")]
	[Token(Token = "0x6000319")]
	private Match GetMatch(int i) { }

	[Address(RVA = "0x16E7E9C", Offset = "0x16E7E9C", Length = "0x4C")]
	[Token(Token = "0x6000324")]
	private override void System.Collections.Generic.ICollection<System.Text.RegularExpressions.Match>.Add(Match item) { }

	[Address(RVA = "0x16E7EE8", Offset = "0x16E7EE8", Length = "0x4C")]
	[Token(Token = "0x6000325")]
	private override void System.Collections.Generic.ICollection<System.Text.RegularExpressions.Match>.Clear() { }

	[Address(RVA = "0x16E7F34", Offset = "0x16E7F34", Length = "0x6C")]
	[Token(Token = "0x6000326")]
	private override bool System.Collections.Generic.ICollection<System.Text.RegularExpressions.Match>.Contains(Match item) { }

	[Address(RVA = "0x16E7FA0", Offset = "0x16E7FA0", Length = "0x4C")]
	[Token(Token = "0x6000327")]
	private override bool System.Collections.Generic.ICollection<System.Text.RegularExpressions.Match>.Remove(Match item) { }

	[Address(RVA = "0x16E7B84", Offset = "0x16E7B84", Length = "0x64")]
	[Token(Token = "0x6000318")]
	private override IEnumerator<Match> System.Collections.Generic.IEnumerable<System.Text.RegularExpressions.Match>.GetEnumerator() { }

	[Address(RVA = "0x16E7E40", Offset = "0x16E7E40", Length = "0x10")]
	[Token(Token = "0x6000322")]
	private override Match System.Collections.Generic.IList<System.Text.RegularExpressions.Match>.get_Item(int index) { }

	[Address(RVA = "0x16E7D3C", Offset = "0x16E7D3C", Length = "0x6C")]
	[Token(Token = "0x600031F")]
	private override int System.Collections.Generic.IList<System.Text.RegularExpressions.Match>.IndexOf(Match item) { }

	[Address(RVA = "0x16E7DA8", Offset = "0x16E7DA8", Length = "0x4C")]
	[Token(Token = "0x6000320")]
	private override void System.Collections.Generic.IList<System.Text.RegularExpressions.Match>.Insert(int index, Match item) { }

	[Address(RVA = "0x16E7DF4", Offset = "0x16E7DF4", Length = "0x4C")]
	[Token(Token = "0x6000321")]
	private override void System.Collections.Generic.IList<System.Text.RegularExpressions.Match>.RemoveAt(int index) { }

	[Address(RVA = "0x16E7E50", Offset = "0x16E7E50", Length = "0x4C")]
	[Token(Token = "0x6000323")]
	private override void System.Collections.Generic.IList<System.Text.RegularExpressions.Match>.set_Item(int index, Match value) { }

	[Address(RVA = "0x16E7FEC", Offset = "0x16E7FEC", Length = "0x4C")]
	[Token(Token = "0x6000328")]
	private override int System.Collections.IList.Add(object value) { }

	[Address(RVA = "0x16E8038", Offset = "0x16E8038", Length = "0x4C")]
	[Token(Token = "0x6000329")]
	private override void System.Collections.IList.Clear() { }

	[Address(RVA = "0x16E8084", Offset = "0x16E8084", Length = "0xF4")]
	[Token(Token = "0x600032A")]
	private override bool System.Collections.IList.Contains(object value) { }

	[Address(RVA = "0x16E82B8", Offset = "0x16E82B8", Length = "0x8")]
	[Token(Token = "0x600032D")]
	private override bool System.Collections.IList.get_IsFixedSize() { }

	[Address(RVA = "0x16E8358", Offset = "0x16E8358", Length = "0x10")]
	[Token(Token = "0x6000330")]
	private override object System.Collections.IList.get_Item(int index) { }

	[Address(RVA = "0x16E8178", Offset = "0x16E8178", Length = "0xF4")]
	[Token(Token = "0x600032B")]
	private override int System.Collections.IList.IndexOf(object value) { }

	[Address(RVA = "0x16E826C", Offset = "0x16E826C", Length = "0x4C")]
	[Token(Token = "0x600032C")]
	private override void System.Collections.IList.Insert(int index, object value) { }

	[Address(RVA = "0x16E82C0", Offset = "0x16E82C0", Length = "0x4C")]
	[Token(Token = "0x600032E")]
	private override void System.Collections.IList.Remove(object value) { }

	[Address(RVA = "0x16E830C", Offset = "0x16E830C", Length = "0x4C")]
	[Token(Token = "0x600032F")]
	private override void System.Collections.IList.RemoveAt(int index) { }

	[Address(RVA = "0x16E8368", Offset = "0x16E8368", Length = "0x4C")]
	[Token(Token = "0x6000331")]
	private override void System.Collections.IList.set_Item(int index, object value) { }

}


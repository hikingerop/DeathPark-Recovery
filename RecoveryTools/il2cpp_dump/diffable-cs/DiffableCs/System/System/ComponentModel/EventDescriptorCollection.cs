namespace System.ComponentModel;

[DefaultMember("Item")]
[Token(Token = "0x2000122")]
public class EventDescriptorCollection : ICollection, IEnumerable, IList
{
	[Token(Token = "0x2000123")]
	private class ArraySubsetEnumerator : IEnumerator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004E6")]
		private readonly Array _array; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40004E7")]
		private readonly int _total; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40004E8")]
		private int _current; //Field offset: 0x1C

		[Token(Token = "0x17000162")]
		public override object Current
		{
			[Address(RVA = "0x171E270", Offset = "0x171E270", Length = "0x5C")]
			[Token(Token = "0x60006ED")]
			 get { } //Length: 92
		}

		[Address(RVA = "0x171DCD4", Offset = "0x171DCD4", Length = "0x34")]
		[Token(Token = "0x60006EA")]
		public ArraySubsetEnumerator(Array array, int count) { }

		[Address(RVA = "0x171E270", Offset = "0x171E270", Length = "0x5C")]
		[Token(Token = "0x60006ED")]
		public override object get_Current() { }

		[Address(RVA = "0x171E240", Offset = "0x171E240", Length = "0x24")]
		[Token(Token = "0x60006EB")]
		public override bool MoveNext() { }

		[Address(RVA = "0x171E264", Offset = "0x171E264", Length = "0xC")]
		[Token(Token = "0x60006EC")]
		public override void Reset() { }

	}

	[Token(Token = "0x40004E4")]
	public static readonly EventDescriptorCollection Empty; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004DE")]
	private EventDescriptor[] _events; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40004DF")]
	private String[] _namedSort; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40004E0")]
	private readonly IComparer _comparer; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40004E1")]
	private bool _eventsOwned; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x40004E2")]
	private bool _needSort; //Field offset: 0x29
	[FieldOffset(Offset = "0x2A")]
	[Token(Token = "0x40004E3")]
	private readonly bool _readOnly; //Field offset: 0x2A
	[CompilerGenerated]
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40004E5")]
	private int <Count>k__BackingField; //Field offset: 0x2C

	[Token(Token = "0x1700015A")]
	public private int Count
	{
		[Address(RVA = "0x171D3C0", Offset = "0x171D3C0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60006CA")]
		 get { } //Length: 8
		[Address(RVA = "0x171D3C8", Offset = "0x171D3C8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60006CB")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700015B")]
	public override EventDescriptor Item
	{
		[Address(RVA = "0x171D3D0", Offset = "0x171D3D0", Length = "0x84")]
		[Token(Token = "0x60006CC")]
		 get { } //Length: 132
	}

	[Token(Token = "0x1700015E")]
	private override int System.Collections.ICollection.Count
	{
		[Address(RVA = "0x171DD90", Offset = "0x171DD90", Length = "0x8")]
		[Token(Token = "0x60006DC")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700015C")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0x171DD80", Offset = "0x171DD80", Length = "0x8")]
		[Token(Token = "0x60006DA")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700015D")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0x171DD88", Offset = "0x171DD88", Length = "0x8")]
		[Token(Token = "0x60006DB")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000161")]
	private override bool System.Collections.IList.IsFixedSize
	{
		[Address(RVA = "0x171E1D4", Offset = "0x171E1D4", Length = "0x8")]
		[Token(Token = "0x60006E8")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000160")]
	private override bool System.Collections.IList.IsReadOnly
	{
		[Address(RVA = "0x171E1CC", Offset = "0x171E1CC", Length = "0x8")]
		[Token(Token = "0x60006E7")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700015F")]
	private override object System.Collections.IList.Item
	{
		[Address(RVA = "0x171DD9C", Offset = "0x171DD9C", Length = "0x10")]
		[Token(Token = "0x60006DE")]
		private get { } //Length: 16
		[Address(RVA = "0x171DDAC", Offset = "0x171DDAC", Length = "0x168")]
		[Token(Token = "0x60006DF")]
		private set { } //Length: 360
	}

	[Address(RVA = "0x171E1DC", Offset = "0x171E1DC", Length = "0x64")]
	[Token(Token = "0x60006E9")]
	private static EventDescriptorCollection() { }

	[Address(RVA = "0x171D2D4", Offset = "0x171D2D4", Length = "0xC8")]
	[Token(Token = "0x60006C8")]
	public EventDescriptorCollection(EventDescriptor[] events) { }

	[Address(RVA = "0x171D39C", Offset = "0x171D39C", Length = "0x24")]
	[Token(Token = "0x60006C9")]
	public EventDescriptorCollection(EventDescriptor[] events, bool readOnly) { }

	[Address(RVA = "0x171D500", Offset = "0x171D500", Length = "0xC8")]
	[Token(Token = "0x60006CD")]
	public int Add(EventDescriptor value) { }

	[Address(RVA = "0x171D6C8", Offset = "0x171D6C8", Length = "0x48")]
	[Token(Token = "0x60006CE")]
	public void Clear() { }

	[Address(RVA = "0x171D710", Offset = "0x171D710", Length = "0x18")]
	[Token(Token = "0x60006CF")]
	public bool Contains(EventDescriptor value) { }

	[Address(RVA = "0x171D454", Offset = "0x171D454", Length = "0xAC")]
	[Token(Token = "0x60006D1")]
	private void EnsureEventsOwned() { }

	[Address(RVA = "0x171D5C8", Offset = "0x171D5C8", Length = "0x100")]
	[Token(Token = "0x60006D2")]
	private void EnsureSize(int sizeNeeded) { }

	[Address(RVA = "0x171D3C0", Offset = "0x171D3C0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60006CA")]
	public int get_Count() { }

	[Address(RVA = "0x171D3D0", Offset = "0x171D3D0", Length = "0x84")]
	[Token(Token = "0x60006CC")]
	public override EventDescriptor get_Item(int index) { }

	[Address(RVA = "0x171DC40", Offset = "0x171DC40", Length = "0x94")]
	[Token(Token = "0x60006D7")]
	public IEnumerator GetEnumerator() { }

	[Address(RVA = "0x171D728", Offset = "0x171D728", Length = "0x60")]
	[Token(Token = "0x60006D3")]
	public int IndexOf(EventDescriptor value) { }

	[Address(RVA = "0x171DA44", Offset = "0x171DA44", Length = "0xE8")]
	[Token(Token = "0x60006D4")]
	public void Insert(int index, EventDescriptor value) { }

	[Address(RVA = "0x171DD08", Offset = "0x171DD08", Length = "0x78")]
	[Token(Token = "0x60006D9")]
	protected void InternalSort(IComparer sorter) { }

	[Address(RVA = "0x171D7C4", Offset = "0x171D7C4", Length = "0x280")]
	[Token(Token = "0x60006D8")]
	protected void InternalSort(String[] names) { }

	[Address(RVA = "0x171DB2C", Offset = "0x171DB2C", Length = "0x68")]
	[Token(Token = "0x60006D5")]
	public void Remove(EventDescriptor value) { }

	[Address(RVA = "0x171DB94", Offset = "0x171DB94", Length = "0xAC")]
	[Token(Token = "0x60006D6")]
	public void RemoveAt(int index) { }

	[Address(RVA = "0x171D3C8", Offset = "0x171D3C8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60006CB")]
	private void set_Count(int value) { }

	[Address(RVA = "0x171D788", Offset = "0x171D788", Length = "0x3C")]
	[Token(Token = "0x60006D0")]
	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	[Address(RVA = "0x171DD90", Offset = "0x171DD90", Length = "0x8")]
	[Token(Token = "0x60006DC")]
	private override int System.Collections.ICollection.get_Count() { }

	[Address(RVA = "0x171DD80", Offset = "0x171DD80", Length = "0x8")]
	[Token(Token = "0x60006DA")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0x171DD88", Offset = "0x171DD88", Length = "0x8")]
	[Token(Token = "0x60006DB")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

	[Address(RVA = "0x171DD98", Offset = "0x171DD98", Length = "0x4")]
	[Token(Token = "0x60006DD")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0x171DF14", Offset = "0x171DF14", Length = "0x84")]
	[Token(Token = "0x60006E0")]
	private override int System.Collections.IList.Add(object value) { }

	[Address(RVA = "0x171E028", Offset = "0x171E028", Length = "0x4")]
	[Token(Token = "0x60006E2")]
	private override void System.Collections.IList.Clear() { }

	[Address(RVA = "0x171DF98", Offset = "0x171DF98", Length = "0x90")]
	[Token(Token = "0x60006E1")]
	private override bool System.Collections.IList.Contains(object value) { }

	[Address(RVA = "0x171E1D4", Offset = "0x171E1D4", Length = "0x8")]
	[Token(Token = "0x60006E8")]
	private override bool System.Collections.IList.get_IsFixedSize() { }

	[Address(RVA = "0x171E1CC", Offset = "0x171E1CC", Length = "0x8")]
	[Token(Token = "0x60006E7")]
	private override bool System.Collections.IList.get_IsReadOnly() { }

	[Address(RVA = "0x171DD9C", Offset = "0x171DD9C", Length = "0x10")]
	[Token(Token = "0x60006DE")]
	private override object System.Collections.IList.get_Item(int index) { }

	[Address(RVA = "0x171E02C", Offset = "0x171E02C", Length = "0x84")]
	[Token(Token = "0x60006E3")]
	private override int System.Collections.IList.IndexOf(object value) { }

	[Address(RVA = "0x171E0B0", Offset = "0x171E0B0", Length = "0x94")]
	[Token(Token = "0x60006E4")]
	private override void System.Collections.IList.Insert(int index, object value) { }

	[Address(RVA = "0x171E144", Offset = "0x171E144", Length = "0x84")]
	[Token(Token = "0x60006E5")]
	private override void System.Collections.IList.Remove(object value) { }

	[Address(RVA = "0x171E1C8", Offset = "0x171E1C8", Length = "0x4")]
	[Token(Token = "0x60006E6")]
	private override void System.Collections.IList.RemoveAt(int index) { }

	[Address(RVA = "0x171DDAC", Offset = "0x171DDAC", Length = "0x168")]
	[Token(Token = "0x60006DF")]
	private override void System.Collections.IList.set_Item(int index, object value) { }

}


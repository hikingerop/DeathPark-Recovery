namespace System.Collections.ObjectModel;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ICollectionDebugView`1))]
[DefaultMember("Item")]
[Token(Token = "0x20005B2")]
public class ReadOnlyCollection : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection, IReadOnlyList<T>, IReadOnlyCollection<T>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017A4")]
	private IList<T> list; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017A5")]
	private object _syncRoot; //Field offset: 0x0

	[Token(Token = "0x170006B3")]
	public override int Count
	{
		[Address(RVA = "0x103F874", Offset = "0x103F874", Length = "0x8C")]
		[Token(Token = "0x6002AB6")]
		 get { } //Length: 140
	}

	[Token(Token = "0x170006B4")]
	public override T Item
	{
		[Address(RVA = "0x103F900", Offset = "0x103F900", Length = "0x134")]
		[Token(Token = "0x6002AB7")]
		 get { } //Length: 308
	}

	[Token(Token = "0x170006B5")]
	protected IList<T> Items
	{
		[Address(RVA = "0x103FE10", Offset = "0x103FE10", Length = "0x8")]
		[Token(Token = "0x6002ABC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170006B6")]
	private override bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		[Address(RVA = "0x103FE18", Offset = "0x103FE18", Length = "0x8")]
		[Token(Token = "0x6002ABD")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170006B7")]
	private override T System.Collections.Generic.IList<T>.Item
	{
		[Address(RVA = "0x103FE20", Offset = "0x103FE20", Length = "0x134")]
		[Token(Token = "0x6002ABE")]
		private get { } //Length: 308
		[Address(RVA = "0x103FF54", Offset = "0x103FF54", Length = "0xC")]
		[Token(Token = "0x6002ABF")]
		private set { } //Length: 12
	}

	[Token(Token = "0x170006B8")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0x104004C", Offset = "0x104004C", Length = "0x8")]
		[Token(Token = "0x6002AC6")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170006B9")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0x1040054", Offset = "0x1040054", Length = "0x100")]
		[Token(Token = "0x6002AC7")]
		private get { } //Length: 256
	}

	[Token(Token = "0x170006BA")]
	private override bool System.Collections.IList.IsFixedSize
	{
		[Address(RVA = "0x1040714", Offset = "0x1040714", Length = "0x8")]
		[Token(Token = "0x6002AC9")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170006BB")]
	private override bool System.Collections.IList.IsReadOnly
	{
		[Address(RVA = "0x104071C", Offset = "0x104071C", Length = "0x8")]
		[Token(Token = "0x6002ACA")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170006BC")]
	private override object System.Collections.IList.Item
	{
		[Address(RVA = "0x1040724", Offset = "0x1040724", Length = "0x138")]
		[Token(Token = "0x6002ACB")]
		private get { } //Length: 312
		[Address(RVA = "0x104085C", Offset = "0x104085C", Length = "0xC")]
		[Token(Token = "0x6002ACC")]
		private set { } //Length: 12
	}

	[Address(RVA = "0x103F83C", Offset = "0x103F83C", Length = "0x38")]
	[Token(Token = "0x6002AB5")]
	public ReadOnlyCollection`1(IList<T> list) { }

	[Address(RVA = "0x103FA34", Offset = "0x103FA34", Length = "0x158")]
	[Token(Token = "0x6002AB8")]
	public override bool Contains(T value) { }

	[Address(RVA = "0x103FB8C", Offset = "0x103FB8C", Length = "0xA8")]
	[Token(Token = "0x6002AB9")]
	public override void CopyTo(T[] array, int index) { }

	[Address(RVA = "0x103F874", Offset = "0x103F874", Length = "0x8C")]
	[Token(Token = "0x6002AB6")]
	public override int get_Count() { }

	[Address(RVA = "0x103F900", Offset = "0x103F900", Length = "0x134")]
	[Token(Token = "0x6002AB7")]
	public override T get_Item(int index) { }

	[Address(RVA = "0x103FE10", Offset = "0x103FE10", Length = "0x8")]
	[Token(Token = "0x6002ABC")]
	protected IList<T> get_Items() { }

	[Address(RVA = "0x103FC34", Offset = "0x103FC34", Length = "0x8C")]
	[Token(Token = "0x6002ABA")]
	public override IEnumerator<T> GetEnumerator() { }

	[Address(RVA = "0x103FCC0", Offset = "0x103FCC0", Length = "0x150")]
	[Token(Token = "0x6002ABB")]
	public override int IndexOf(T value) { }

	[Address(RVA = "0x1040890", Offset = "0x1040890", Length = "0x130")]
	[Token(Token = "0x6002ACF")]
	private static bool IsCompatibleObject(object value) { }

	[Address(RVA = "0x103FF60", Offset = "0x103FF60", Length = "0xC")]
	[Token(Token = "0x6002AC0")]
	private override void System.Collections.Generic.ICollection<T>.Add(T value) { }

	[Address(RVA = "0x103FF6C", Offset = "0x103FF6C", Length = "0xC")]
	[Token(Token = "0x6002AC1")]
	private override void System.Collections.Generic.ICollection<T>.Clear() { }

	[Address(RVA = "0x103FE18", Offset = "0x103FE18", Length = "0x8")]
	[Token(Token = "0x6002ABD")]
	private override bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	[Address(RVA = "0x103FF84", Offset = "0x103FF84", Length = "0x1C")]
	[Token(Token = "0x6002AC3")]
	private override bool System.Collections.Generic.ICollection<T>.Remove(T value) { }

	[Address(RVA = "0x103FE20", Offset = "0x103FE20", Length = "0x134")]
	[Token(Token = "0x6002ABE")]
	private override T System.Collections.Generic.IList<T>.get_Item(int index) { }

	[Address(RVA = "0x103FF78", Offset = "0x103FF78", Length = "0xC")]
	[Token(Token = "0x6002AC2")]
	private override void System.Collections.Generic.IList<T>.Insert(int index, T value) { }

	[Address(RVA = "0x103FFA0", Offset = "0x103FFA0", Length = "0xC")]
	[Token(Token = "0x6002AC4")]
	private override void System.Collections.Generic.IList<T>.RemoveAt(int index) { }

	[Address(RVA = "0x103FF54", Offset = "0x103FF54", Length = "0xC")]
	[Token(Token = "0x6002ABF")]
	private override void System.Collections.Generic.IList<T>.set_Item(int index, T value) { }

	[Address(RVA = "0x1040154", Offset = "0x1040154", Length = "0x5C0")]
	[Token(Token = "0x6002AC8")]
	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	[Address(RVA = "0x104004C", Offset = "0x104004C", Length = "0x8")]
	[Token(Token = "0x6002AC6")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0x1040054", Offset = "0x1040054", Length = "0x100")]
	[Token(Token = "0x6002AC7")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

	[Address(RVA = "0x103FFAC", Offset = "0x103FFAC", Length = "0xA0")]
	[Token(Token = "0x6002AC5")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0x1040868", Offset = "0x1040868", Length = "0x1C")]
	[Token(Token = "0x6002ACD")]
	private override int System.Collections.IList.Add(object value) { }

	[Address(RVA = "0x1040884", Offset = "0x1040884", Length = "0xC")]
	[Token(Token = "0x6002ACE")]
	private override void System.Collections.IList.Clear() { }

	[Address(RVA = "0x10409C0", Offset = "0x10409C0", Length = "0x11C")]
	[Token(Token = "0x6002AD0")]
	private override bool System.Collections.IList.Contains(object value) { }

	[Address(RVA = "0x1040714", Offset = "0x1040714", Length = "0x8")]
	[Token(Token = "0x6002AC9")]
	private override bool System.Collections.IList.get_IsFixedSize() { }

	[Address(RVA = "0x104071C", Offset = "0x104071C", Length = "0x8")]
	[Token(Token = "0x6002ACA")]
	private override bool System.Collections.IList.get_IsReadOnly() { }

	[Address(RVA = "0x1040724", Offset = "0x1040724", Length = "0x138")]
	[Token(Token = "0x6002ACB")]
	private override object System.Collections.IList.get_Item(int index) { }

	[Address(RVA = "0x1040ADC", Offset = "0x1040ADC", Length = "0x118")]
	[Token(Token = "0x6002AD1")]
	private override int System.Collections.IList.IndexOf(object value) { }

	[Address(RVA = "0x1040BF4", Offset = "0x1040BF4", Length = "0xC")]
	[Token(Token = "0x6002AD2")]
	private override void System.Collections.IList.Insert(int index, object value) { }

	[Address(RVA = "0x1040C00", Offset = "0x1040C00", Length = "0xC")]
	[Token(Token = "0x6002AD3")]
	private override void System.Collections.IList.Remove(object value) { }

	[Address(RVA = "0x1040C0C", Offset = "0x1040C0C", Length = "0xC")]
	[Token(Token = "0x6002AD4")]
	private override void System.Collections.IList.RemoveAt(int index) { }

	[Address(RVA = "0x104085C", Offset = "0x104085C", Length = "0xC")]
	[Token(Token = "0x6002ACC")]
	private override void System.Collections.IList.set_Item(int index, object value) { }

}


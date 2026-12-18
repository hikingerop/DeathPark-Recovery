namespace System.Collections;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(SortedListDebugView))]
[DefaultMember("Item")]
[Token(Token = "0x200058C")]
public class SortedList : IDictionary, ICollection, IEnumerable, ICloneable
{
	[DefaultMember("Item")]
	[Token(Token = "0x200058F")]
	[TypeForwardedFrom("mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
	private class KeyList : IList, ICollection, IEnumerable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400173D")]
		private SortedList sortedList; //Field offset: 0x10

		[Token(Token = "0x1700064A")]
		public override int Count
		{
			[Address(RVA = "0x124B174", Offset = "0x124B174", Length = "0x18")]
			[Token(Token = "0x600292D")]
			 get { } //Length: 24
		}

		[Token(Token = "0x1700064C")]
		public override bool IsFixedSize
		{
			[Address(RVA = "0x124B194", Offset = "0x124B194", Length = "0x8")]
			[Token(Token = "0x600292F")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700064B")]
		public override bool IsReadOnly
		{
			[Address(RVA = "0x124B18C", Offset = "0x124B18C", Length = "0x8")]
			[Token(Token = "0x600292E")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700064D")]
		public override bool IsSynchronized
		{
			[Address(RVA = "0x124B19C", Offset = "0x124B19C", Length = "0x20")]
			[Token(Token = "0x6002930")]
			 get { } //Length: 32
		}

		[Token(Token = "0x1700064F")]
		public override object Item
		{
			[Address(RVA = "0x124B3AC", Offset = "0x124B3AC", Length = "0x20")]
			[Token(Token = "0x6002937")]
			 get { } //Length: 32
			[Address(RVA = "0x124B3CC", Offset = "0x124B3CC", Length = "0x4C")]
			[Token(Token = "0x6002938")]
			 set { } //Length: 76
		}

		[Token(Token = "0x1700064E")]
		public override object SyncRoot
		{
			[Address(RVA = "0x124B1BC", Offset = "0x124B1BC", Length = "0x20")]
			[Token(Token = "0x6002931")]
			 get { } //Length: 32
		}

		[Address(RVA = "0x1249628", Offset = "0x1249628", Length = "0x28")]
		[Token(Token = "0x600292C")]
		internal KeyList(SortedList sortedList) { }

		[Address(RVA = "0x124B1DC", Offset = "0x124B1DC", Length = "0x4C")]
		[Token(Token = "0x6002932")]
		public override int Add(object key) { }

		[Address(RVA = "0x124B228", Offset = "0x124B228", Length = "0x4C")]
		[Token(Token = "0x6002933")]
		public override void Clear() { }

		[Address(RVA = "0x124B274", Offset = "0x124B274", Length = "0x20")]
		[Token(Token = "0x6002934")]
		public override bool Contains(object key) { }

		[Address(RVA = "0x124B294", Offset = "0x124B294", Length = "0xCC")]
		[Token(Token = "0x6002935")]
		public override void CopyTo(Array array, int arrayIndex) { }

		[Address(RVA = "0x124B174", Offset = "0x124B174", Length = "0x18")]
		[Token(Token = "0x600292D")]
		public override int get_Count() { }

		[Address(RVA = "0x124B194", Offset = "0x124B194", Length = "0x8")]
		[Token(Token = "0x600292F")]
		public override bool get_IsFixedSize() { }

		[Address(RVA = "0x124B18C", Offset = "0x124B18C", Length = "0x8")]
		[Token(Token = "0x600292E")]
		public override bool get_IsReadOnly() { }

		[Address(RVA = "0x124B19C", Offset = "0x124B19C", Length = "0x20")]
		[Token(Token = "0x6002930")]
		public override bool get_IsSynchronized() { }

		[Address(RVA = "0x124B3AC", Offset = "0x124B3AC", Length = "0x20")]
		[Token(Token = "0x6002937")]
		public override object get_Item(int index) { }

		[Address(RVA = "0x124B1BC", Offset = "0x124B1BC", Length = "0x20")]
		[Token(Token = "0x6002931")]
		public override object get_SyncRoot() { }

		[Address(RVA = "0x124B418", Offset = "0x124B418", Length = "0x8C")]
		[Token(Token = "0x6002939")]
		public override IEnumerator GetEnumerator() { }

		[Address(RVA = "0x124B4A4", Offset = "0x124B4A4", Length = "0xC8")]
		[Token(Token = "0x600293A")]
		public override int IndexOf(object key) { }

		[Address(RVA = "0x124B360", Offset = "0x124B360", Length = "0x4C")]
		[Token(Token = "0x6002936")]
		public override void Insert(int index, object value) { }

		[Address(RVA = "0x124B56C", Offset = "0x124B56C", Length = "0x4C")]
		[Token(Token = "0x600293B")]
		public override void Remove(object key) { }

		[Address(RVA = "0x124B5B8", Offset = "0x124B5B8", Length = "0x4C")]
		[Token(Token = "0x600293C")]
		public override void RemoveAt(int index) { }

		[Address(RVA = "0x124B3CC", Offset = "0x124B3CC", Length = "0x4C")]
		[Token(Token = "0x6002938")]
		public override void set_Item(int index, object value) { }

	}

	[Token(Token = "0x2000591")]
	public class SortedListDebugView
	{

	}

	[Token(Token = "0x200058E")]
	private class SortedListEnumerator : IDictionaryEnumerator, IEnumerator, ICloneable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001734")]
		private SortedList _sortedList; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001735")]
		private object _key; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001736")]
		private object _value; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001737")]
		private int _index; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4001738")]
		private int _startIndex; //Field offset: 0x2C
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4001739")]
		private int _endIndex; //Field offset: 0x30
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400173A")]
		private int _version; //Field offset: 0x34
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400173B")]
		private bool _current; //Field offset: 0x38
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400173C")]
		private int _getObjectRetType; //Field offset: 0x3C

		[Token(Token = "0x17000648")]
		public override object Current
		{
			[Address(RVA = "0x124AF88", Offset = "0x124AF88", Length = "0xD0")]
			[Token(Token = "0x6002929")]
			 get { } //Length: 208
		}

		[Token(Token = "0x17000647")]
		public override DictionaryEntry Entry
		{
			[Address(RVA = "0x124AEE8", Offset = "0x124AEE8", Length = "0xA0")]
			[Token(Token = "0x6002928")]
			 get { } //Length: 160
		}

		[Token(Token = "0x17000646")]
		public override object Key
		{
			[Address(RVA = "0x124AD64", Offset = "0x124AD64", Length = "0x9C")]
			[Token(Token = "0x6002926")]
			 get { } //Length: 156
		}

		[Token(Token = "0x17000649")]
		public override object Value
		{
			[Address(RVA = "0x124B058", Offset = "0x124B058", Length = "0x9C")]
			[Token(Token = "0x600292A")]
			 get { } //Length: 156
		}

		[Address(RVA = "0x1249440", Offset = "0x1249440", Length = "0x60")]
		[Token(Token = "0x6002924")]
		internal SortedListEnumerator(SortedList sortedList, int index, int count, int getObjRetType) { }

		[Address(RVA = "0x124AD5C", Offset = "0x124AD5C", Length = "0x8")]
		[Token(Token = "0x6002925")]
		public override object Clone() { }

		[Address(RVA = "0x124AF88", Offset = "0x124AF88", Length = "0xD0")]
		[Token(Token = "0x6002929")]
		public override object get_Current() { }

		[Address(RVA = "0x124AEE8", Offset = "0x124AEE8", Length = "0xA0")]
		[Token(Token = "0x6002928")]
		public override DictionaryEntry get_Entry() { }

		[Address(RVA = "0x124AD64", Offset = "0x124AD64", Length = "0x9C")]
		[Token(Token = "0x6002926")]
		public override object get_Key() { }

		[Address(RVA = "0x124B058", Offset = "0x124B058", Length = "0x9C")]
		[Token(Token = "0x600292A")]
		public override object get_Value() { }

		[Address(RVA = "0x124AE00", Offset = "0x124AE00", Length = "0xE8")]
		[Token(Token = "0x6002927")]
		public override bool MoveNext() { }

		[Address(RVA = "0x124B0F4", Offset = "0x124B0F4", Length = "0x80")]
		[Token(Token = "0x600292B")]
		public override void Reset() { }

	}

	[DefaultMember("Item")]
	[Token(Token = "0x200058D")]
	private class SyncSortedList : SortedList
	{
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4001732")]
		private SortedList _list; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4001733")]
		private object _root; //Field offset: 0x50

		[Token(Token = "0x17000641")]
		public virtual int Count
		{
			[Address(RVA = "0x1249BB4", Offset = "0x1249BB4", Length = "0xE4")]
			[Token(Token = "0x600290E")]
			 get { } //Length: 228
		}

		[Token(Token = "0x17000643")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1249CA0", Offset = "0x1249CA0", Length = "0x20")]
			[Token(Token = "0x6002910")]
			 get { } //Length: 32
		}

		[Token(Token = "0x17000644")]
		public virtual bool IsSynchronized
		{
			[Address(RVA = "0x1249CC0", Offset = "0x1249CC0", Length = "0x8")]
			[Token(Token = "0x6002911")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000645")]
		public virtual object Item
		{
			[Address(RVA = "0x1249CC8", Offset = "0x1249CC8", Length = "0xEC")]
			[Token(Token = "0x6002912")]
			 get { } //Length: 236
			[Address(RVA = "0x1249DB4", Offset = "0x1249DB4", Length = "0xE8")]
			[Token(Token = "0x6002913")]
			 set { } //Length: 232
		}

		[Token(Token = "0x17000642")]
		public virtual object SyncRoot
		{
			[Address(RVA = "0x1249C98", Offset = "0x1249C98", Length = "0x8")]
			[Token(Token = "0x600290F")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1249B64", Offset = "0x1249B64", Length = "0x50")]
		[Token(Token = "0x600290D")]
		internal SyncSortedList(SortedList list) { }

		[Address(RVA = "0x1249E9C", Offset = "0x1249E9C", Length = "0xE8")]
		[Token(Token = "0x6002914")]
		public virtual void Add(object key, object value) { }

		[Address(RVA = "0x1249F84", Offset = "0x1249F84", Length = "0xD0")]
		[Token(Token = "0x6002915")]
		public virtual void Clear() { }

		[Address(RVA = "0x124A054", Offset = "0x124A054", Length = "0xE4")]
		[Token(Token = "0x6002916")]
		public virtual object Clone() { }

		[Address(RVA = "0x124A138", Offset = "0x124A138", Length = "0xEC")]
		[Token(Token = "0x6002917")]
		public virtual bool Contains(object key) { }

		[Address(RVA = "0x124A224", Offset = "0x124A224", Length = "0xEC")]
		[Token(Token = "0x6002918")]
		public virtual bool ContainsKey(object key) { }

		[Address(RVA = "0x124A310", Offset = "0x124A310", Length = "0xEC")]
		[Token(Token = "0x6002919")]
		public virtual bool ContainsValue(object key) { }

		[Address(RVA = "0x124A3FC", Offset = "0x124A3FC", Length = "0xE8")]
		[Token(Token = "0x600291A")]
		public virtual void CopyTo(Array array, int index) { }

		[Address(RVA = "0x1249BB4", Offset = "0x1249BB4", Length = "0xE4")]
		[Token(Token = "0x600290E")]
		public virtual int get_Count() { }

		[Address(RVA = "0x1249CA0", Offset = "0x1249CA0", Length = "0x20")]
		[Token(Token = "0x6002910")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1249CC0", Offset = "0x1249CC0", Length = "0x8")]
		[Token(Token = "0x6002911")]
		public virtual bool get_IsSynchronized() { }

		[Address(RVA = "0x1249CC8", Offset = "0x1249CC8", Length = "0xEC")]
		[Token(Token = "0x6002912")]
		public virtual object get_Item(object key) { }

		[Address(RVA = "0x1249C98", Offset = "0x1249C98", Length = "0x8")]
		[Token(Token = "0x600290F")]
		public virtual object get_SyncRoot() { }

		[Address(RVA = "0x124A4E4", Offset = "0x124A4E4", Length = "0xEC")]
		[Token(Token = "0x600291B")]
		public virtual object GetByIndex(int index) { }

		[Address(RVA = "0x124A5D0", Offset = "0x124A5D0", Length = "0xE4")]
		[Token(Token = "0x600291C")]
		public virtual IDictionaryEnumerator GetEnumerator() { }

		[Address(RVA = "0x124A6B4", Offset = "0x124A6B4", Length = "0xEC")]
		[Token(Token = "0x600291D")]
		public virtual object GetKey(int index) { }

		[Address(RVA = "0x124A7A0", Offset = "0x124A7A0", Length = "0xE4")]
		[Token(Token = "0x600291E")]
		public virtual IList GetKeyList() { }

		[Address(RVA = "0x124A884", Offset = "0x124A884", Length = "0xE4")]
		[Token(Token = "0x600291F")]
		public virtual IList GetValueList() { }

		[Address(RVA = "0x124A968", Offset = "0x124A968", Length = "0x150")]
		[Token(Token = "0x6002920")]
		public virtual int IndexOfKey(object key) { }

		[Address(RVA = "0x124AAB8", Offset = "0x124AAB8", Length = "0xEC")]
		[Token(Token = "0x6002921")]
		public virtual int IndexOfValue(object value) { }

		[Address(RVA = "0x124AC80", Offset = "0x124AC80", Length = "0xDC")]
		[Token(Token = "0x6002923")]
		public virtual void Remove(object key) { }

		[Address(RVA = "0x124ABA4", Offset = "0x124ABA4", Length = "0xDC")]
		[Token(Token = "0x6002922")]
		public virtual void RemoveAt(int index) { }

		[Address(RVA = "0x1249DB4", Offset = "0x1249DB4", Length = "0xE8")]
		[Token(Token = "0x6002913")]
		public virtual void set_Item(object key, object value) { }

	}

	[DefaultMember("Item")]
	[Token(Token = "0x2000590")]
	[TypeForwardedFrom("mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
	private class ValueList : IList, ICollection, IEnumerable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400173E")]
		private SortedList sortedList; //Field offset: 0x10

		[Token(Token = "0x17000650")]
		public override int Count
		{
			[Address(RVA = "0x124B604", Offset = "0x124B604", Length = "0x18")]
			[Token(Token = "0x600293E")]
			 get { } //Length: 24
		}

		[Token(Token = "0x17000652")]
		public override bool IsFixedSize
		{
			[Address(RVA = "0x124B624", Offset = "0x124B624", Length = "0x8")]
			[Token(Token = "0x6002940")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000651")]
		public override bool IsReadOnly
		{
			[Address(RVA = "0x124B61C", Offset = "0x124B61C", Length = "0x8")]
			[Token(Token = "0x600293F")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000653")]
		public override bool IsSynchronized
		{
			[Address(RVA = "0x124B62C", Offset = "0x124B62C", Length = "0x20")]
			[Token(Token = "0x6002941")]
			 get { } //Length: 32
		}

		[Token(Token = "0x17000655")]
		public override object Item
		{
			[Address(RVA = "0x124B83C", Offset = "0x124B83C", Length = "0x20")]
			[Token(Token = "0x6002948")]
			 get { } //Length: 32
			[Address(RVA = "0x124B85C", Offset = "0x124B85C", Length = "0x4C")]
			[Token(Token = "0x6002949")]
			 set { } //Length: 76
		}

		[Token(Token = "0x17000654")]
		public override object SyncRoot
		{
			[Address(RVA = "0x124B64C", Offset = "0x124B64C", Length = "0x20")]
			[Token(Token = "0x6002942")]
			 get { } //Length: 32
		}

		[Address(RVA = "0x12496B8", Offset = "0x12496B8", Length = "0x28")]
		[Token(Token = "0x600293D")]
		internal ValueList(SortedList sortedList) { }

		[Address(RVA = "0x124B66C", Offset = "0x124B66C", Length = "0x4C")]
		[Token(Token = "0x6002943")]
		public override int Add(object key) { }

		[Address(RVA = "0x124B6B8", Offset = "0x124B6B8", Length = "0x4C")]
		[Token(Token = "0x6002944")]
		public override void Clear() { }

		[Address(RVA = "0x124B704", Offset = "0x124B704", Length = "0x20")]
		[Token(Token = "0x6002945")]
		public override bool Contains(object value) { }

		[Address(RVA = "0x124B724", Offset = "0x124B724", Length = "0xCC")]
		[Token(Token = "0x6002946")]
		public override void CopyTo(Array array, int arrayIndex) { }

		[Address(RVA = "0x124B604", Offset = "0x124B604", Length = "0x18")]
		[Token(Token = "0x600293E")]
		public override int get_Count() { }

		[Address(RVA = "0x124B624", Offset = "0x124B624", Length = "0x8")]
		[Token(Token = "0x6002940")]
		public override bool get_IsFixedSize() { }

		[Address(RVA = "0x124B61C", Offset = "0x124B61C", Length = "0x8")]
		[Token(Token = "0x600293F")]
		public override bool get_IsReadOnly() { }

		[Address(RVA = "0x124B62C", Offset = "0x124B62C", Length = "0x20")]
		[Token(Token = "0x6002941")]
		public override bool get_IsSynchronized() { }

		[Address(RVA = "0x124B83C", Offset = "0x124B83C", Length = "0x20")]
		[Token(Token = "0x6002948")]
		public override object get_Item(int index) { }

		[Address(RVA = "0x124B64C", Offset = "0x124B64C", Length = "0x20")]
		[Token(Token = "0x6002942")]
		public override object get_SyncRoot() { }

		[Address(RVA = "0x124B8A8", Offset = "0x124B8A8", Length = "0x8C")]
		[Token(Token = "0x600294A")]
		public override IEnumerator GetEnumerator() { }

		[Address(RVA = "0x124B934", Offset = "0x124B934", Length = "0x78")]
		[Token(Token = "0x600294B")]
		public override int IndexOf(object value) { }

		[Address(RVA = "0x124B7F0", Offset = "0x124B7F0", Length = "0x4C")]
		[Token(Token = "0x6002947")]
		public override void Insert(int index, object value) { }

		[Address(RVA = "0x124B9AC", Offset = "0x124B9AC", Length = "0x4C")]
		[Token(Token = "0x600294C")]
		public override void Remove(object value) { }

		[Address(RVA = "0x124B9F8", Offset = "0x124B9F8", Length = "0x4C")]
		[Token(Token = "0x600294D")]
		public override void RemoveAt(int index) { }

		[Address(RVA = "0x124B85C", Offset = "0x124B85C", Length = "0x4C")]
		[Token(Token = "0x6002949")]
		public override void set_Item(int index, object value) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400172A")]
	private Object[] keys; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400172B")]
	private Object[] values; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400172C")]
	private int _size; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400172D")]
	private int version; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400172E")]
	private IComparer comparer; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400172F")]
	private KeyList keyList; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4001730")]
	private ValueList valueList; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4001731")]
	private object _syncRoot; //Field offset: 0x40

	[Token(Token = "0x17000639")]
	public override int Capacity
	{
		[Address(RVA = "0x1248C50", Offset = "0x1248C50", Length = "0x214")]
		[Token(Token = "0x60028F1")]
		 set { } //Length: 532
	}

	[Token(Token = "0x1700063A")]
	public override int Count
	{
		[Address(RVA = "0x1248E64", Offset = "0x1248E64", Length = "0x8")]
		[Token(Token = "0x60028F2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700063D")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0x1248E8C", Offset = "0x1248E8C", Length = "0x8")]
		[Token(Token = "0x60028F5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700063E")]
	public override bool IsSynchronized
	{
		[Address(RVA = "0x1248E94", Offset = "0x1248E94", Length = "0x8")]
		[Token(Token = "0x60028F6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000640")]
	public override object Item
	{
		[Address(RVA = "0x12496E0", Offset = "0x12496E0", Length = "0x50")]
		[Token(Token = "0x6002905")]
		 get { } //Length: 80
		[Address(RVA = "0x1249730", Offset = "0x1249730", Length = "0x120")]
		[Token(Token = "0x6002906")]
		 set { } //Length: 288
	}

	[Token(Token = "0x1700063B")]
	public override ICollection Keys
	{
		[Address(RVA = "0x1248E6C", Offset = "0x1248E6C", Length = "0x10")]
		[Token(Token = "0x60028F3")]
		 get { } //Length: 16
	}

	[Token(Token = "0x1700063F")]
	public override object SyncRoot
	{
		[Address(RVA = "0x1248E9C", Offset = "0x1248E9C", Length = "0x70")]
		[Token(Token = "0x60028F7")]
		 get { } //Length: 112
	}

	[Token(Token = "0x1700063C")]
	public override ICollection Values
	{
		[Address(RVA = "0x1248E7C", Offset = "0x1248E7C", Length = "0x10")]
		[Token(Token = "0x60028F4")]
		 get { } //Length: 16
	}

	[Address(RVA = "0x1248710", Offset = "0x1248710", Length = "0x1C")]
	[Token(Token = "0x60028EC")]
	public SortedList() { }

	[Address(RVA = "0x1248888", Offset = "0x1248888", Length = "0x140")]
	[Token(Token = "0x60028EE")]
	public SortedList(int initialCapacity) { }

	[Address(RVA = "0x12489C8", Offset = "0x12489C8", Length = "0x34")]
	[Token(Token = "0x60028EF")]
	public SortedList(IComparer comparer) { }

	[Address(RVA = "0x12489FC", Offset = "0x12489FC", Length = "0x124")]
	[Token(Token = "0x60028F0")]
	public override void Add(object key, object value) { }

	[Address(RVA = "0x1248F0C", Offset = "0x1248F0C", Length = "0x44")]
	[Token(Token = "0x60028F8")]
	public override void Clear() { }

	[Address(RVA = "0x1248F50", Offset = "0x1248F50", Length = "0xAC")]
	[Token(Token = "0x60028F9")]
	public override object Clone() { }

	[Address(RVA = "0x1248FFC", Offset = "0x1248FFC", Length = "0x24")]
	[Token(Token = "0x60028FA")]
	public override bool Contains(object key) { }

	[Address(RVA = "0x1249020", Offset = "0x1249020", Length = "0x24")]
	[Token(Token = "0x60028FB")]
	public override bool ContainsKey(object key) { }

	[Address(RVA = "0x1249044", Offset = "0x1249044", Length = "0x24")]
	[Token(Token = "0x60028FC")]
	public override bool ContainsValue(object value) { }

	[Address(RVA = "0x1249068", Offset = "0x1249068", Length = "0x270")]
	[Token(Token = "0x60028FD")]
	public override void CopyTo(Array array, int arrayIndex) { }

	[Address(RVA = "0x12492D8", Offset = "0x12492D8", Length = "0x48")]
	[Token(Token = "0x60028FE")]
	private void EnsureCapacity(int min) { }

	[Address(RVA = "0x1248E64", Offset = "0x1248E64", Length = "0x8")]
	[Token(Token = "0x60028F2")]
	public override int get_Count() { }

	[Address(RVA = "0x1248E8C", Offset = "0x1248E8C", Length = "0x8")]
	[Token(Token = "0x60028F5")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0x1248E94", Offset = "0x1248E94", Length = "0x8")]
	[Token(Token = "0x60028F6")]
	public override bool get_IsSynchronized() { }

	[Address(RVA = "0x12496E0", Offset = "0x12496E0", Length = "0x50")]
	[Token(Token = "0x6002905")]
	public override object get_Item(object key) { }

	[Address(RVA = "0x1248E6C", Offset = "0x1248E6C", Length = "0x10")]
	[Token(Token = "0x60028F3")]
	public override ICollection get_Keys() { }

	[Address(RVA = "0x1248E9C", Offset = "0x1248E9C", Length = "0x70")]
	[Token(Token = "0x60028F7")]
	public override object get_SyncRoot() { }

	[Address(RVA = "0x1248E7C", Offset = "0x1248E7C", Length = "0x10")]
	[Token(Token = "0x60028F4")]
	public override ICollection get_Values() { }

	[Address(RVA = "0x1249320", Offset = "0x1249320", Length = "0xB8")]
	[Token(Token = "0x60028FF")]
	public override object GetByIndex(int index) { }

	[Address(RVA = "0x12494A0", Offset = "0x12494A0", Length = "0x68")]
	[Token(Token = "0x6002901")]
	public override IDictionaryEnumerator GetEnumerator() { }

	[Address(RVA = "0x1249508", Offset = "0x1249508", Length = "0xB8")]
	[Token(Token = "0x6002902")]
	public override object GetKey(int index) { }

	[Address(RVA = "0x12495C0", Offset = "0x12495C0", Length = "0x68")]
	[Token(Token = "0x6002903")]
	public override IList GetKeyList() { }

	[Address(RVA = "0x1249650", Offset = "0x1249650", Length = "0x68")]
	[Token(Token = "0x6002904")]
	public override IList GetValueList() { }

	[Address(RVA = "0x1249850", Offset = "0x1249850", Length = "0x9C")]
	[Token(Token = "0x6002907")]
	public override int IndexOfKey(object key) { }

	[Address(RVA = "0x12498EC", Offset = "0x12498EC", Length = "0x60")]
	[Token(Token = "0x6002908")]
	public override int IndexOfValue(object value) { }

	[Address(RVA = "0x124872C", Offset = "0x124872C", Length = "0x15C")]
	[Token(Token = "0x60028ED")]
	private void Init() { }

	[Address(RVA = "0x1248B20", Offset = "0x1248B20", Length = "0x130")]
	[Token(Token = "0x6002909")]
	private void Insert(int index, object key, object value) { }

	[Address(RVA = "0x1249A80", Offset = "0x1249A80", Length = "0x40")]
	[Token(Token = "0x600290B")]
	public override void Remove(object key) { }

	[Address(RVA = "0x124994C", Offset = "0x124994C", Length = "0x134")]
	[Token(Token = "0x600290A")]
	public override void RemoveAt(int index) { }

	[Address(RVA = "0x1248C50", Offset = "0x1248C50", Length = "0x214")]
	[Token(Token = "0x60028F1")]
	public override void set_Capacity(int value) { }

	[Address(RVA = "0x1249730", Offset = "0x1249730", Length = "0x120")]
	[Token(Token = "0x6002906")]
	public override void set_Item(object key, object value) { }

	[Address(RVA = "0x1249AC0", Offset = "0x1249AC0", Length = "0xA4")]
	[Token(Token = "0x600290C")]
	public static SortedList Synchronized(SortedList list) { }

	[Address(RVA = "0x12493D8", Offset = "0x12493D8", Length = "0x68")]
	[Token(Token = "0x6002900")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}


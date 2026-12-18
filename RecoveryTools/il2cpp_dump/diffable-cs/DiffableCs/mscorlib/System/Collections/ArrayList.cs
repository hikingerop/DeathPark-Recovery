namespace System.Collections;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ArrayListDebugView))]
[DefaultMember("Item")]
[Token(Token = "0x2000597")]
public class ArrayList : IList, ICollection, IEnumerable, ICloneable
{
	[Token(Token = "0x200059B")]
	public class ArrayListDebugView
	{

	}

	[Token(Token = "0x200059A")]
	private sealed class ArrayListEnumeratorSimple : IEnumerator, ICloneable
	{
		[Token(Token = "0x400175A")]
		private static object s_dummyObject; //Field offset: 0x0
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001755")]
		private ArrayList _list; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001756")]
		private int _index; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001757")]
		private int _version; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001758")]
		private object _currentElement; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001759")]
		private bool _isArrayList; //Field offset: 0x28

		[Token(Token = "0x17000675")]
		public override object Current
		{
			[Address(RVA = "0x1250E9C", Offset = "0x1250E9C", Length = "0xCC")]
			[Token(Token = "0x60029CE")]
			 get { } //Length: 204
		}

		[Address(RVA = "0x1251034", Offset = "0x1251034", Length = "0x70")]
		[Token(Token = "0x60029D0")]
		private static ArrayListEnumeratorSimple() { }

		[Address(RVA = "0x124E0CC", Offset = "0x124E0CC", Length = "0x100")]
		[Token(Token = "0x60029CB")]
		internal ArrayListEnumeratorSimple(ArrayList list) { }

		[Address(RVA = "0x1250CB8", Offset = "0x1250CB8", Length = "0x8")]
		[Token(Token = "0x60029CC")]
		public override object Clone() { }

		[Address(RVA = "0x1250E9C", Offset = "0x1250E9C", Length = "0xCC")]
		[Token(Token = "0x60029CE")]
		public override object get_Current() { }

		[Address(RVA = "0x1250CC0", Offset = "0x1250CC0", Length = "0x1DC")]
		[Token(Token = "0x60029CD")]
		public override bool MoveNext() { }

		[Address(RVA = "0x1250F68", Offset = "0x1250F68", Length = "0xCC")]
		[Token(Token = "0x60029CF")]
		public override void Reset() { }

	}

	[DefaultMember("Item")]
	[Token(Token = "0x2000598")]
	private class IListWrapper : ArrayList
	{
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001753")]
		private IList _list; //Field offset: 0x28

		[Token(Token = "0x17000667")]
		public virtual int Capacity
		{
			[Address(RVA = "0x124EBB8", Offset = "0x124EBB8", Length = "0x90")]
			[Token(Token = "0x6002998")]
			 set { } //Length: 144
		}

		[Token(Token = "0x17000668")]
		public virtual int Count
		{
			[Address(RVA = "0x124EC48", Offset = "0x124EC48", Length = "0xA4")]
			[Token(Token = "0x6002999")]
			 get { } //Length: 164
		}

		[Token(Token = "0x1700066A")]
		public virtual bool IsFixedSize
		{
			[Address(RVA = "0x124ED90", Offset = "0x124ED90", Length = "0xA4")]
			[Token(Token = "0x600299B")]
			 get { } //Length: 164
		}

		[Token(Token = "0x17000669")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x124ECEC", Offset = "0x124ECEC", Length = "0xA4")]
			[Token(Token = "0x600299A")]
			 get { } //Length: 164
		}

		[Token(Token = "0x1700066B")]
		public virtual bool IsSynchronized
		{
			[Address(RVA = "0x124EE34", Offset = "0x124EE34", Length = "0xA4")]
			[Token(Token = "0x600299C")]
			 get { } //Length: 164
		}

		[Token(Token = "0x1700066C")]
		public virtual object Item
		{
			[Address(RVA = "0x124EED8", Offset = "0x124EED8", Length = "0xA8")]
			[Token(Token = "0x600299D")]
			 get { } //Length: 168
			[Address(RVA = "0x124EF80", Offset = "0x124EF80", Length = "0xCC")]
			[Token(Token = "0x600299E")]
			 set { } //Length: 204
		}

		[Token(Token = "0x1700066D")]
		public virtual object SyncRoot
		{
			[Address(RVA = "0x124F04C", Offset = "0x124F04C", Length = "0xA4")]
			[Token(Token = "0x600299F")]
			 get { } //Length: 164
		}

		[Address(RVA = "0x124DBE8", Offset = "0x124DBE8", Length = "0x28")]
		[Token(Token = "0x6002997")]
		internal IListWrapper(IList list) { }

		[Address(RVA = "0x124F0F0", Offset = "0x124F0F0", Length = "0xBC")]
		[Token(Token = "0x60029A0")]
		public virtual int Add(object obj) { }

		[Address(RVA = "0x124F1AC", Offset = "0x124F1AC", Length = "0x48")]
		[Token(Token = "0x60029A1")]
		public virtual void AddRange(ICollection c) { }

		[Address(RVA = "0x124F1F4", Offset = "0x124F1F4", Length = "0x164")]
		[Token(Token = "0x60029A2")]
		public virtual void Clear() { }

		[Address(RVA = "0x124F358", Offset = "0x124F358", Length = "0x60")]
		[Token(Token = "0x60029A3")]
		public virtual object Clone() { }

		[Address(RVA = "0x124F3B8", Offset = "0x124F3B8", Length = "0xAC")]
		[Token(Token = "0x60029A4")]
		public virtual bool Contains(object obj) { }

		[Address(RVA = "0x124F51C", Offset = "0x124F51C", Length = "0x334")]
		[Token(Token = "0x60029A6")]
		public virtual void CopyTo(int index, Array array, int arrayIndex, int count) { }

		[Address(RVA = "0x124F464", Offset = "0x124F464", Length = "0xB8")]
		[Token(Token = "0x60029A5")]
		public virtual void CopyTo(Array array, int index) { }

		[Address(RVA = "0x124EC48", Offset = "0x124EC48", Length = "0xA4")]
		[Token(Token = "0x6002999")]
		public virtual int get_Count() { }

		[Address(RVA = "0x124ED90", Offset = "0x124ED90", Length = "0xA4")]
		[Token(Token = "0x600299B")]
		public virtual bool get_IsFixedSize() { }

		[Address(RVA = "0x124ECEC", Offset = "0x124ECEC", Length = "0xA4")]
		[Token(Token = "0x600299A")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x124EE34", Offset = "0x124EE34", Length = "0xA4")]
		[Token(Token = "0x600299C")]
		public virtual bool get_IsSynchronized() { }

		[Address(RVA = "0x124EED8", Offset = "0x124EED8", Length = "0xA8")]
		[Token(Token = "0x600299D")]
		public virtual object get_Item(int index) { }

		[Address(RVA = "0x124F04C", Offset = "0x124F04C", Length = "0xA4")]
		[Token(Token = "0x600299F")]
		public virtual object get_SyncRoot() { }

		[Address(RVA = "0x124F850", Offset = "0x124F850", Length = "0xA0")]
		[Token(Token = "0x60029A7")]
		public virtual IEnumerator GetEnumerator() { }

		[Address(RVA = "0x124F8F0", Offset = "0x124F8F0", Length = "0xAC")]
		[Token(Token = "0x60029A8")]
		public virtual int IndexOf(object value) { }

		[Address(RVA = "0x124F99C", Offset = "0x124F99C", Length = "0xCC")]
		[Token(Token = "0x60029A9")]
		public virtual void Insert(int index, object obj) { }

		[Address(RVA = "0x124FA68", Offset = "0x124FA68", Length = "0x3C8")]
		[Token(Token = "0x60029AA")]
		public virtual void InsertRange(int index, ICollection c) { }

		[Address(RVA = "0x124FE30", Offset = "0x124FE30", Length = "0x40")]
		[Token(Token = "0x60029AB")]
		public virtual void Remove(object value) { }

		[Address(RVA = "0x124FE70", Offset = "0x124FE70", Length = "0xBC")]
		[Token(Token = "0x60029AC")]
		public virtual void RemoveAt(int index) { }

		[Address(RVA = "0x124FF2C", Offset = "0x124FF2C", Length = "0x218")]
		[Token(Token = "0x60029AD")]
		public virtual void RemoveRange(int index, int count) { }

		[Address(RVA = "0x124EBB8", Offset = "0x124EBB8", Length = "0x90")]
		[Token(Token = "0x6002998")]
		public virtual void set_Capacity(int value) { }

		[Address(RVA = "0x124EF80", Offset = "0x124EF80", Length = "0xCC")]
		[Token(Token = "0x600299E")]
		public virtual void set_Item(int index, object value) { }

		[Address(RVA = "0x1250144", Offset = "0x1250144", Length = "0x2B8")]
		[Token(Token = "0x60029AE")]
		public virtual void Sort(int index, int count, IComparer comparer) { }

		[Address(RVA = "0x12503FC", Offset = "0x12503FC", Length = "0x174")]
		[Token(Token = "0x60029AF")]
		public virtual Object[] ToArray() { }

		[Address(RVA = "0x1250570", Offset = "0x1250570", Length = "0x1A8")]
		[Token(Token = "0x60029B0")]
		public virtual Array ToArray(Type type) { }

	}

	[DefaultMember("Item")]
	[Token(Token = "0x2000599")]
	private class ReadOnlyArrayList : ArrayList
	{
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001754")]
		private ArrayList _list; //Field offset: 0x28

		[Token(Token = "0x17000674")]
		public virtual int Capacity
		{
			[Address(RVA = "0x125088C", Offset = "0x125088C", Length = "0x4C")]
			[Token(Token = "0x60029BB")]
			 set { } //Length: 76
		}

		[Token(Token = "0x1700066E")]
		public virtual int Count
		{
			[Address(RVA = "0x1250718", Offset = "0x1250718", Length = "0x20")]
			[Token(Token = "0x60029B2")]
			 get { } //Length: 32
		}

		[Token(Token = "0x17000670")]
		public virtual bool IsFixedSize
		{
			[Address(RVA = "0x1250740", Offset = "0x1250740", Length = "0x8")]
			[Token(Token = "0x60029B4")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700066F")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1250738", Offset = "0x1250738", Length = "0x8")]
			[Token(Token = "0x60029B3")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000671")]
		public virtual bool IsSynchronized
		{
			[Address(RVA = "0x1250748", Offset = "0x1250748", Length = "0x20")]
			[Token(Token = "0x60029B5")]
			 get { } //Length: 32
		}

		[Token(Token = "0x17000672")]
		public virtual object Item
		{
			[Address(RVA = "0x1250768", Offset = "0x1250768", Length = "0x20")]
			[Token(Token = "0x60029B6")]
			 get { } //Length: 32
			[Address(RVA = "0x1250788", Offset = "0x1250788", Length = "0x4C")]
			[Token(Token = "0x60029B7")]
			 set { } //Length: 76
		}

		[Token(Token = "0x17000673")]
		public virtual object SyncRoot
		{
			[Address(RVA = "0x12507D4", Offset = "0x12507D4", Length = "0x20")]
			[Token(Token = "0x60029B8")]
			 get { } //Length: 32
		}

		[Address(RVA = "0x124E61C", Offset = "0x124E61C", Length = "0x24")]
		[Token(Token = "0x60029B1")]
		internal ReadOnlyArrayList(ArrayList l) { }

		[Address(RVA = "0x12507F4", Offset = "0x12507F4", Length = "0x4C")]
		[Token(Token = "0x60029B9")]
		public virtual int Add(object obj) { }

		[Address(RVA = "0x1250840", Offset = "0x1250840", Length = "0x4C")]
		[Token(Token = "0x60029BA")]
		public virtual void AddRange(ICollection c) { }

		[Address(RVA = "0x12508D8", Offset = "0x12508D8", Length = "0x4C")]
		[Token(Token = "0x60029BC")]
		public virtual void Clear() { }

		[Address(RVA = "0x1250924", Offset = "0x1250924", Length = "0xEC")]
		[Token(Token = "0x60029BD")]
		public virtual object Clone() { }

		[Address(RVA = "0x1250A10", Offset = "0x1250A10", Length = "0x20")]
		[Token(Token = "0x60029BE")]
		public virtual bool Contains(object obj) { }

		[Address(RVA = "0x1250A50", Offset = "0x1250A50", Length = "0x20")]
		[Token(Token = "0x60029C0")]
		public virtual void CopyTo(int index, Array array, int arrayIndex, int count) { }

		[Address(RVA = "0x1250A30", Offset = "0x1250A30", Length = "0x20")]
		[Token(Token = "0x60029BF")]
		public virtual void CopyTo(Array array, int index) { }

		[Address(RVA = "0x1250718", Offset = "0x1250718", Length = "0x20")]
		[Token(Token = "0x60029B2")]
		public virtual int get_Count() { }

		[Address(RVA = "0x1250740", Offset = "0x1250740", Length = "0x8")]
		[Token(Token = "0x60029B4")]
		public virtual bool get_IsFixedSize() { }

		[Address(RVA = "0x1250738", Offset = "0x1250738", Length = "0x8")]
		[Token(Token = "0x60029B3")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1250748", Offset = "0x1250748", Length = "0x20")]
		[Token(Token = "0x60029B5")]
		public virtual bool get_IsSynchronized() { }

		[Address(RVA = "0x1250768", Offset = "0x1250768", Length = "0x20")]
		[Token(Token = "0x60029B6")]
		public virtual object get_Item(int index) { }

		[Address(RVA = "0x12507D4", Offset = "0x12507D4", Length = "0x20")]
		[Token(Token = "0x60029B8")]
		public virtual object get_SyncRoot() { }

		[Address(RVA = "0x1250A70", Offset = "0x1250A70", Length = "0x20")]
		[Token(Token = "0x60029C1")]
		public virtual IEnumerator GetEnumerator() { }

		[Address(RVA = "0x1250A90", Offset = "0x1250A90", Length = "0x20")]
		[Token(Token = "0x60029C2")]
		public virtual int IndexOf(object value) { }

		[Address(RVA = "0x1250AB0", Offset = "0x1250AB0", Length = "0x4C")]
		[Token(Token = "0x60029C3")]
		public virtual void Insert(int index, object obj) { }

		[Address(RVA = "0x1250AFC", Offset = "0x1250AFC", Length = "0x4C")]
		[Token(Token = "0x60029C4")]
		public virtual void InsertRange(int index, ICollection c) { }

		[Address(RVA = "0x1250B48", Offset = "0x1250B48", Length = "0x4C")]
		[Token(Token = "0x60029C5")]
		public virtual void Remove(object value) { }

		[Address(RVA = "0x1250B94", Offset = "0x1250B94", Length = "0x4C")]
		[Token(Token = "0x60029C6")]
		public virtual void RemoveAt(int index) { }

		[Address(RVA = "0x1250BE0", Offset = "0x1250BE0", Length = "0x4C")]
		[Token(Token = "0x60029C7")]
		public virtual void RemoveRange(int index, int count) { }

		[Address(RVA = "0x125088C", Offset = "0x125088C", Length = "0x4C")]
		[Token(Token = "0x60029BB")]
		public virtual void set_Capacity(int value) { }

		[Address(RVA = "0x1250788", Offset = "0x1250788", Length = "0x4C")]
		[Token(Token = "0x60029B7")]
		public virtual void set_Item(int index, object value) { }

		[Address(RVA = "0x1250C2C", Offset = "0x1250C2C", Length = "0x4C")]
		[Token(Token = "0x60029C8")]
		public virtual void Sort(int index, int count, IComparer comparer) { }

		[Address(RVA = "0x1250C78", Offset = "0x1250C78", Length = "0x20")]
		[Token(Token = "0x60029C9")]
		public virtual Object[] ToArray() { }

		[Address(RVA = "0x1250C98", Offset = "0x1250C98", Length = "0x20")]
		[Token(Token = "0x60029CA")]
		public virtual Array ToArray(Type type) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400174F")]
	private Object[] _items; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001750")]
	private int _size; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4001751")]
	private int _version; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001752")]
	private object _syncRoot; //Field offset: 0x20

	[Token(Token = "0x17000660")]
	public override int Capacity
	{
		[Address(RVA = "0x124D810", Offset = "0x124D810", Length = "0x114")]
		[Token(Token = "0x6002979")]
		 set { } //Length: 276
	}

	[Token(Token = "0x17000661")]
	public override int Count
	{
		[Address(RVA = "0x124D924", Offset = "0x124D924", Length = "0x8")]
		[Token(Token = "0x600297A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000662")]
	public override bool IsFixedSize
	{
		[Address(RVA = "0x124D92C", Offset = "0x124D92C", Length = "0x8")]
		[Token(Token = "0x600297B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000663")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0x124D934", Offset = "0x124D934", Length = "0x8")]
		[Token(Token = "0x600297C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000664")]
	public override bool IsSynchronized
	{
		[Address(RVA = "0x124D93C", Offset = "0x124D93C", Length = "0x8")]
		[Token(Token = "0x600297D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000666")]
	public override object Item
	{
		[Address(RVA = "0x124D9B4", Offset = "0x124D9B4", Length = "0xA4")]
		[Token(Token = "0x600297F")]
		 get { } //Length: 164
		[Address(RVA = "0x124DA58", Offset = "0x124DA58", Length = "0xE8")]
		[Token(Token = "0x6002980")]
		 set { } //Length: 232
	}

	[Token(Token = "0x17000665")]
	public override object SyncRoot
	{
		[Address(RVA = "0x124D944", Offset = "0x124D944", Length = "0x70")]
		[Token(Token = "0x600297E")]
		 get { } //Length: 112
	}

	[Address(RVA = "0x1246CBC", Offset = "0x1246CBC", Length = "0xA8")]
	[Token(Token = "0x6002976")]
	public ArrayList() { }

	[Address(RVA = "0x124D4F4", Offset = "0x124D4F4", Length = "0x154")]
	[Token(Token = "0x6002977")]
	public ArrayList(int capacity) { }

	[Address(RVA = "0x124D648", Offset = "0x124D648", Length = "0x1C8")]
	[Token(Token = "0x6002978")]
	public ArrayList(ICollection c) { }

	[Address(RVA = "0x124DB40", Offset = "0x124DB40", Length = "0xA8")]
	[Token(Token = "0x6002981")]
	public static ArrayList Adapter(IList list) { }

	[Address(RVA = "0x124DC10", Offset = "0x124DC10", Length = "0xA8")]
	[Token(Token = "0x6002982")]
	public override int Add(object value) { }

	[Address(RVA = "0x124DD0C", Offset = "0x124DD0C", Length = "0x18")]
	[Token(Token = "0x6002983")]
	public override void AddRange(ICollection c) { }

	[Address(RVA = "0x124DD24", Offset = "0x124DD24", Length = "0x3C")]
	[Token(Token = "0x6002984")]
	public override void Clear() { }

	[Address(RVA = "0x124DD60", Offset = "0x124DD60", Length = "0x88")]
	[Token(Token = "0x6002985")]
	public override object Clone() { }

	[Address(RVA = "0x124DDE8", Offset = "0x124DDE8", Length = "0xCC")]
	[Token(Token = "0x6002986")]
	public override bool Contains(object item) { }

	[Address(RVA = "0x124DF74", Offset = "0x124DF74", Length = "0x100")]
	[Token(Token = "0x6002989")]
	public override void CopyTo(int index, Array array, int arrayIndex, int count) { }

	[Address(RVA = "0x124DEC8", Offset = "0x124DEC8", Length = "0xAC")]
	[Token(Token = "0x6002988")]
	public override void CopyTo(Array array, int arrayIndex) { }

	[Address(RVA = "0x124DEB4", Offset = "0x124DEB4", Length = "0x14")]
	[Token(Token = "0x6002987")]
	public override void CopyTo(Array array) { }

	[Address(RVA = "0x124DCB8", Offset = "0x124DCB8", Length = "0x54")]
	[Token(Token = "0x600298A")]
	private void EnsureCapacity(int min) { }

	[Address(RVA = "0x124D924", Offset = "0x124D924", Length = "0x8")]
	[Token(Token = "0x600297A")]
	public override int get_Count() { }

	[Address(RVA = "0x124D92C", Offset = "0x124D92C", Length = "0x8")]
	[Token(Token = "0x600297B")]
	public override bool get_IsFixedSize() { }

	[Address(RVA = "0x124D934", Offset = "0x124D934", Length = "0x8")]
	[Token(Token = "0x600297C")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0x124D93C", Offset = "0x124D93C", Length = "0x8")]
	[Token(Token = "0x600297D")]
	public override bool get_IsSynchronized() { }

	[Address(RVA = "0x124D9B4", Offset = "0x124D9B4", Length = "0xA4")]
	[Token(Token = "0x600297F")]
	public override object get_Item(int index) { }

	[Address(RVA = "0x124D944", Offset = "0x124D944", Length = "0x70")]
	[Token(Token = "0x600297E")]
	public override object get_SyncRoot() { }

	[Address(RVA = "0x124E074", Offset = "0x124E074", Length = "0x58")]
	[Token(Token = "0x600298B")]
	public override IEnumerator GetEnumerator() { }

	[Address(RVA = "0x124E1CC", Offset = "0x124E1CC", Length = "0x18")]
	[Token(Token = "0x600298C")]
	public override int IndexOf(object value) { }

	[Address(RVA = "0x124E1E4", Offset = "0x124E1E4", Length = "0x134")]
	[Token(Token = "0x600298D")]
	public override void Insert(int index, object value) { }

	[Address(RVA = "0x124E318", Offset = "0x124E318", Length = "0x260")]
	[Token(Token = "0x600298E")]
	public override void InsertRange(int index, ICollection c) { }

	[Address(RVA = "0x124E578", Offset = "0x124E578", Length = "0xA4")]
	[Token(Token = "0x600298F")]
	public static ArrayList ReadOnly(ArrayList list) { }

	[Address(RVA = "0x124E640", Offset = "0x124E640", Length = "0x40")]
	[Token(Token = "0x6002990")]
	public override void Remove(object obj) { }

	[Address(RVA = "0x124E680", Offset = "0x124E680", Length = "0xE0")]
	[Token(Token = "0x6002991")]
	public override void RemoveAt(int index) { }

	[Address(RVA = "0x124E760", Offset = "0x124E760", Length = "0x160")]
	[Token(Token = "0x6002992")]
	public override void RemoveRange(int index, int count) { }

	[Address(RVA = "0x124D810", Offset = "0x124D810", Length = "0x114")]
	[Token(Token = "0x6002979")]
	public override void set_Capacity(int value) { }

	[Address(RVA = "0x124DA58", Offset = "0x124DA58", Length = "0xE8")]
	[Token(Token = "0x6002980")]
	public override void set_Item(int index, object value) { }

	[Address(RVA = "0x124E8C0", Offset = "0x124E8C0", Length = "0x4C")]
	[Token(Token = "0x6002993")]
	public override void Sort(IComparer comparer) { }

	[Address(RVA = "0x124E90C", Offset = "0x124E90C", Length = "0xF8")]
	[Token(Token = "0x6002994")]
	public override void Sort(int index, int count, IComparer comparer) { }

	[Address(RVA = "0x124EA04", Offset = "0x124EA04", Length = "0xE8")]
	[Token(Token = "0x6002995")]
	public override Object[] ToArray() { }

	[Address(RVA = "0x124EAEC", Offset = "0x124EAEC", Length = "0xCC")]
	[Token(Token = "0x6002996")]
	public override Array ToArray(Type type) { }

}


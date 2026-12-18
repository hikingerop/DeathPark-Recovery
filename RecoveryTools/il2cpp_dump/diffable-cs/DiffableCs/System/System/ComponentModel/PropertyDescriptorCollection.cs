namespace System.ComponentModel;

[DefaultMember("Item")]
[Token(Token = "0x2000137")]
public class PropertyDescriptorCollection : ICollection, IEnumerable, IList, IDictionary
{
	[Token(Token = "0x2000138")]
	private class PropertyDescriptorEnumerator : IDictionaryEnumerator, IEnumerator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000516")]
		private PropertyDescriptorCollection _owner; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000517")]
		private int _index; //Field offset: 0x18

		[Token(Token = "0x17000187")]
		public override object Current
		{
			[Address(RVA = "0x1724B5C", Offset = "0x1724B5C", Length = "0x64")]
			[Token(Token = "0x600078F")]
			 get { } //Length: 100
		}

		[Token(Token = "0x17000188")]
		public override DictionaryEntry Entry
		{
			[Address(RVA = "0x1724BC0", Offset = "0x1724BC0", Length = "0x68")]
			[Token(Token = "0x6000790")]
			 get { } //Length: 104
		}

		[Token(Token = "0x17000189")]
		public override object Key
		{
			[Address(RVA = "0x1724C28", Offset = "0x1724C28", Length = "0x3C")]
			[Token(Token = "0x6000791")]
			 get { } //Length: 60
		}

		[Token(Token = "0x1700018A")]
		public override object Value
		{
			[Address(RVA = "0x1724C64", Offset = "0x1724C64", Length = "0x3C")]
			[Token(Token = "0x6000792")]
			 get { } //Length: 60
		}

		[Address(RVA = "0x1723FD8", Offset = "0x1723FD8", Length = "0x30")]
		[Token(Token = "0x600078E")]
		public PropertyDescriptorEnumerator(PropertyDescriptorCollection owner) { }

		[Address(RVA = "0x1724B5C", Offset = "0x1724B5C", Length = "0x64")]
		[Token(Token = "0x600078F")]
		public override object get_Current() { }

		[Address(RVA = "0x1724BC0", Offset = "0x1724BC0", Length = "0x68")]
		[Token(Token = "0x6000790")]
		public override DictionaryEntry get_Entry() { }

		[Address(RVA = "0x1724C28", Offset = "0x1724C28", Length = "0x3C")]
		[Token(Token = "0x6000791")]
		public override object get_Key() { }

		[Address(RVA = "0x1724C64", Offset = "0x1724C64", Length = "0x3C")]
		[Token(Token = "0x6000792")]
		public override object get_Value() { }

		[Address(RVA = "0x1724CA0", Offset = "0x1724CA0", Length = "0x38")]
		[Token(Token = "0x6000793")]
		public override bool MoveNext() { }

		[Address(RVA = "0x1724CD8", Offset = "0x1724CD8", Length = "0xC")]
		[Token(Token = "0x6000794")]
		public override void Reset() { }

	}

	[Token(Token = "0x400050B")]
	public static readonly PropertyDescriptorCollection Empty; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400050C")]
	private IDictionary _cachedFoundProperties; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400050D")]
	private bool _cachedIgnoreCase; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400050E")]
	private PropertyDescriptor[] _properties; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400050F")]
	private readonly String[] _namedSort; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000510")]
	private readonly IComparer _comparer; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000511")]
	private bool _propsOwned; //Field offset: 0x38
	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x4000512")]
	private bool _needSort; //Field offset: 0x39
	[FieldOffset(Offset = "0x3A")]
	[Token(Token = "0x4000513")]
	private bool _readOnly; //Field offset: 0x3A
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000514")]
	private readonly object _internalSyncObject; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000515")]
	private int <Count>k__BackingField; //Field offset: 0x48

	[Token(Token = "0x1700017A")]
	public private int Count
	{
		[Address(RVA = "0x1722EFC", Offset = "0x1722EFC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000761")]
		 get { } //Length: 8
		[Address(RVA = "0x1722F04", Offset = "0x1722F04", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000762")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700017B")]
	public override PropertyDescriptor Item
	{
		[Address(RVA = "0x1722F0C", Offset = "0x1722F0C", Length = "0x84")]
		[Token(Token = "0x6000763")]
		 get { } //Length: 132
	}

	[Token(Token = "0x1700017C")]
	public override PropertyDescriptor Item
	{
		[Address(RVA = "0x172303C", Offset = "0x172303C", Length = "0x14")]
		[Token(Token = "0x6000764")]
		 get { } //Length: 20
	}

	[Token(Token = "0x1700017F")]
	private override int System.Collections.ICollection.Count
	{
		[Address(RVA = "0x1723E44", Offset = "0x1723E44", Length = "0x8")]
		[Token(Token = "0x6000776")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700017D")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0x1723E34", Offset = "0x1723E34", Length = "0x8")]
		[Token(Token = "0x6000774")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700017E")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0x1723E3C", Offset = "0x1723E3C", Length = "0x8")]
		[Token(Token = "0x6000775")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000180")]
	private override bool System.Collections.IDictionary.IsReadOnly
	{
		[Address(RVA = "0x1724008", Offset = "0x1724008", Length = "0x8")]
		[Token(Token = "0x600077E")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000181")]
	private override object System.Collections.IDictionary.Item
	{
		[Address(RVA = "0x1724010", Offset = "0x1724010", Length = "0x34")]
		[Token(Token = "0x600077F")]
		private get { } //Length: 52
		[Address(RVA = "0x1724044", Offset = "0x1724044", Length = "0x390")]
		[Token(Token = "0x6000780")]
		private set { } //Length: 912
	}

	[Token(Token = "0x17000182")]
	private override ICollection System.Collections.IDictionary.Keys
	{
		[Address(RVA = "0x17243D4", Offset = "0x17243D4", Length = "0xC8")]
		[Token(Token = "0x6000781")]
		private get { } //Length: 200
	}

	[Token(Token = "0x17000183")]
	private override ICollection System.Collections.IDictionary.Values
	{
		[Address(RVA = "0x172449C", Offset = "0x172449C", Length = "0xD8")]
		[Token(Token = "0x6000782")]
		private get { } //Length: 216
	}

	[Token(Token = "0x17000185")]
	private override bool System.Collections.IList.IsFixedSize
	{
		[Address(RVA = "0x1724890", Offset = "0x1724890", Length = "0x8")]
		[Token(Token = "0x6000789")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000184")]
	private override bool System.Collections.IList.IsReadOnly
	{
		[Address(RVA = "0x1724888", Offset = "0x1724888", Length = "0x8")]
		[Token(Token = "0x6000788")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000186")]
	private override object System.Collections.IList.Item
	{
		[Address(RVA = "0x172491C", Offset = "0x172491C", Length = "0x10")]
		[Token(Token = "0x600078B")]
		private get { } //Length: 16
		[Address(RVA = "0x172492C", Offset = "0x172492C", Length = "0x1CC")]
		[Token(Token = "0x600078C")]
		private set { } //Length: 460
	}

	[Address(RVA = "0x1724AF8", Offset = "0x1724AF8", Length = "0x64")]
	[Token(Token = "0x600078D")]
	private static PropertyDescriptorCollection() { }

	[Address(RVA = "0x1722DFC", Offset = "0x1722DFC", Length = "0x100")]
	[Token(Token = "0x6000760")]
	private PropertyDescriptorCollection(PropertyDescriptor[] properties, int propCount, String[] namedSort, IComparer comparer) { }

	[Address(RVA = "0x1713E18", Offset = "0x1713E18", Length = "0x100")]
	[Token(Token = "0x600075E")]
	public PropertyDescriptorCollection(PropertyDescriptor[] properties) { }

	[Address(RVA = "0x1722DD8", Offset = "0x1722DD8", Length = "0x24")]
	[Token(Token = "0x600075F")]
	public PropertyDescriptorCollection(PropertyDescriptor[] properties, bool readOnly) { }

	[Address(RVA = "0x1723050", Offset = "0x1723050", Length = "0xC8")]
	[Token(Token = "0x6000765")]
	public int Add(PropertyDescriptor value) { }

	[Address(RVA = "0x1723218", Offset = "0x1723218", Length = "0x4C")]
	[Token(Token = "0x6000766")]
	public void Clear() { }

	[Address(RVA = "0x1723264", Offset = "0x1723264", Length = "0x18")]
	[Token(Token = "0x6000767")]
	public bool Contains(PropertyDescriptor value) { }

	[Address(RVA = "0x17232DC", Offset = "0x17232DC", Length = "0x3C")]
	[Token(Token = "0x6000768")]
	public override void CopyTo(Array array, int index) { }

	[Address(RVA = "0x1722F90", Offset = "0x1722F90", Length = "0xAC")]
	[Token(Token = "0x6000769")]
	private void EnsurePropsOwned() { }

	[Address(RVA = "0x1723118", Offset = "0x1723118", Length = "0x100")]
	[Token(Token = "0x600076A")]
	private void EnsureSize(int sizeNeeded) { }

	[Address(RVA = "0x1723598", Offset = "0x1723598", Length = "0x510")]
	[Token(Token = "0x600076B")]
	public override PropertyDescriptor Find(string name, bool ignoreCase) { }

	[Address(RVA = "0x1722EFC", Offset = "0x1722EFC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000761")]
	public int get_Count() { }

	[Address(RVA = "0x1722F0C", Offset = "0x1722F0C", Length = "0x84")]
	[Token(Token = "0x6000763")]
	public override PropertyDescriptor get_Item(int index) { }

	[Address(RVA = "0x172303C", Offset = "0x172303C", Length = "0x14")]
	[Token(Token = "0x6000764")]
	public override PropertyDescriptor get_Item(string name) { }

	[Address(RVA = "0x1723D98", Offset = "0x1723D98", Length = "0x9C")]
	[Token(Token = "0x6000773")]
	public override IEnumerator GetEnumerator() { }

	[Address(RVA = "0x172327C", Offset = "0x172327C", Length = "0x60")]
	[Token(Token = "0x600076C")]
	public int IndexOf(PropertyDescriptor value) { }

	[Address(RVA = "0x1723AA8", Offset = "0x1723AA8", Length = "0xE8")]
	[Token(Token = "0x600076D")]
	public void Insert(int index, PropertyDescriptor value) { }

	[Address(RVA = "0x1723318", Offset = "0x1723318", Length = "0x280")]
	[Token(Token = "0x6000771")]
	protected void InternalSort(String[] names) { }

	[Address(RVA = "0x1723D20", Offset = "0x1723D20", Length = "0x78")]
	[Token(Token = "0x6000772")]
	protected void InternalSort(IComparer sorter) { }

	[Address(RVA = "0x1723B90", Offset = "0x1723B90", Length = "0x68")]
	[Token(Token = "0x600076E")]
	public void Remove(PropertyDescriptor value) { }

	[Address(RVA = "0x1723BF8", Offset = "0x1723BF8", Length = "0xAC")]
	[Token(Token = "0x600076F")]
	public void RemoveAt(int index) { }

	[Address(RVA = "0x1722F04", Offset = "0x1722F04", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000762")]
	private void set_Count(int value) { }

	[Address(RVA = "0x1723CA4", Offset = "0x1723CA4", Length = "0x7C")]
	[Token(Token = "0x6000770")]
	public override PropertyDescriptorCollection Sort(String[] names) { }

	[Address(RVA = "0x1723E44", Offset = "0x1723E44", Length = "0x8")]
	[Token(Token = "0x6000776")]
	private override int System.Collections.ICollection.get_Count() { }

	[Address(RVA = "0x1723E34", Offset = "0x1723E34", Length = "0x8")]
	[Token(Token = "0x6000774")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0x1723E3C", Offset = "0x1723E3C", Length = "0x8")]
	[Token(Token = "0x6000775")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

	[Address(RVA = "0x1723E68", Offset = "0x1723E68", Length = "0xC4")]
	[Token(Token = "0x600077B")]
	private override void System.Collections.IDictionary.Add(object key, object value) { }

	[Address(RVA = "0x1723E50", Offset = "0x1723E50", Length = "0x4")]
	[Token(Token = "0x6000778")]
	private override void System.Collections.IDictionary.Clear() { }

	[Address(RVA = "0x1723F2C", Offset = "0x1723F2C", Length = "0x48")]
	[Token(Token = "0x600077C")]
	private override bool System.Collections.IDictionary.Contains(object key) { }

	[Address(RVA = "0x1724008", Offset = "0x1724008", Length = "0x8")]
	[Token(Token = "0x600077E")]
	private override bool System.Collections.IDictionary.get_IsReadOnly() { }

	[Address(RVA = "0x1724010", Offset = "0x1724010", Length = "0x34")]
	[Token(Token = "0x600077F")]
	private override object System.Collections.IDictionary.get_Item(object key) { }

	[Address(RVA = "0x17243D4", Offset = "0x17243D4", Length = "0xC8")]
	[Token(Token = "0x6000781")]
	private override ICollection System.Collections.IDictionary.get_Keys() { }

	[Address(RVA = "0x172449C", Offset = "0x172449C", Length = "0xD8")]
	[Token(Token = "0x6000782")]
	private override ICollection System.Collections.IDictionary.get_Values() { }

	[Address(RVA = "0x1723F74", Offset = "0x1723F74", Length = "0x64")]
	[Token(Token = "0x600077D")]
	private override IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator() { }

	[Address(RVA = "0x1724574", Offset = "0x1724574", Length = "0xE8")]
	[Token(Token = "0x6000783")]
	private override void System.Collections.IDictionary.Remove(object key) { }

	[Address(RVA = "0x1724044", Offset = "0x1724044", Length = "0x390")]
	[Token(Token = "0x6000780")]
	private override void System.Collections.IDictionary.set_Item(object key, object value) { }

	[Address(RVA = "0x1723E54", Offset = "0x1723E54", Length = "0x10")]
	[Token(Token = "0x6000779")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0x172465C", Offset = "0x172465C", Length = "0x84")]
	[Token(Token = "0x6000784")]
	private override int System.Collections.IList.Add(object value) { }

	[Address(RVA = "0x1723E4C", Offset = "0x1723E4C", Length = "0x4")]
	[Token(Token = "0x6000777")]
	private override void System.Collections.IList.Clear() { }

	[Address(RVA = "0x17246E0", Offset = "0x17246E0", Length = "0x90")]
	[Token(Token = "0x6000785")]
	private override bool System.Collections.IList.Contains(object value) { }

	[Address(RVA = "0x1724890", Offset = "0x1724890", Length = "0x8")]
	[Token(Token = "0x6000789")]
	private override bool System.Collections.IList.get_IsFixedSize() { }

	[Address(RVA = "0x1724888", Offset = "0x1724888", Length = "0x8")]
	[Token(Token = "0x6000788")]
	private override bool System.Collections.IList.get_IsReadOnly() { }

	[Address(RVA = "0x172491C", Offset = "0x172491C", Length = "0x10")]
	[Token(Token = "0x600078B")]
	private override object System.Collections.IList.get_Item(int index) { }

	[Address(RVA = "0x1724770", Offset = "0x1724770", Length = "0x84")]
	[Token(Token = "0x6000786")]
	private override int System.Collections.IList.IndexOf(object value) { }

	[Address(RVA = "0x17247F4", Offset = "0x17247F4", Length = "0x94")]
	[Token(Token = "0x6000787")]
	private override void System.Collections.IList.Insert(int index, object value) { }

	[Address(RVA = "0x1724898", Offset = "0x1724898", Length = "0x84")]
	[Token(Token = "0x600078A")]
	private override void System.Collections.IList.Remove(object value) { }

	[Address(RVA = "0x1723E64", Offset = "0x1723E64", Length = "0x4")]
	[Token(Token = "0x600077A")]
	private override void System.Collections.IList.RemoveAt(int index) { }

	[Address(RVA = "0x172492C", Offset = "0x172492C", Length = "0x1CC")]
	[Token(Token = "0x600078C")]
	private override void System.Collections.IList.set_Item(int index, object value) { }

}


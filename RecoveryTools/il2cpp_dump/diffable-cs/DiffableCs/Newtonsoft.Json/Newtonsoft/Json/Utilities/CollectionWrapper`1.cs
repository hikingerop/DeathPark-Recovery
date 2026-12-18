namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000044")]
internal class CollectionWrapper : ICollection<T>, IEnumerable<T>, IEnumerable, IWrappedCollection, IList, ICollection
{
	[FieldOffset(Offset = "0x0")]
	[Nullable(2)]
	[Token(Token = "0x4000167")]
	private readonly IList _list; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x4000168")]
	private readonly ICollection<T> _genericCollection; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Nullable(2)]
	[Token(Token = "0x4000169")]
	private object _syncRoot; //Field offset: 0x0

	[Token(Token = "0x1700005B")]
	public override int Count
	{
		[Address(RVA = "0xFA55C8", Offset = "0xFA55C8", Length = "0x118")]
		[Token(Token = "0x60001F9")]
		 get { } //Length: 280
	}

	[Token(Token = "0x1700005C")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0xFA56E0", Offset = "0xFA56E0", Length = "0x118")]
		[Token(Token = "0x60001FA")]
		 get { } //Length: 280
	}

	[Token(Token = "0x1700005F")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0xFA6874", Offset = "0xFA6874", Length = "0x8")]
		[Token(Token = "0x6000208")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000060")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0xFA687C", Offset = "0xFA687C", Length = "0x74")]
		[Token(Token = "0x6000209")]
		private get { } //Length: 116
	}

	[Token(Token = "0x1700005D")]
	private override bool System.Collections.IList.IsFixedSize
	{
		[Address(RVA = "0xFA630C", Offset = "0xFA630C", Length = "0x118")]
		[Token(Token = "0x6000203")]
		private get { } //Length: 280
	}

	[Nullable(2)]
	[Token(Token = "0x1700005E")]
	private override object System.Collections.IList.Item
	{
		[Address(RVA = "0xFA651C", Offset = "0xFA651C", Length = "0xF8")]
		[NullableContext(2)]
		[Token(Token = "0x6000205")]
		private get { } //Length: 248
		[Address(RVA = "0xFA6614", Offset = "0xFA6614", Length = "0x1D8")]
		[NullableContext(2)]
		[Token(Token = "0x6000206")]
		private set { } //Length: 472
	}

	[Token(Token = "0x17000061")]
	public override object UnderlyingCollection
	{
		[Address(RVA = "0xFA6B44", Offset = "0xFA6B44", Length = "0x18")]
		[Token(Token = "0x600020C")]
		 get { } //Length: 24
	}

	[Address(RVA = "0xFA4F40", Offset = "0xFA4F40", Length = "0x218")]
	[Token(Token = "0x60001F5")]
	public override void Add(T item) { }

	[Address(RVA = "0xFA5158", Offset = "0xFA5158", Length = "0x118")]
	[Token(Token = "0x60001F6")]
	public override void Clear() { }

	[Address(RVA = "0xFA5270", Offset = "0xFA5270", Length = "0x228")]
	[Token(Token = "0x60001F7")]
	public override bool Contains(T item) { }

	[Address(RVA = "0xFA5498", Offset = "0xFA5498", Length = "0x130")]
	[Token(Token = "0x60001F8")]
	public override void CopyTo(T[] array, int arrayIndex) { }

	[Address(RVA = "0xFA55C8", Offset = "0xFA55C8", Length = "0x118")]
	[Token(Token = "0x60001F9")]
	public override int get_Count() { }

	[Address(RVA = "0xFA56E0", Offset = "0xFA56E0", Length = "0x118")]
	[Token(Token = "0x60001FA")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0xFA6B44", Offset = "0xFA6B44", Length = "0x18")]
	[Token(Token = "0x600020C")]
	public override object get_UnderlyingCollection() { }

	[Address(RVA = "0xFA5AE8", Offset = "0xFA5AE8", Length = "0xB4")]
	[Token(Token = "0x60001FC")]
	public override IEnumerator<T> GetEnumerator() { }

	[Address(RVA = "0xFA69F8", Offset = "0xFA69F8", Length = "0x14C")]
	[NullableContext(2)]
	[Token(Token = "0x600020B")]
	private static bool IsCompatibleObject(object value) { }

	[Address(RVA = "0xFA57F8", Offset = "0xFA57F8", Length = "0x2F0")]
	[Token(Token = "0x60001FB")]
	public override bool Remove(T item) { }

	[Address(RVA = "0xFA67EC", Offset = "0xFA67EC", Length = "0x88")]
	[Token(Token = "0x6000207")]
	private override void System.Collections.ICollection.CopyTo(Array array, int arrayIndex) { }

	[Address(RVA = "0xFA6874", Offset = "0xFA6874", Length = "0x8")]
	[Token(Token = "0x6000208")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0xFA687C", Offset = "0xFA687C", Length = "0x74")]
	[Token(Token = "0x6000209")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

	[Address(RVA = "0xFA5B9C", Offset = "0xFA5B9C", Length = "0xA8")]
	[Token(Token = "0x60001FD")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0xFA5C44", Offset = "0xFA5C44", Length = "0x10C")]
	[NullableContext(2)]
	[Token(Token = "0x60001FE")]
	private override int System.Collections.IList.Add(object value) { }

	[Address(RVA = "0xFA5D50", Offset = "0xFA5D50", Length = "0x10C")]
	[NullableContext(2)]
	[Token(Token = "0x60001FF")]
	private override bool System.Collections.IList.Contains(object value) { }

	[Address(RVA = "0xFA630C", Offset = "0xFA630C", Length = "0x118")]
	[Token(Token = "0x6000203")]
	private override bool System.Collections.IList.get_IsFixedSize() { }

	[Address(RVA = "0xFA651C", Offset = "0xFA651C", Length = "0xF8")]
	[NullableContext(2)]
	[Token(Token = "0x6000205")]
	private override object System.Collections.IList.get_Item(int index) { }

	[Address(RVA = "0xFA5E5C", Offset = "0xFA5E5C", Length = "0x1DC")]
	[NullableContext(2)]
	[Token(Token = "0x6000200")]
	private override int System.Collections.IList.IndexOf(object value) { }

	[Address(RVA = "0xFA6134", Offset = "0xFA6134", Length = "0x1D8")]
	[NullableContext(2)]
	[Token(Token = "0x6000202")]
	private override void System.Collections.IList.Insert(int index, object value) { }

	[Address(RVA = "0xFA6424", Offset = "0xFA6424", Length = "0xF8")]
	[NullableContext(2)]
	[Token(Token = "0x6000204")]
	private override void System.Collections.IList.Remove(object value) { }

	[Address(RVA = "0xFA6038", Offset = "0xFA6038", Length = "0xFC")]
	[Token(Token = "0x6000201")]
	private override void System.Collections.IList.RemoveAt(int index) { }

	[Address(RVA = "0xFA6614", Offset = "0xFA6614", Length = "0x1D8")]
	[NullableContext(2)]
	[Token(Token = "0x6000206")]
	private override void System.Collections.IList.set_Item(int index, object value) { }

	[Address(RVA = "0xFA68F0", Offset = "0xFA68F0", Length = "0x108")]
	[NullableContext(2)]
	[Token(Token = "0x600020A")]
	private static void VerifyValueType(object value) { }

}


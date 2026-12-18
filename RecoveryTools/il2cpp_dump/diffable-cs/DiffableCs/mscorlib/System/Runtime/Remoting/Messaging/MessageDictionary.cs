namespace System.Runtime.Remoting.Messaging;

[DefaultMember("Item")]
[Token(Token = "0x2000397")]
internal class MessageDictionary : IDictionary, ICollection, IEnumerable
{
	[Token(Token = "0x2000398")]
	private class DictionaryEnumerator : IDictionaryEnumerator, IEnumerator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000E3F")]
		private MessageDictionary _methodDictionary; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000E40")]
		private IDictionaryEnumerator _hashtableEnum; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000E41")]
		private int _posMethod; //Field offset: 0x20

		[Token(Token = "0x1700036C")]
		public override object Current
		{
			[Address(RVA = "0x11B37A0", Offset = "0x11B37A0", Length = "0x64")]
			[Token(Token = "0x6001C66")]
			 get { } //Length: 100
		}

		[Token(Token = "0x1700036D")]
		public override DictionaryEntry Entry
		{
			[Address(RVA = "0x11B3804", Offset = "0x11B3804", Length = "0x168")]
			[Token(Token = "0x6001C69")]
			 get { } //Length: 360
		}

		[Token(Token = "0x1700036E")]
		public override object Key
		{
			[Address(RVA = "0x11B3BD8", Offset = "0x11B3BD8", Length = "0x4")]
			[Token(Token = "0x6001C6A")]
			 get { } //Length: 4
		}

		[Token(Token = "0x1700036F")]
		public override object Value
		{
			[Address(RVA = "0x11B3BDC", Offset = "0x11B3BDC", Length = "0x14")]
			[Token(Token = "0x6001C6B")]
			 get { } //Length: 20
		}

		[Address(RVA = "0x11B366C", Offset = "0x11B366C", Length = "0xDC")]
		[Token(Token = "0x6001C65")]
		public DictionaryEnumerator(MessageDictionary methodDictionary) { }

		[Address(RVA = "0x11B37A0", Offset = "0x11B37A0", Length = "0x64")]
		[Token(Token = "0x6001C66")]
		public override object get_Current() { }

		[Address(RVA = "0x11B3804", Offset = "0x11B3804", Length = "0x168")]
		[Token(Token = "0x6001C69")]
		public override DictionaryEntry get_Entry() { }

		[Address(RVA = "0x11B3BD8", Offset = "0x11B3BD8", Length = "0x4")]
		[Token(Token = "0x6001C6A")]
		public override object get_Key() { }

		[Address(RVA = "0x11B3BDC", Offset = "0x11B3BDC", Length = "0x14")]
		[Token(Token = "0x6001C6B")]
		public override object get_Value() { }

		[Address(RVA = "0x11B396C", Offset = "0x11B396C", Length = "0x1C0")]
		[Token(Token = "0x6001C67")]
		public override bool MoveNext() { }

		[Address(RVA = "0x11B3B2C", Offset = "0x11B3B2C", Length = "0xAC")]
		[Token(Token = "0x6001C68")]
		public override void Reset() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E3B")]
	private IDictionary _internalProperties; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E3C")]
	protected IMethodMessage _message; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E3D")]
	private String[] _methodKeys; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000E3E")]
	private bool _ownProperties; //Field offset: 0x28

	[Token(Token = "0x17000369")]
	public override int Count
	{
		[Address(RVA = "0x11B3480", Offset = "0x11B3480", Length = "0xC8")]
		[Token(Token = "0x6001C5F")]
		 get { } //Length: 200
	}

	[Token(Token = "0x17000363")]
	internal IDictionary InternalDictionary
	{
		[Address(RVA = "0x11ACBFC", Offset = "0x11ACBFC", Length = "0x80")]
		[Token(Token = "0x6001C4F")]
		internal get { } //Length: 128
	}

	[Token(Token = "0x17000365")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0x11B26A0", Offset = "0x11B26A0", Length = "0x8")]
		[Token(Token = "0x6001C54")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700036A")]
	public override bool IsSynchronized
	{
		[Address(RVA = "0x11B3548", Offset = "0x11B3548", Length = "0x8")]
		[Token(Token = "0x6001C60")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000366")]
	public override object Item
	{
		[Address(RVA = "0x11B26A8", Offset = "0x11B26A8", Length = "0x134")]
		[Token(Token = "0x6001C55")]
		 get { } //Length: 308
		[Address(RVA = "0x11B27DC", Offset = "0x11B27DC", Length = "0x4")]
		[Token(Token = "0x6001C56")]
		 set { } //Length: 4
	}

	[Token(Token = "0x17000367")]
	public override ICollection Keys
	{
		[Address(RVA = "0x11B293C", Offset = "0x11B293C", Length = "0x408")]
		[Token(Token = "0x6001C59")]
		 get { } //Length: 1032
	}

	[Token(Token = "0x17000364")]
	public String[] MethodKeys
	{
		[Address(RVA = "0x11B25B0", Offset = "0x11B25B0", Length = "0x8")]
		[Token(Token = "0x6001C50")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700036B")]
	public override object SyncRoot
	{
		[Address(RVA = "0x11B3550", Offset = "0x11B3550", Length = "0x4")]
		[Token(Token = "0x6001C61")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000368")]
	public override ICollection Values
	{
		[Address(RVA = "0x11B2D44", Offset = "0x11B2D44", Length = "0x3E8")]
		[Token(Token = "0x6001C5A")]
		 get { } //Length: 1000
	}

	[Address(RVA = "0x11AFC70", Offset = "0x11AFC70", Length = "0x28")]
	[Token(Token = "0x6001C4D")]
	public MessageDictionary(IMethodMessage message) { }

	[Address(RVA = "0x11B27E0", Offset = "0x11B27E0", Length = "0x15C")]
	[Token(Token = "0x6001C5B")]
	public override void Add(object key, object value) { }

	[Address(RVA = "0x11B25B8", Offset = "0x11B25B8", Length = "0x60")]
	[Token(Token = "0x6001C51")]
	protected override IDictionary AllocInternalProperties() { }

	[Address(RVA = "0x11B312C", Offset = "0x11B312C", Length = "0xAC")]
	[Token(Token = "0x6001C5C")]
	public override void Clear() { }

	[Address(RVA = "0x11B31D8", Offset = "0x11B31D8", Length = "0x130")]
	[Token(Token = "0x6001C5D")]
	public override bool Contains(object key) { }

	[Address(RVA = "0x11B3554", Offset = "0x11B3554", Length = "0xC0")]
	[Token(Token = "0x6001C62")]
	public override void CopyTo(Array array, int index) { }

	[Address(RVA = "0x11B3480", Offset = "0x11B3480", Length = "0xC8")]
	[Token(Token = "0x6001C5F")]
	public override int get_Count() { }

	[Address(RVA = "0x11ACBFC", Offset = "0x11ACBFC", Length = "0x80")]
	[Token(Token = "0x6001C4F")]
	internal IDictionary get_InternalDictionary() { }

	[Address(RVA = "0x11B26A0", Offset = "0x11B26A0", Length = "0x8")]
	[Token(Token = "0x6001C54")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0x11B3548", Offset = "0x11B3548", Length = "0x8")]
	[Token(Token = "0x6001C60")]
	public override bool get_IsSynchronized() { }

	[Address(RVA = "0x11B26A8", Offset = "0x11B26A8", Length = "0x134")]
	[Token(Token = "0x6001C55")]
	public override object get_Item(object key) { }

	[Address(RVA = "0x11B293C", Offset = "0x11B293C", Length = "0x408")]
	[Token(Token = "0x6001C59")]
	public override ICollection get_Keys() { }

	[Address(RVA = "0x11B3550", Offset = "0x11B3550", Length = "0x4")]
	[Token(Token = "0x6001C61")]
	public override object get_SyncRoot() { }

	[Address(RVA = "0x11B2D44", Offset = "0x11B2D44", Length = "0x3E8")]
	[Token(Token = "0x6001C5A")]
	public override ICollection get_Values() { }

	[Address(RVA = "0x11B3748", Offset = "0x11B3748", Length = "0x58")]
	[Token(Token = "0x6001C64")]
	public override IDictionaryEnumerator GetEnumerator() { }

	[Address(RVA = "0x11AEE0C", Offset = "0x11AEE0C", Length = "0x30")]
	[Token(Token = "0x6001C52")]
	public IDictionary GetInternalProperties() { }

	[Address(RVA = "0x11B005C", Offset = "0x11B005C", Length = "0x578")]
	[Token(Token = "0x6001C57")]
	protected override object GetMethodProperty(string key) { }

	[Address(RVA = "0x11ACB08", Offset = "0x11ACB08", Length = "0xF4")]
	[Token(Token = "0x6001C4E")]
	internal bool HasUserData() { }

	[Address(RVA = "0x11B2618", Offset = "0x11B2618", Length = "0x88")]
	[Token(Token = "0x6001C53")]
	private bool IsOverridenKey(string key) { }

	[Address(RVA = "0x11B3308", Offset = "0x11B3308", Length = "0x178")]
	[Token(Token = "0x6001C5E")]
	public override void Remove(object key) { }

	[Address(RVA = "0x11B27DC", Offset = "0x11B27DC", Length = "0x4")]
	[Token(Token = "0x6001C56")]
	public override void set_Item(object key, object value) { }

	[Address(RVA = "0x11B25B0", Offset = "0x11B25B0", Length = "0x8")]
	[Token(Token = "0x6001C50")]
	public void set_MethodKeys(String[] value) { }

	[Address(RVA = "0x11B083C", Offset = "0x11B083C", Length = "0x2D4")]
	[Token(Token = "0x6001C58")]
	protected override void SetMethodProperty(string key, object value) { }

	[Address(RVA = "0x11B3614", Offset = "0x11B3614", Length = "0x58")]
	[Token(Token = "0x6001C63")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}


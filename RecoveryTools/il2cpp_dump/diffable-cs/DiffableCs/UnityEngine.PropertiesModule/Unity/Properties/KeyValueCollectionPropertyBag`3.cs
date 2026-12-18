namespace Unity.Properties;

[Token(Token = "0x2000038")]
public class KeyValueCollectionPropertyBag : PropertyBag<TDictionary>, IDictionaryPropertyBag<TDictionary, TKey, TValue>, ICollectionPropertyBag<TDictionary, KeyValuePair`2<TKey, TValue>>, IPropertyBag<TDictionary>, IPropertyBag, ICollectionPropertyBagAccept<TDictionary>, IDictionaryPropertyBagAccept<TDictionary>, IKeyedProperties<TDictionary, Object>
{
	[IsReadOnly]
	[Token(Token = "0x200003A")]
	private struct Enumerable : IEnumerable<IProperty`1<TDictionary>>, IEnumerable
	{
		[Token(Token = "0x200003B")]
		private class Enumerator : IEnumerator<IProperty`1<TDictionary>>, IEnumerator, IDisposable
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000054")]
			private readonly TDictionary m_Dictionary; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000055")]
			private readonly KeyValuePairProperty<TDictionary, TKey, TValue> m_Property; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000056")]
			private readonly TKey m_Previous; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000057")]
			private readonly List<TKey> m_Keys; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000058")]
			private int m_Position; //Field offset: 0x0

			[Token(Token = "0x1700002C")]
			public override IProperty<TDictionary> Current
			{
				[Address(RVA = "0xFE4A04", Offset = "0xFE4A04", Length = "0x28")]
				[Token(Token = "0x60000D4")]
				 get { } //Length: 40
			}

			[Token(Token = "0x1700002D")]
			private override object System.Collections.IEnumerator.Current
			{
				[Address(RVA = "0xFE4A2C", Offset = "0xFE4A2C", Length = "0x34")]
				[Token(Token = "0x60000D5")]
				private get { } //Length: 52
			}

			[Address(RVA = "0xFE46F8", Offset = "0xFE46F8", Length = "0x30C")]
			[Token(Token = "0x60000D3")]
			public Enumerator(TDictionary dictionary, KeyValuePairProperty<TDictionary, TKey, TValue> property) { }

			[Address(RVA = "0xFE4E48", Offset = "0xFE4E48", Length = "0x70")]
			[Token(Token = "0x60000D8")]
			public override void Dispose() { }

			[Address(RVA = "0xFE4A04", Offset = "0xFE4A04", Length = "0x28")]
			[Token(Token = "0x60000D4")]
			public override IProperty<TDictionary> get_Current() { }

			[Address(RVA = "0xFE4A60", Offset = "0xFE4A60", Length = "0x2B8")]
			[Token(Token = "0x60000D6")]
			public override bool MoveNext() { }

			[Address(RVA = "0xFE4D18", Offset = "0xFE4D18", Length = "0x130")]
			[Token(Token = "0x60000D7")]
			public override void Reset() { }

			[Address(RVA = "0xFE4A2C", Offset = "0xFE4A2C", Length = "0x34")]
			[Token(Token = "0x60000D5")]
			private override object System.Collections.IEnumerator.get_Current() { }

		}

		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000052")]
		private readonly TDictionary m_Dictionary; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000053")]
		private readonly KeyValuePairProperty<TDictionary, TKey, TValue> m_Property; //Field offset: 0x0

		[Address(RVA = "0xFD4E50", Offset = "0xFD4E50", Length = "0x164")]
		[Token(Token = "0x60000D0")]
		public Enumerable(TDictionary dictionary, KeyValuePairProperty<TDictionary, TKey, TValue> property) { }

		[Address(RVA = "0xFD517C", Offset = "0xFD517C", Length = "0x1C8")]
		[Token(Token = "0x60000D2")]
		private override IEnumerator<IProperty`1<TDictionary>> System.Collections.Generic.IEnumerable<Unity.Properties.IProperty<TDictionary>>.GetEnumerator() { }

		[Address(RVA = "0xFD4FB4", Offset = "0xFD4FB4", Length = "0x1C8")]
		[Token(Token = "0x60000D1")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[Token(Token = "0x2000039")]
	private class KeyValuePairProperty : Property<TDictionary, KeyValuePair`2<TKey, TValue>>, IDictionaryElementProperty
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000051")]
		private TKey <Key>k__BackingField; //Field offset: 0x0

		[Token(Token = "0x17000029")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1007C04", Offset = "0x1007C04", Length = "0x8")]
			[Token(Token = "0x60000C9")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700002A")]
		public internal override TKey Key
		{
			[Address(RVA = "0x10080B8", Offset = "0x10080B8", Length = "0x40")]
			[CompilerGenerated]
			[Token(Token = "0x60000CC")]
			 get { } //Length: 64
			[Address(RVA = "0x10080F8", Offset = "0x10080F8", Length = "0xB0")]
			[CompilerGenerated]
			[Token(Token = "0x60000CD")]
			internal set { } //Length: 176
		}

		[Token(Token = "0x17000028")]
		public virtual string Name
		{
			[Address(RVA = "0x1007AA0", Offset = "0x1007AA0", Length = "0x164")]
			[Token(Token = "0x60000C8")]
			 get { } //Length: 356
		}

		[Token(Token = "0x1700002B")]
		public override object ObjectKey
		{
			[Address(RVA = "0x10081A8", Offset = "0x10081A8", Length = "0xB0")]
			[Token(Token = "0x60000CE")]
			 get { } //Length: 176
		}

		[Address(RVA = "0x1008258", Offset = "0x1008258", Length = "0x10")]
		[Token(Token = "0x60000CF")]
		public KeyValuePairProperty() { }

		[Address(RVA = "0x1007C04", Offset = "0x1007C04", Length = "0x8")]
		[Token(Token = "0x60000C9")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x10080B8", Offset = "0x10080B8", Length = "0x40")]
		[CompilerGenerated]
		[Token(Token = "0x60000CC")]
		public override TKey get_Key() { }

		[Address(RVA = "0x1007AA0", Offset = "0x1007AA0", Length = "0x164")]
		[Token(Token = "0x60000C8")]
		public virtual string get_Name() { }

		[Address(RVA = "0x10081A8", Offset = "0x10081A8", Length = "0xB0")]
		[Token(Token = "0x60000CE")]
		public override object get_ObjectKey() { }

		[Address(RVA = "0x1007C0C", Offset = "0x1007C0C", Length = "0x284")]
		[Token(Token = "0x60000CA")]
		public virtual KeyValuePair<TKey, TValue> GetValue(ref TDictionary container) { }

		[Address(RVA = "0x10080F8", Offset = "0x10080F8", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60000CD")]
		internal void set_Key(TKey value) { }

		[Address(RVA = "0x1007E90", Offset = "0x1007E90", Length = "0x228")]
		[Token(Token = "0x60000CB")]
		public virtual void SetValue(ref TDictionary container, KeyValuePair<TKey, TValue> value) { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000050")]
	private readonly KeyValuePairProperty<TDictionary, TKey, TValue> m_KeyValuePairProperty; //Field offset: 0x0

	[Address(RVA = "0x1007770", Offset = "0x1007770", Length = "0xA4")]
	[Token(Token = "0x60000C7")]
	public KeyValueCollectionPropertyBag`3() { }

	[Address(RVA = "0x10071C4", Offset = "0x10071C4", Length = "0xBC")]
	[Token(Token = "0x60000C2")]
	public virtual PropertyCollection<TDictionary> GetProperties() { }

	[Address(RVA = "0x1007280", Offset = "0x1007280", Length = "0x184")]
	[Token(Token = "0x60000C3")]
	public virtual PropertyCollection<TDictionary> GetProperties(ref TDictionary container) { }

	[Address(RVA = "0x1007404", Offset = "0x1007404", Length = "0xAC")]
	[Token(Token = "0x60000C4")]
	private override void Unity.Properties.ICollectionPropertyBagAccept<TDictionary>.Accept(ICollectionPropertyBagVisitor visitor, ref TDictionary container) { }

	[Address(RVA = "0x10074B0", Offset = "0x10074B0", Length = "0xAC")]
	[Token(Token = "0x60000C5")]
	private override void Unity.Properties.IDictionaryPropertyBagAccept<TDictionary>.Accept(IDictionaryPropertyBagVisitor visitor, ref TDictionary container) { }

	[Address(RVA = "0x100755C", Offset = "0x100755C", Length = "0x214")]
	[Token(Token = "0x60000C6")]
	private override bool Unity.Properties.IKeyedProperties<TDictionary,System.Object>.TryGetProperty(ref TDictionary container, object key, out IProperty<TDictionary>& property) { }

}


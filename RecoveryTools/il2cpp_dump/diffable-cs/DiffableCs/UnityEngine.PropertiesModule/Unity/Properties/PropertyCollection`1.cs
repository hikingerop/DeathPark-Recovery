namespace Unity.Properties;

[IsReadOnly]
[Token(Token = "0x2000042")]
public struct PropertyCollection : IEnumerable<IProperty`1<TContainer>>, IEnumerable
{
	[Token(Token = "0x2000044")]
	internal struct Enumerator : IEnumerator<IProperty`1<TContainer>>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400006A")]
		private readonly EnumeratorType<TContainer> m_Type; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400006B")]
		private IEnumerator<IProperty`1<TContainer>> m_Enumerator; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400006C")]
		private Enumerator<IProperty<TContainer>> m_Properties; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400006D")]
		private IndexedCollectionPropertyBagEnumerator<TContainer> m_IndexedCollectionPropertyBag; //Field offset: 0x0
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400006E")]
		private IProperty<TContainer> <Current>k__BackingField; //Field offset: 0x0

		[Token(Token = "0x17000034")]
		public private override IProperty<TContainer> Current
		{
			[Address(RVA = "0xFDA2DC", Offset = "0xFDA2DC", Length = "0x48")]
			[CompilerGenerated]
			[IsReadOnly]
			[Token(Token = "0x600010C")]
			 get { } //Length: 72
			[Address(RVA = "0xFDA324", Offset = "0xFDA324", Length = "0x60")]
			[CompilerGenerated]
			[Token(Token = "0x600010D")]
			private set { } //Length: 96
		}

		[Token(Token = "0x17000035")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xFDA384", Offset = "0xFDA384", Length = "0x64")]
			[Token(Token = "0x600010E")]
			private get { } //Length: 100
		}

		[Address(RVA = "0xFDA3E8", Offset = "0xFDA3E8", Length = "0x19C")]
		[Token(Token = "0x600010F")]
		internal Enumerator(IEnumerator<IProperty`1<TContainer>> enumerator) { }

		[Address(RVA = "0xFDA584", Offset = "0xFDA584", Length = "0x1C4")]
		[Token(Token = "0x6000110")]
		internal Enumerator(Enumerator<IProperty<TContainer>> properties) { }

		[Address(RVA = "0xFDA748", Offset = "0xFDA748", Length = "0x1FC")]
		[Token(Token = "0x6000111")]
		internal Enumerator(IndexedCollectionPropertyBagEnumerator<TContainer> enumerator) { }

		[Address(RVA = "0xFDB094", Offset = "0xFDB094", Length = "0x1B8")]
		[Token(Token = "0x6000114")]
		public override void Dispose() { }

		[Address(RVA = "0xFDA2DC", Offset = "0xFDA2DC", Length = "0x48")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x600010C")]
		public override IProperty<TContainer> get_Current() { }

		[Address(RVA = "0xFDA944", Offset = "0xFDA944", Length = "0x4B4")]
		[Token(Token = "0x6000112")]
		public override bool MoveNext() { }

		[Address(RVA = "0xFDADF8", Offset = "0xFDADF8", Length = "0x29C")]
		[Token(Token = "0x6000113")]
		public override void Reset() { }

		[Address(RVA = "0xFDA324", Offset = "0xFDA324", Length = "0x60")]
		[CompilerGenerated]
		[Token(Token = "0x600010D")]
		private void set_Current(IProperty<TContainer> value) { }

		[Address(RVA = "0xFDA384", Offset = "0xFDA384", Length = "0x64")]
		[Token(Token = "0x600010E")]
		private override object System.Collections.IEnumerator.get_Current() { }

	}

	[Token(Token = "0x2000043")]
	private enum EnumeratorType
	{
		Empty = 0,
		Enumerable = 1,
		List = 2,
		IndexedCollectionPropertyBag = 3,
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000064")]
	private static readonly PropertyCollection<TContainer> <Empty>k__BackingField; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000060")]
	private readonly EnumeratorType<TContainer> m_Type; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000061")]
	private readonly IEnumerable<IProperty`1<TContainer>> m_Enumerable; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000062")]
	private readonly List<IProperty`1<TContainer>> m_Properties; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000063")]
	private readonly IndexedCollectionPropertyBagEnumerable<TContainer> m_IndexedCollectionPropertyBag; //Field offset: 0x0

	[Token(Token = "0x17000033")]
	public static PropertyCollection<TContainer> Empty
	{
		[Address(RVA = "0x1034894", Offset = "0x1034894", Length = "0xBC")]
		[CompilerGenerated]
		[Token(Token = "0x6000104")]
		 get { } //Length: 188
	}

	[Address(RVA = "0x1035440", Offset = "0x1035440", Length = "0x74")]
	[Token(Token = "0x600010B")]
	private static PropertyCollection`1() { }

	[Address(RVA = "0x1034950", Offset = "0x1034950", Length = "0x14C")]
	[Token(Token = "0x6000105")]
	public PropertyCollection`1(IEnumerable<IProperty`1<TContainer>> enumerable) { }

	[Address(RVA = "0x1034A9C", Offset = "0x1034A9C", Length = "0x14C")]
	[Token(Token = "0x6000106")]
	public PropertyCollection`1(List<IProperty`1<TContainer>> properties) { }

	[Address(RVA = "0x1034BE8", Offset = "0x1034BE8", Length = "0x1AC")]
	[Token(Token = "0x6000107")]
	internal PropertyCollection`1(IndexedCollectionPropertyBagEnumerable<TContainer> enumerable) { }

	[Address(RVA = "0x1034894", Offset = "0x1034894", Length = "0xBC")]
	[CompilerGenerated]
	[Token(Token = "0x6000104")]
	public static PropertyCollection<TContainer> get_Empty() { }

	[Address(RVA = "0x1034D94", Offset = "0x1034D94", Length = "0x474")]
	[Token(Token = "0x6000108")]
	public Enumerator<TContainer> GetEnumerator() { }

	[Address(RVA = "0x1035208", Offset = "0x1035208", Length = "0x11C")]
	[Token(Token = "0x6000109")]
	private override IEnumerator<IProperty`1<TContainer>> System.Collections.Generic.IEnumerable<Unity.Properties.IProperty<TContainer>>.GetEnumerator() { }

	[Address(RVA = "0x1035324", Offset = "0x1035324", Length = "0x11C")]
	[Token(Token = "0x600010A")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}


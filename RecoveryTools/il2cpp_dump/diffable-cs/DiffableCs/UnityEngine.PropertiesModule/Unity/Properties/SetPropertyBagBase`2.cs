namespace Unity.Properties;

[Token(Token = "0x2000045")]
public class SetPropertyBagBase : PropertyBag<TSet>, ISetPropertyBag<TSet, TElement>, ICollectionPropertyBag<TSet, TElement>, IPropertyBag<TSet>, IPropertyBag, ICollectionPropertyBagAccept<TSet>, ISetPropertyBagAccept<TSet>, IKeyedProperties<TSet, Object>
{
	[CompilerGenerated]
	[Token(Token = "0x2000047")]
	private sealed class <GetPropertiesEnumerable>d__4 : IEnumerable<IProperty`1<TSet>>, IEnumerable, IEnumerator<IProperty`1<TSet>>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000071")]
		private int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000072")]
		private IProperty<TSet> <>2__current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000073")]
		private int <>l__initialThreadId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000074")]
		private TSet container; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000075")]
		public TSet <>3__container; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000076")]
		public SetPropertyBagBase<TSet, TElement> <>4__this; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000077")]
		private IEnumerator<TElement> <>s__1; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000078")]
		private TElement <element>5__2; //Field offset: 0x0

		[Token(Token = "0x17000039")]
		private override IProperty<TSet> System.Collections.Generic.IEnumerator<Unity.Properties.IProperty<TSet>>.Current
		{
			[Address(RVA = "0xF79A64", Offset = "0xF79A64", Length = "0x28")]
			[DebuggerHidden]
			[Token(Token = "0x6000126")]
			private get { } //Length: 40
		}

		[Token(Token = "0x1700003A")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xF79AC0", Offset = "0xF79AC0", Length = "0x28")]
			[DebuggerHidden]
			[Token(Token = "0x6000128")]
			private get { } //Length: 40
		}

		[Address(RVA = "0xF79224", Offset = "0xF79224", Length = "0x94")]
		[DebuggerHidden]
		[Token(Token = "0x6000122")]
		public <GetPropertiesEnumerable>d__4(int <>1__state) { }

		[Address(RVA = "0xF79944", Offset = "0xF79944", Length = "0x120")]
		[Token(Token = "0x6000125")]
		private void <>m__Finally1() { }

		[Address(RVA = "0xF79314", Offset = "0xF79314", Length = "0x630")]
		[Token(Token = "0x6000124")]
		private override bool MoveNext() { }

		[Address(RVA = "0xF79AE8", Offset = "0xF79AE8", Length = "0x1F4")]
		[DebuggerHidden]
		[Token(Token = "0x6000129")]
		private override IEnumerator<IProperty`1<TSet>> System.Collections.Generic.IEnumerable<Unity.Properties.IProperty<TSet>>.GetEnumerator() { }

		[Address(RVA = "0xF79A64", Offset = "0xF79A64", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000126")]
		private override IProperty<TSet> System.Collections.Generic.IEnumerator<Unity.Properties.IProperty<TSet>>.get_Current() { }

		[Address(RVA = "0xF79CDC", Offset = "0xF79CDC", Length = "0x10")]
		[DebuggerHidden]
		[Token(Token = "0x600012A")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0xF79AC0", Offset = "0xF79AC0", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000128")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xF79A8C", Offset = "0xF79A8C", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x6000127")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xF792B8", Offset = "0xF792B8", Length = "0x5C")]
		[DebuggerHidden]
		[Token(Token = "0x6000123")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x2000046")]
	private class SetElementProperty : Property<TSet, TElement>, ISetElementProperty
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000070")]
		internal TElement m_Value; //Field offset: 0x0

		[Token(Token = "0x17000037")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x104B05C", Offset = "0x104B05C", Length = "0x8")]
			[Token(Token = "0x600011D")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000036")]
		public virtual string Name
		{
			[Address(RVA = "0x104AF60", Offset = "0x104AF60", Length = "0xFC")]
			[Token(Token = "0x600011C")]
			 get { } //Length: 252
		}

		[Token(Token = "0x17000038")]
		public override object ObjectKey
		{
			[Address(RVA = "0x104B0E8", Offset = "0x104B0E8", Length = "0x9C")]
			[Token(Token = "0x6000120")]
			 get { } //Length: 156
		}

		[Address(RVA = "0x104B184", Offset = "0x104B184", Length = "0x10")]
		[Token(Token = "0x6000121")]
		public SetElementProperty() { }

		[Address(RVA = "0x104B05C", Offset = "0x104B05C", Length = "0x8")]
		[Token(Token = "0x600011D")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x104AF60", Offset = "0x104AF60", Length = "0xFC")]
		[Token(Token = "0x600011C")]
		public virtual string get_Name() { }

		[Address(RVA = "0x104B0E8", Offset = "0x104B0E8", Length = "0x9C")]
		[Token(Token = "0x6000120")]
		public override object get_ObjectKey() { }

		[Address(RVA = "0x104B064", Offset = "0x104B064", Length = "0x3C")]
		[Token(Token = "0x600011E")]
		public virtual TElement GetValue(ref TSet container) { }

		[Address(RVA = "0x104B0A0", Offset = "0x104B0A0", Length = "0x48")]
		[Token(Token = "0x600011F")]
		public virtual void SetValue(ref TSet container, TElement value) { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400006F")]
	private readonly SetElementProperty<TSet, TElement> m_Property; //Field offset: 0x0

	[Address(RVA = "0x104B83C", Offset = "0x104B83C", Length = "0xA4")]
	[Token(Token = "0x600011B")]
	public SetPropertyBagBase`2() { }

	[Address(RVA = "0x104B194", Offset = "0x104B194", Length = "0xBC")]
	[Token(Token = "0x6000115")]
	public virtual PropertyCollection<TSet> GetProperties() { }

	[Address(RVA = "0x104B250", Offset = "0x104B250", Length = "0x138")]
	[Token(Token = "0x6000116")]
	public virtual PropertyCollection<TSet> GetProperties(ref TSet container) { }

	[Address(RVA = "0x104B388", Offset = "0x104B388", Length = "0x148")]
	[IteratorStateMachine(typeof(<GetPropertiesEnumerable>d__4))]
	[Token(Token = "0x6000117")]
	private IEnumerable<IProperty`1<TSet>> GetPropertiesEnumerable(TSet container) { }

	[Address(RVA = "0x104B628", Offset = "0x104B628", Length = "0x214")]
	[Token(Token = "0x600011A")]
	public override bool TryGetProperty(ref TSet container, object key, out IProperty<TSet>& property) { }

	[Address(RVA = "0x104B4D0", Offset = "0x104B4D0", Length = "0xAC")]
	[Token(Token = "0x6000118")]
	private override void Unity.Properties.ICollectionPropertyBagAccept<TSet>.Accept(ICollectionPropertyBagVisitor visitor, ref TSet container) { }

	[Address(RVA = "0x104B57C", Offset = "0x104B57C", Length = "0xAC")]
	[Token(Token = "0x6000119")]
	private override void Unity.Properties.ISetPropertyBagAccept<TSet>.Accept(ISetPropertyBagVisitor visitor, ref TSet container) { }

}


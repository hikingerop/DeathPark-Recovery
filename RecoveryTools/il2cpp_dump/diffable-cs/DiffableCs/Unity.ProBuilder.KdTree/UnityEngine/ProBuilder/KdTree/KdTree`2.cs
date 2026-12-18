namespace UnityEngine.ProBuilder.KdTree;

[DataContract]
[Token(Token = "0x2000005")]
internal class KdTree : IEnumerable<KdTreeNode`2<TKey, TValue>>, IEnumerable
{
	[CompilerGenerated]
	[Token(Token = "0x2000006")]
	private sealed class <>c__DisplayClass33_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000D")]
		public Stack<KdTreeNode`2<TKey, TValue>> left; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000E")]
		public Stack<KdTreeNode`2<TKey, TValue>> right; //Field offset: 0x0

		[Address(RVA = "0xF6E82C", Offset = "0xF6E82C", Length = "0x8")]
		[Token(Token = "0x6000016")]
		public <>c__DisplayClass33_0() { }

		[Address(RVA = "0xF6E834", Offset = "0xF6E834", Length = "0x8C")]
		[Token(Token = "0x6000017")]
		internal void <GetEnumerator>b__0(KdTreeNode<TKey, TValue> node) { }

		[Address(RVA = "0xF6E8C0", Offset = "0xF6E8C0", Length = "0x8C")]
		[Token(Token = "0x6000018")]
		internal void <GetEnumerator>b__1(KdTreeNode<TKey, TValue> node) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000007")]
	private sealed class <GetEnumerator>d__33 : IEnumerator<KdTreeNode`2<TKey, TValue>>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000F")]
		private int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000010")]
		private KdTreeNode<TKey, TValue> <>2__current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000011")]
		public KdTree<TKey, TValue> <>4__this; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000012")]
		private <>c__DisplayClass33_0<TKey, TValue> <>8__1; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000013")]
		private Action<KdTreeNode`2<TKey, TValue>> <addLeft>5__2; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000014")]
		private Action<KdTreeNode`2<TKey, TValue>> <addRight>5__3; //Field offset: 0x0

		[Token(Token = "0x17000005")]
		private override KdTreeNode<TKey, TValue> System.Collections.Generic.IEnumerator<UnityEngine.ProBuilder.KdTree.KdTreeNode<TKey,TValue>>.Current
		{
			[Address(RVA = "0xF78034", Offset = "0xF78034", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600001C")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000006")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xF78070", Offset = "0xF78070", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600001E")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xF77D08", Offset = "0xF77D08", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000019")]
		public <GetEnumerator>d__33(int <>1__state) { }

		[Address(RVA = "0xF77D34", Offset = "0xF77D34", Length = "0x300")]
		[Token(Token = "0x600001B")]
		private override bool MoveNext() { }

		[Address(RVA = "0xF78034", Offset = "0xF78034", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600001C")]
		private override KdTreeNode<TKey, TValue> System.Collections.Generic.IEnumerator<UnityEngine.ProBuilder.KdTree.KdTreeNode<TKey,TValue>>.get_Current() { }

		[Address(RVA = "0xF78070", Offset = "0xF78070", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600001E")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xF7803C", Offset = "0xF7803C", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x600001D")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xF77D30", Offset = "0xF77D30", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600001A")]
		private override void System.IDisposable.Dispose() { }

	}

	[DataMember]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000008")]
	private int dimensions; //Field offset: 0x0
	[DataMember]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000009")]
	private ITypeMath<TKey> typeMath; //Field offset: 0x0
	[DataMember]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400000A")]
	private KdTreeNode<TKey, TValue> root; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400000B")]
	private AddDuplicateBehavior <AddDuplicateBehavior>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400000C")]
	private int <Count>k__BackingField; //Field offset: 0x0

	[DataMember]
	[Token(Token = "0x17000003")]
	public private AddDuplicateBehavior AddDuplicateBehavior
	{
		[Address(RVA = "0x10032B4", Offset = "0x10032B4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600000B")]
		 get { } //Length: 8
		[Address(RVA = "0x10032BC", Offset = "0x10032BC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600000C")]
		private set { } //Length: 8
	}

	[DataMember]
	[Token(Token = "0x17000004")]
	public private override int Count
	{
		[Address(RVA = "0x1004748", Offset = "0x1004748", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000010")]
		 get { } //Length: 8
		[Address(RVA = "0x1004750", Offset = "0x1004750", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000011")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1003240", Offset = "0x1003240", Length = "0x34")]
	[Token(Token = "0x6000009")]
	public KdTree`2(int dimensions, ITypeMath<TKey> typeMath) { }

	[Address(RVA = "0x1003274", Offset = "0x1003274", Length = "0x40")]
	[Token(Token = "0x600000A")]
	public KdTree`2(int dimensions, ITypeMath<TKey> typeMath, AddDuplicateBehavior addDuplicateBehavior) { }

	[Address(RVA = "0x10032C4", Offset = "0x10032C4", Length = "0x660")]
	[Token(Token = "0x600000D")]
	public override bool Add(TKey[] point, TValue value) { }

	[Address(RVA = "0x1003924", Offset = "0x1003924", Length = "0xAAC")]
	[Token(Token = "0x600000E")]
	private void AddNearestNeighbours(KdTreeNode<TKey, TValue> node, TKey[] target, HyperRect<TKey> rect, int depth, NearestNeighbourList<KdTreeNode`2<TKey, TValue>, TKey> nearestNeighbours, TKey maxSearchRadiusSquared) { }

	[Address(RVA = "0x1004758", Offset = "0x1004758", Length = "0x1C0")]
	[Token(Token = "0x6000012")]
	private void AddNodeToStringBuilder(KdTreeNode<TKey, TValue> node, StringBuilder sb, int depth) { }

	[Address(RVA = "0x10032B4", Offset = "0x10032B4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600000B")]
	public AddDuplicateBehavior get_AddDuplicateBehavior() { }

	[Address(RVA = "0x1004748", Offset = "0x1004748", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000010")]
	public override int get_Count() { }

	[Address(RVA = "0x10049D0", Offset = "0x10049D0", Length = "0x70")]
	[IteratorStateMachine(typeof(<GetEnumerator>d__33))]
	[Token(Token = "0x6000014")]
	public override IEnumerator<KdTreeNode`2<TKey, TValue>> GetEnumerator() { }

	[Address(RVA = "0x10043D0", Offset = "0x10043D0", Length = "0x378")]
	[Token(Token = "0x600000F")]
	public override KdTreeNode<TKey, TValue>[] RadialSearch(TKey[] center, TKey radius, int count) { }

	[Address(RVA = "0x10032BC", Offset = "0x10032BC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600000C")]
	private void set_AddDuplicateBehavior(AddDuplicateBehavior value) { }

	[Address(RVA = "0x1004750", Offset = "0x1004750", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000011")]
	private void set_Count(int value) { }

	[Address(RVA = "0x1004A40", Offset = "0x1004A40", Length = "0x10")]
	[Token(Token = "0x6000015")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0x1004918", Offset = "0x1004918", Length = "0xB8")]
	[Token(Token = "0x6000013")]
	public virtual string ToString() { }

}


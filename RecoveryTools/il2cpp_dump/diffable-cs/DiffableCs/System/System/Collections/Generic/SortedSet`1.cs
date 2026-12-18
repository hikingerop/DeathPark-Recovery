namespace System.Collections.Generic;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ICollectionDebugView`1))]
[Token(Token = "0x20001B2")]
public class SortedSet : ISet<T>, ICollection<T>, IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T>, ISerializable, IDeserializationCallback
{
	[CompilerGenerated]
	[Token(Token = "0x20001B5")]
	private sealed class <>c__DisplayClass52_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400063F")]
		public int index; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000640")]
		public int count; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000641")]
		public T[] array; //Field offset: 0x0

		[Address(RVA = "0xF6F594", Offset = "0xF6F594", Length = "0x8")]
		[Token(Token = "0x6000B5F")]
		public <>c__DisplayClass52_0() { }

		[Address(RVA = "0xF6F59C", Offset = "0xF6F59C", Length = "0x160")]
		[Token(Token = "0x6000B60")]
		internal bool <CopyTo>b__0(Node<T> node) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001B6")]
	private sealed class <>c__DisplayClass53_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000642")]
		public int index; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000643")]
		public Object[] objects; //Field offset: 0x0

		[Address(RVA = "0xF6F6FC", Offset = "0xF6F6FC", Length = "0x8")]
		[Token(Token = "0x6000B61")]
		public <>c__DisplayClass53_0() { }

		[Address(RVA = "0xF6F704", Offset = "0xF6F704", Length = "0x154")]
		[Token(Token = "0x6000B62")]
		internal bool <System.Collections.ICollection.CopyTo>b__0(Node<T> node) { }

	}

	[Token(Token = "0x20001B4")]
	internal struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator, ISerializable, IDeserializationCallback
	{
		[Token(Token = "0x4000639")]
		private static readonly Node<T> s_dummyNode; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400063A")]
		private SortedSet<T> _tree; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400063B")]
		private int _version; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400063C")]
		private Stack<Node<T>> _stack; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400063D")]
		private Node<T> _current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400063E")]
		private bool _reverse; //Field offset: 0x0

		[Token(Token = "0x1700025B")]
		public override T Current
		{
			[Address(RVA = "0xFDCC80", Offset = "0xFDCC80", Length = "0x140")]
			[Token(Token = "0x6000B59")]
			 get { } //Length: 320
		}

		[Token(Token = "0x1700025D")]
		internal bool NotStartedOrEnded
		{
			[Address(RVA = "0xFDCF18", Offset = "0xFDCF18", Length = "0x10")]
			[Token(Token = "0x6000B5B")]
			internal get { } //Length: 16
		}

		[Token(Token = "0x1700025C")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xFDCDC0", Offset = "0xFDCDC0", Length = "0x158")]
			[Token(Token = "0x6000B5A")]
			private get { } //Length: 344
		}

		[Address(RVA = "0xFDD09C", Offset = "0xFDD09C", Length = "0x1C4")]
		[Token(Token = "0x6000B5E")]
		private static Enumerator() { }

		[Address(RVA = "0xFDC294", Offset = "0xFDC294", Length = "0x88")]
		[Token(Token = "0x6000B52")]
		internal Enumerator(SortedSet<T> set) { }

		[Address(RVA = "0xFDC31C", Offset = "0xFDC31C", Length = "0x180")]
		[Token(Token = "0x6000B53")]
		internal Enumerator(SortedSet<T> set, bool reverse) { }

		[Address(RVA = "0xFDCC7C", Offset = "0xFDCC7C", Length = "0x4")]
		[Token(Token = "0x6000B58")]
		public override void Dispose() { }

		[Address(RVA = "0xFDCC80", Offset = "0xFDCC80", Length = "0x140")]
		[Token(Token = "0x6000B59")]
		public override T get_Current() { }

		[Address(RVA = "0xFDCF18", Offset = "0xFDCF18", Length = "0x10")]
		[Token(Token = "0x6000B5B")]
		internal bool get_NotStartedOrEnded() { }

		[Address(RVA = "0xFDC504", Offset = "0xFDC504", Length = "0x314")]
		[Token(Token = "0x6000B56")]
		private void Initialize() { }

		[Address(RVA = "0xFDC818", Offset = "0xFDC818", Length = "0x464")]
		[Token(Token = "0x6000B57")]
		public override bool MoveNext() { }

		[Address(RVA = "0xFDCF28", Offset = "0xFDCF28", Length = "0xF8")]
		[Token(Token = "0x6000B5C")]
		internal void Reset() { }

		[Address(RVA = "0xFDCDC0", Offset = "0xFDCDC0", Length = "0x158")]
		[Token(Token = "0x6000B5A")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xFDD020", Offset = "0xFDD020", Length = "0x7C")]
		[Token(Token = "0x6000B5D")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xFDC4D0", Offset = "0xFDC4D0", Length = "0x34")]
		[Token(Token = "0x6000B55")]
		private override void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

		[Address(RVA = "0xFDC49C", Offset = "0xFDC49C", Length = "0x34")]
		[Token(Token = "0x6000B54")]
		private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	}

	[Token(Token = "0x20001B3")]
	public sealed class Node
	{
		[CompilerGenerated]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000635")]
		private T <Item>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000636")]
		private Node<T> <Left>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000637")]
		private Node<T> <Right>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000638")]
		private NodeColor <Color>k__BackingField; //Field offset: 0x0

		[Token(Token = "0x17000256")]
		public NodeColor Color
		{
			[Address(RVA = "0x1022318", Offset = "0x1022318", Length = "0x28")]
			[CompilerGenerated]
			[Token(Token = "0x6000B40")]
			 get { } //Length: 40
			[Address(RVA = "0x1022340", Offset = "0x1022340", Length = "0x48")]
			[CompilerGenerated]
			[Token(Token = "0x6000B41")]
			 set { } //Length: 72
		}

		[Token(Token = "0x17000259")]
		public bool Is2Node
		{
			[Address(RVA = "0x1022400", Offset = "0x1022400", Length = "0xDC")]
			[Token(Token = "0x6000B44")]
			 get { } //Length: 220
		}

		[Token(Token = "0x1700025A")]
		public bool Is4Node
		{
			[Address(RVA = "0x10224DC", Offset = "0x10224DC", Length = "0xA0")]
			[Token(Token = "0x6000B45")]
			 get { } //Length: 160
		}

		[Token(Token = "0x17000257")]
		public bool IsBlack
		{
			[Address(RVA = "0x1022388", Offset = "0x1022388", Length = "0x3C")]
			[Token(Token = "0x6000B42")]
			 get { } //Length: 60
		}

		[Token(Token = "0x17000258")]
		public bool IsRed
		{
			[Address(RVA = "0x10223C4", Offset = "0x10223C4", Length = "0x3C")]
			[Token(Token = "0x6000B43")]
			 get { } //Length: 60
		}

		[Token(Token = "0x17000253")]
		public T Item
		{
			[Address(RVA = "0x1022148", Offset = "0x1022148", Length = "0x40")]
			[CompilerGenerated]
			[Token(Token = "0x6000B3A")]
			 get { } //Length: 64
			[Address(RVA = "0x1022188", Offset = "0x1022188", Length = "0xB0")]
			[CompilerGenerated]
			[Token(Token = "0x6000B3B")]
			 set { } //Length: 176
		}

		[Token(Token = "0x17000254")]
		public Node<T> Left
		{
			[Address(RVA = "0x1022238", Offset = "0x1022238", Length = "0x28")]
			[CompilerGenerated]
			[Token(Token = "0x6000B3C")]
			 get { } //Length: 40
			[Address(RVA = "0x1022260", Offset = "0x1022260", Length = "0x48")]
			[CompilerGenerated]
			[Token(Token = "0x6000B3D")]
			 set { } //Length: 72
		}

		[Token(Token = "0x17000255")]
		public Node<T> Right
		{
			[Address(RVA = "0x10222A8", Offset = "0x10222A8", Length = "0x28")]
			[CompilerGenerated]
			[Token(Token = "0x6000B3E")]
			 get { } //Length: 40
			[Address(RVA = "0x10222D0", Offset = "0x10222D0", Length = "0x48")]
			[CompilerGenerated]
			[Token(Token = "0x6000B3F")]
			 set { } //Length: 72
		}

		[Address(RVA = "0x1021F3C", Offset = "0x1021F3C", Length = "0x13C")]
		[Token(Token = "0x6000B37")]
		public Node(T item, NodeColor color) { }

		[Address(RVA = "0x102257C", Offset = "0x102257C", Length = "0x50")]
		[Token(Token = "0x6000B46")]
		public void ColorBlack() { }

		[Address(RVA = "0x10225CC", Offset = "0x10225CC", Length = "0x54")]
		[Token(Token = "0x6000B47")]
		public void ColorRed() { }

		[Address(RVA = "0x1022318", Offset = "0x1022318", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x6000B40")]
		public NodeColor get_Color() { }

		[Address(RVA = "0x1022400", Offset = "0x1022400", Length = "0xDC")]
		[Token(Token = "0x6000B44")]
		public bool get_Is2Node() { }

		[Address(RVA = "0x10224DC", Offset = "0x10224DC", Length = "0xA0")]
		[Token(Token = "0x6000B45")]
		public bool get_Is4Node() { }

		[Address(RVA = "0x1022388", Offset = "0x1022388", Length = "0x3C")]
		[Token(Token = "0x6000B42")]
		public bool get_IsBlack() { }

		[Address(RVA = "0x10223C4", Offset = "0x10223C4", Length = "0x3C")]
		[Token(Token = "0x6000B43")]
		public bool get_IsRed() { }

		[Address(RVA = "0x1022148", Offset = "0x1022148", Length = "0x40")]
		[CompilerGenerated]
		[Token(Token = "0x6000B3A")]
		public T get_Item() { }

		[Address(RVA = "0x1022238", Offset = "0x1022238", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x6000B3C")]
		public Node<T> get_Left() { }

		[Address(RVA = "0x10222A8", Offset = "0x10222A8", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x6000B3E")]
		public Node<T> get_Right() { }

		[Address(RVA = "0x1022620", Offset = "0x1022620", Length = "0xAC")]
		[Token(Token = "0x6000B48")]
		public TreeRotation GetRotation(Node<T> current, Node<T> sibling) { }

		[Address(RVA = "0x10226CC", Offset = "0x10226CC", Length = "0x90")]
		[Token(Token = "0x6000B49")]
		public Node<T> GetSibling(Node<T> node) { }

		[Address(RVA = "0x1022078", Offset = "0x1022078", Length = "0x64")]
		[Token(Token = "0x6000B38")]
		public static bool IsNonNullRed(Node<T> node) { }

		[Address(RVA = "0x10220DC", Offset = "0x10220DC", Length = "0x6C")]
		[Token(Token = "0x6000B39")]
		public static bool IsNullOrBlack(Node<T> node) { }

		[Address(RVA = "0x1022F24", Offset = "0x1022F24", Length = "0xAC")]
		[Token(Token = "0x6000B50")]
		public void Merge2Nodes() { }

		[Address(RVA = "0x1022FD0", Offset = "0x1022FD0", Length = "0xA8")]
		[Token(Token = "0x6000B51")]
		public void ReplaceChild(Node<T> child, Node<T> newChild) { }

		[Address(RVA = "0x1022808", Offset = "0x1022808", Length = "0x194")]
		[Token(Token = "0x6000B4B")]
		public Node<T> Rotate(TreeRotation rotation) { }

		[Address(RVA = "0x102299C", Offset = "0x102299C", Length = "0xF8")]
		[Token(Token = "0x6000B4C")]
		public Node<T> RotateLeft() { }

		[Address(RVA = "0x1022A94", Offset = "0x1022A94", Length = "0x1CC")]
		[Token(Token = "0x6000B4D")]
		public Node<T> RotateLeftRight() { }

		[Address(RVA = "0x1022C60", Offset = "0x1022C60", Length = "0xF8")]
		[Token(Token = "0x6000B4E")]
		public Node<T> RotateRight() { }

		[Address(RVA = "0x1022D58", Offset = "0x1022D58", Length = "0x1CC")]
		[Token(Token = "0x6000B4F")]
		public Node<T> RotateRightLeft() { }

		[Address(RVA = "0x1022340", Offset = "0x1022340", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6000B41")]
		public void set_Color(NodeColor value) { }

		[Address(RVA = "0x1022188", Offset = "0x1022188", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000B3B")]
		public void set_Item(T value) { }

		[Address(RVA = "0x1022260", Offset = "0x1022260", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6000B3D")]
		public void set_Left(Node<T> value) { }

		[Address(RVA = "0x10222D0", Offset = "0x10222D0", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6000B3F")]
		public void set_Right(Node<T> value) { }

		[Address(RVA = "0x102275C", Offset = "0x102275C", Length = "0xAC")]
		[Token(Token = "0x6000B4A")]
		public void Split4Node() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400062F")]
	private Node<T> root; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000630")]
	private IComparer<T> comparer; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000631")]
	private int count; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000632")]
	private int version; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000633")]
	private object _syncRoot; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000634")]
	private SerializationInfo siInfo; //Field offset: 0x0

	[Token(Token = "0x1700024F")]
	public override int Count
	{
		[Address(RVA = "0x1057B3C", Offset = "0x1057B3C", Length = "0x24")]
		[Token(Token = "0x6000B1A")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000250")]
	private override bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		[Address(RVA = "0x1057B60", Offset = "0x1057B60", Length = "0x8")]
		[Token(Token = "0x6000B1B")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000251")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0x1057B68", Offset = "0x1057B68", Length = "0x8")]
		[Token(Token = "0x6000B1C")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000252")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0x1057B70", Offset = "0x1057B70", Length = "0x74")]
		[Token(Token = "0x6000B1D")]
		private get { } //Length: 116
	}

	[Address(RVA = "0x10578B8", Offset = "0x10578B8", Length = "0x38")]
	[Token(Token = "0x6000B16")]
	public SortedSet`1() { }

	[Address(RVA = "0x10578F0", Offset = "0x10578F0", Length = "0x4C")]
	[Token(Token = "0x6000B17")]
	public SortedSet`1(IComparer<T> comparer) { }

	[Address(RVA = "0x105793C", Offset = "0x105793C", Length = "0x28")]
	[Token(Token = "0x6000B18")]
	protected SortedSet`1(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1057BF0", Offset = "0x1057BF0", Length = "0xC0")]
	[Token(Token = "0x6000B20")]
	public override bool Add(T item) { }

	[Address(RVA = "0x1057D8C", Offset = "0x1057D8C", Length = "0x4DC")]
	[Token(Token = "0x6000B22")]
	internal override bool AddIfNotPresent(T item) { }

	[Address(RVA = "0x1058890", Offset = "0x1058890", Length = "0x14")]
	[Token(Token = "0x6000B25")]
	public override void Clear() { }

	[Address(RVA = "0x10588A4", Offset = "0x10588A4", Length = "0xC0")]
	[Token(Token = "0x6000B26")]
	public override bool Contains(T item) { }

	[Address(RVA = "0x10589C0", Offset = "0x10589C0", Length = "0x228")]
	[Token(Token = "0x6000B28")]
	public void CopyTo(T[] array, int index, int count) { }

	[Address(RVA = "0x1058964", Offset = "0x1058964", Length = "0x5C")]
	[Token(Token = "0x6000B27")]
	public override void CopyTo(T[] array, int index) { }

	[Address(RVA = "0x1058328", Offset = "0x1058328", Length = "0x568")]
	[Token(Token = "0x6000B24")]
	internal override bool DoRemove(T item) { }

	[Address(RVA = "0x1059544", Offset = "0x1059544", Length = "0x234")]
	[Token(Token = "0x6000B30")]
	internal override Node<T> FindNode(T item) { }

	[Address(RVA = "0x1057B3C", Offset = "0x1057B3C", Length = "0x24")]
	[Token(Token = "0x6000B1A")]
	public override int get_Count() { }

	[Address(RVA = "0x1058FD0", Offset = "0x1058FD0", Length = "0x24")]
	[Token(Token = "0x6000B2A")]
	public Enumerator<T> GetEnumerator() { }

	[Address(RVA = "0x1059798", Offset = "0x1059798", Length = "0x22C")]
	[Token(Token = "0x6000B33")]
	protected override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1057964", Offset = "0x1057964", Length = "0x1D8")]
	[Token(Token = "0x6000B19")]
	internal override bool InOrderTreeWalk(TreeWalkPredicate<T> action) { }

	[Address(RVA = "0x10590CC", Offset = "0x10590CC", Length = "0x194")]
	[Token(Token = "0x6000B2D")]
	private void InsertionBalance(Node<T> current, ref Node<T> parent, Node<T> grandParent, Node<T> greatGrandParent) { }

	[Address(RVA = "0x1057BE8", Offset = "0x1057BE8", Length = "0x8")]
	[Token(Token = "0x6000B1F")]
	internal override bool IsWithinRange(T item) { }

	[Address(RVA = "0x1059E30", Offset = "0x1059E30", Length = "0x30")]
	[Token(Token = "0x6000B36")]
	private static int Log2(int value) { }

	[Address(RVA = "0x10599D4", Offset = "0x10599D4", Length = "0x45C")]
	[Token(Token = "0x6000B35")]
	protected override void OnDeserialization(object sender) { }

	[Address(RVA = "0x1058268", Offset = "0x1058268", Length = "0xC0")]
	[Token(Token = "0x6000B23")]
	public override bool Remove(T item) { }

	[Address(RVA = "0x1059260", Offset = "0x1059260", Length = "0x2C")]
	[Token(Token = "0x6000B2E")]
	private void ReplaceChildOrRoot(Node<T> parent, Node<T> child, Node<T> newChild) { }

	[Address(RVA = "0x105928C", Offset = "0x105928C", Length = "0x2B8")]
	[Token(Token = "0x6000B2F")]
	private void ReplaceNode(Node<T> match, Node<T> parentOfMatch, Node<T> successor, Node<T> parentOfSuccessor) { }

	[Address(RVA = "0x1057CB0", Offset = "0x1057CB0", Length = "0xDC")]
	[Token(Token = "0x6000B21")]
	private override void System.Collections.Generic.ICollection<T>.Add(T item) { }

	[Address(RVA = "0x1057B60", Offset = "0x1057B60", Length = "0x8")]
	[Token(Token = "0x6000B1B")]
	private override bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	[Address(RVA = "0x1058FF4", Offset = "0x1058FF4", Length = "0x6C")]
	[Token(Token = "0x6000B2B")]
	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	[Address(RVA = "0x1058BE8", Offset = "0x1058BE8", Length = "0x3E8")]
	[Token(Token = "0x6000B29")]
	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	[Address(RVA = "0x1057B68", Offset = "0x1057B68", Length = "0x8")]
	[Token(Token = "0x6000B1C")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0x1057B70", Offset = "0x1057B70", Length = "0x74")]
	[Token(Token = "0x6000B1D")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

	[Address(RVA = "0x1059060", Offset = "0x1059060", Length = "0x6C")]
	[Token(Token = "0x6000B2C")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0x10599C4", Offset = "0x10599C4", Length = "0x10")]
	[Token(Token = "0x6000B34")]
	private override void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	[Address(RVA = "0x1059788", Offset = "0x1059788", Length = "0x10")]
	[Token(Token = "0x6000B32")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1059778", Offset = "0x1059778", Length = "0x10")]
	[Token(Token = "0x6000B31")]
	internal void UpdateVersion() { }

	[Address(RVA = "0x1057BE4", Offset = "0x1057BE4", Length = "0x4")]
	[Token(Token = "0x6000B1E")]
	internal override void VersionCheck() { }

}


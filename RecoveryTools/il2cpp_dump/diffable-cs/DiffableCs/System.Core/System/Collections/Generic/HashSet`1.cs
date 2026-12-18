namespace System.Collections.Generic;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ICollectionDebugView`1))]
[Token(Token = "0x2000286")]
public class HashSet : ICollection<T>, IEnumerable<T>, IEnumerable, ISet<T>, IReadOnlyCollection<T>, ISerializable, IDeserializationCallback
{
	[Token(Token = "0x2000287")]
	public struct ElementCount
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400049F")]
		internal int uniqueCount; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004A0")]
		internal int unfoundCount; //Field offset: 0x0

	}

	[Token(Token = "0x2000289")]
	internal struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004A4")]
		private HashSet<T> _set; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004A5")]
		private int _index; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004A6")]
		private int _version; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004A7")]
		private T _current; //Field offset: 0x0

		[Token(Token = "0x1700028A")]
		public override T Current
		{
			[Address(RVA = "0xFD7F94", Offset = "0xFD7F94", Length = "0x8C")]
			[Token(Token = "0x6000CE6")]
			 get { } //Length: 140
		}

		[Token(Token = "0x1700028B")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xFD8020", Offset = "0xFD8020", Length = "0x258")]
			[Token(Token = "0x6000CE7")]
			private get { } //Length: 600
		}

		[Address(RVA = "0xFD78FC", Offset = "0xFD78FC", Length = "0x154")]
		[Token(Token = "0x6000CE3")]
		internal Enumerator(HashSet<T> set) { }

		[Address(RVA = "0xFD7A50", Offset = "0xFD7A50", Length = "0x4")]
		[Token(Token = "0x6000CE4")]
		public override void Dispose() { }

		[Address(RVA = "0xFD7F94", Offset = "0xFD7F94", Length = "0x8C")]
		[Token(Token = "0x6000CE6")]
		public override T get_Current() { }

		[Address(RVA = "0xFD7A54", Offset = "0xFD7A54", Length = "0x540")]
		[Token(Token = "0x6000CE5")]
		public override bool MoveNext() { }

		[Address(RVA = "0xFD8020", Offset = "0xFD8020", Length = "0x258")]
		[Token(Token = "0x6000CE7")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xFD8278", Offset = "0xFD8278", Length = "0x17C")]
		[Token(Token = "0x6000CE8")]
		private override void System.Collections.IEnumerator.Reset() { }

	}

	[Token(Token = "0x2000288")]
	public struct Slot
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004A1")]
		internal int hashCode; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004A2")]
		internal int next; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004A3")]
		internal T value; //Field offset: 0x0

	}

	[Token(Token = "0x4000490")]
	private const int Lower31BitMask = 2147483647; //Field offset: 0x0
	[Token(Token = "0x4000491")]
	private const int StackAllocThreshold = 100; //Field offset: 0x0
	[Token(Token = "0x4000492")]
	private const int ShrinkThreshold = 3; //Field offset: 0x0
	[Token(Token = "0x4000493")]
	private const string CapacityName = "Capacity"; //Field offset: 0x0
	[Token(Token = "0x4000494")]
	private const string ElementsName = "Elements"; //Field offset: 0x0
	[Token(Token = "0x4000495")]
	private const string ComparerName = "Comparer"; //Field offset: 0x0
	[Token(Token = "0x4000496")]
	private const string VersionName = "Version"; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000497")]
	private Int32[] _buckets; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000498")]
	private Slot<T>[] _slots; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000499")]
	private int _count; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400049A")]
	private int _lastIndex; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400049B")]
	private int _freeList; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400049C")]
	private IEqualityComparer<T> _comparer; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400049D")]
	private int _version; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400049E")]
	private SerializationInfo _siInfo; //Field offset: 0x0

	[Token(Token = "0x17000289")]
	public IEqualityComparer<T> Comparer
	{
		[Address(RVA = "0xFF7338", Offset = "0xFF7338", Length = "0x8")]
		[Token(Token = "0x6000CD7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000287")]
	public override int Count
	{
		[Address(RVA = "0xFF5A28", Offset = "0xFF5A28", Length = "0x8")]
		[Token(Token = "0x6000CC9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000288")]
	private override bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		[Address(RVA = "0xFF5A30", Offset = "0xFF5A30", Length = "0x8")]
		[Token(Token = "0x6000CCA")]
		private get { } //Length: 8
	}

	[Address(RVA = "0xFF4760", Offset = "0xFF4760", Length = "0x44")]
	[Token(Token = "0x6000CBC")]
	public HashSet`1() { }

	[Address(RVA = "0xFF47A4", Offset = "0xFF47A4", Length = "0x54")]
	[Token(Token = "0x6000CBD")]
	public HashSet`1(IEqualityComparer<T> comparer) { }

	[Address(RVA = "0xFF47F8", Offset = "0xFF47F8", Length = "0x4C")]
	[Token(Token = "0x6000CBE")]
	public HashSet`1(int capacity) { }

	[Address(RVA = "0xFF4844", Offset = "0xFF4844", Length = "0x4C")]
	[Token(Token = "0x6000CBF")]
	public HashSet`1(IEnumerable<T> collection) { }

	[Address(RVA = "0xFF4890", Offset = "0xFF4890", Length = "0x234")]
	[Token(Token = "0x6000CC0")]
	public HashSet`1(IEnumerable<T> collection, IEqualityComparer<T> comparer) { }

	[Address(RVA = "0xFF4AC4", Offset = "0xFF4AC4", Length = "0x28")]
	[Token(Token = "0x6000CC1")]
	protected HashSet`1(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0xFF4EA8", Offset = "0xFF4EA8", Length = "0x9C")]
	[Token(Token = "0x6000CC3")]
	public HashSet`1(int capacity, IEqualityComparer<T> comparer) { }

	[Address(RVA = "0xFF6290", Offset = "0xFF6290", Length = "0xE0")]
	[Token(Token = "0x6000CD0")]
	public override bool Add(T item) { }

	[Address(RVA = "0xFF7990", Offset = "0xFF7990", Length = "0x5EC")]
	[Token(Token = "0x6000CDC")]
	private bool AddIfNotPresent(T value) { }

	[Address(RVA = "0xFF7F7C", Offset = "0xFF7F7C", Length = "0x238")]
	[Token(Token = "0x6000CDD")]
	private void AddValue(int index, int hashCode, T value) { }

	[Address(RVA = "0xFF9124", Offset = "0xFF9124", Length = "0x6C")]
	[Token(Token = "0x6000CE1")]
	private static bool AreEqualityComparersEqual(HashSet<T> set1, HashSet<T> set2) { }

	[Address(RVA = "0xFF8930", Offset = "0xFF8930", Length = "0x7F4")]
	[Token(Token = "0x6000CE0")]
	private ElementCount<T> CheckUniqueAndUnfoundElements(IEnumerable<T> other, bool returnIfUnfound) { }

	[Address(RVA = "0xFF5020", Offset = "0xFF5020", Length = "0x60")]
	[Token(Token = "0x6000CC5")]
	public override void Clear() { }

	[Address(RVA = "0xFF5080", Offset = "0xFF5080", Length = "0x3B0")]
	[Token(Token = "0x6000CC6")]
	public override bool Contains(T item) { }

	[Address(RVA = "0xFF81B4", Offset = "0xFF81B4", Length = "0x3E0")]
	[Token(Token = "0x6000CDE")]
	private bool ContainsAllElements(IEnumerable<T> other) { }

	[Address(RVA = "0xFF4AEC", Offset = "0xFF4AEC", Length = "0x3BC")]
	[Token(Token = "0x6000CC2")]
	private void CopyFrom(HashSet<T> source) { }

	[Address(RVA = "0xFF6DC4", Offset = "0xFF6DC4", Length = "0x18")]
	[Token(Token = "0x6000CD4")]
	public void CopyTo(T[] array) { }

	[Address(RVA = "0xFF5430", Offset = "0xFF5430", Length = "0x14")]
	[Token(Token = "0x6000CC7")]
	public override void CopyTo(T[] array, int arrayIndex) { }

	[Address(RVA = "0xFF6DDC", Offset = "0xFF6DDC", Length = "0x2AC")]
	[Token(Token = "0x6000CD5")]
	public void CopyTo(T[] array, int arrayIndex, int count) { }

	[Address(RVA = "0xFF6778", Offset = "0xFF6778", Length = "0x44C")]
	[Token(Token = "0x6000CD2")]
	public override void ExceptWith(IEnumerable<T> other) { }

	[Address(RVA = "0xFF7338", Offset = "0xFF7338", Length = "0x8")]
	[Token(Token = "0x6000CD7")]
	public IEqualityComparer<T> get_Comparer() { }

	[Address(RVA = "0xFF5A28", Offset = "0xFF5A28", Length = "0x8")]
	[Token(Token = "0x6000CC9")]
	public override int get_Count() { }

	[Address(RVA = "0xFF5A38", Offset = "0xFF5A38", Length = "0xAC")]
	[Token(Token = "0x6000CCB")]
	public Enumerator<T> GetEnumerator() { }

	[Address(RVA = "0xFF5C3C", Offset = "0xFF5C3C", Length = "0x214")]
	[Token(Token = "0x6000CCE")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0xFF770C", Offset = "0xFF770C", Length = "0xC8")]
	[Token(Token = "0x6000CDA")]
	private void IncreaseCapacity() { }

	[Address(RVA = "0xFF7644", Offset = "0xFF7644", Length = "0xC8")]
	[Token(Token = "0x6000CD9")]
	private int Initialize(int capacity) { }

	[Address(RVA = "0xFF9190", Offset = "0xFF9190", Length = "0x1A8")]
	[Token(Token = "0x6000CE2")]
	private int InternalGetHashCode(T item) { }

	[Address(RVA = "0xFF8594", Offset = "0xFF8594", Length = "0x39C")]
	[Token(Token = "0x6000CDF")]
	private int InternalIndexOf(T item) { }

	[Address(RVA = "0xFF5E50", Offset = "0xFF5E50", Length = "0x440")]
	[Token(Token = "0x6000CCF")]
	public override void OnDeserialization(object sender) { }

	[Address(RVA = "0xFF5444", Offset = "0xFF5444", Length = "0x5E4")]
	[Token(Token = "0x6000CC8")]
	public override bool Remove(T item) { }

	[Address(RVA = "0xFF7088", Offset = "0xFF7088", Length = "0x2B0")]
	[Token(Token = "0x6000CD6")]
	public int RemoveWhere(Predicate<T> match) { }

	[Address(RVA = "0xFF77D4", Offset = "0xFF77D4", Length = "0x1BC")]
	[Token(Token = "0x6000CDB")]
	private void SetCapacity(int newSize) { }

	[Address(RVA = "0xFF6BC4", Offset = "0xFF6BC4", Length = "0x200")]
	[Token(Token = "0x6000CD3")]
	public override bool SetEquals(IEnumerable<T> other) { }

	[Address(RVA = "0xFF4F44", Offset = "0xFF4F44", Length = "0xDC")]
	[Token(Token = "0x6000CC4")]
	private override void System.Collections.Generic.ICollection<T>.Add(T item) { }

	[Address(RVA = "0xFF5A30", Offset = "0xFF5A30", Length = "0x8")]
	[Token(Token = "0x6000CCA")]
	private override bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	[Address(RVA = "0xFF5AE4", Offset = "0xFF5AE4", Length = "0xAC")]
	[Token(Token = "0x6000CCC")]
	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	[Address(RVA = "0xFF5B90", Offset = "0xFF5B90", Length = "0xAC")]
	[Token(Token = "0x6000CCD")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0xFF7340", Offset = "0xFF7340", Length = "0x304")]
	[Token(Token = "0x6000CD8")]
	public void TrimExcess() { }

	[Address(RVA = "0xFF6370", Offset = "0xFF6370", Length = "0x408")]
	[Token(Token = "0x6000CD1")]
	public override void UnionWith(IEnumerable<T> other) { }

}


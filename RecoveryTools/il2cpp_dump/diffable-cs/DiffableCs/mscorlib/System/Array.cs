namespace System;

[Token(Token = "0x2000140")]
public abstract class Array : ICollection, IEnumerable, IList, IStructuralComparable, IStructuralEquatable, ICloneable
{
	[Token(Token = "0x2000141")]
	private sealed class ArrayEnumerator : IEnumerator, ICloneable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004AF")]
		private Array _array; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40004B0")]
		private int _index; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40004B1")]
		private int _endIndex; //Field offset: 0x1C

		[Token(Token = "0x17000111")]
		public override object Current
		{
			[Address(RVA = "0x12BDB30", Offset = "0x12BDB30", Length = "0x10C")]
			[Token(Token = "0x6000CB7")]
			 get { } //Length: 268
		}

		[Address(RVA = "0x12BDAAC", Offset = "0x12BDAAC", Length = "0x48")]
		[Token(Token = "0x6000CB3")]
		internal ArrayEnumerator(Array array) { }

		[Address(RVA = "0x12BDB28", Offset = "0x12BDB28", Length = "0x8")]
		[Token(Token = "0x6000CB6")]
		public override object Clone() { }

		[Address(RVA = "0x12BDB30", Offset = "0x12BDB30", Length = "0x10C")]
		[Token(Token = "0x6000CB7")]
		public override object get_Current() { }

		[Address(RVA = "0x12BDAF4", Offset = "0x12BDAF4", Length = "0x28")]
		[Token(Token = "0x6000CB4")]
		public override bool MoveNext() { }

		[Address(RVA = "0x12BDB1C", Offset = "0x12BDB1C", Length = "0xC")]
		[Token(Token = "0x6000CB5")]
		public override void Reset() { }

	}

	[Token(Token = "0x2000144")]
	public class EmptyInternalEnumerator : IEnumerator<T>, IDisposable, IEnumerator
	{
		[Token(Token = "0x40004B7")]
		public static readonly EmptyInternalEnumerator<T> Value; //Field offset: 0x0

		[Token(Token = "0x17000114")]
		public override T Current
		{
			[Address(RVA = "0xFD3474", Offset = "0xFD3474", Length = "0x48")]
			[Token(Token = "0x6000CC0")]
			 get { } //Length: 72
		}

		[Token(Token = "0x17000115")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xFD34BC", Offset = "0xFD34BC", Length = "0x14")]
			[Token(Token = "0x6000CC1")]
			private get { } //Length: 20
		}

		[Address(RVA = "0xFD34DC", Offset = "0xFD34DC", Length = "0xD8")]
		[Token(Token = "0x6000CC4")]
		private static EmptyInternalEnumerator`1() { }

		[Address(RVA = "0xFD34D4", Offset = "0xFD34D4", Length = "0x8")]
		[Token(Token = "0x6000CC3")]
		public EmptyInternalEnumerator`1() { }

		[Address(RVA = "0xFD3468", Offset = "0xFD3468", Length = "0x4")]
		[Token(Token = "0x6000CBE")]
		public override void Dispose() { }

		[Address(RVA = "0xFD3474", Offset = "0xFD3474", Length = "0x48")]
		[Token(Token = "0x6000CC0")]
		public override T get_Current() { }

		[Address(RVA = "0xFD346C", Offset = "0xFD346C", Length = "0x8")]
		[Token(Token = "0x6000CBF")]
		public override bool MoveNext() { }

		[Address(RVA = "0xFD34BC", Offset = "0xFD34BC", Length = "0x14")]
		[Token(Token = "0x6000CC1")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xFD34D0", Offset = "0xFD34D0", Length = "0x4")]
		[Token(Token = "0x6000CC2")]
		private override void System.Collections.IEnumerator.Reset() { }

	}

	[Token(Token = "0x2000143")]
	public struct InternalEnumerator : IEnumerator<T>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004B5")]
		private readonly Array array; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004B6")]
		private int idx; //Field offset: 0x0

		[Token(Token = "0x17000112")]
		public override T Current
		{
			[Address(RVA = "0xFFF03C", Offset = "0xFFF03C", Length = "0x198")]
			[Token(Token = "0x6000CBB")]
			 get { } //Length: 408
		}

		[Token(Token = "0x17000113")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xFFF1E0", Offset = "0xFFF1E0", Length = "0xE4")]
			[Token(Token = "0x6000CBD")]
			private get { } //Length: 228
		}

		[Address(RVA = "0xFFEFD8", Offset = "0xFFEFD8", Length = "0x10")]
		[Token(Token = "0x6000CB8")]
		internal InternalEnumerator`1(Array array) { }

		[Address(RVA = "0xFFEFE8", Offset = "0xFFEFE8", Length = "0x4")]
		[Token(Token = "0x6000CB9")]
		public override void Dispose() { }

		[Address(RVA = "0xFFF03C", Offset = "0xFFF03C", Length = "0x198")]
		[Token(Token = "0x6000CBB")]
		public override T get_Current() { }

		[Address(RVA = "0xFFEFEC", Offset = "0xFFEFEC", Length = "0x50")]
		[Token(Token = "0x6000CBA")]
		public override bool MoveNext() { }

		[Address(RVA = "0xFFF1E0", Offset = "0xFFF1E0", Length = "0xE4")]
		[Token(Token = "0x6000CBD")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xFFF1D4", Offset = "0xFFF1D4", Length = "0xC")]
		[Token(Token = "0x6000CBC")]
		private override void System.Collections.IEnumerator.Reset() { }

	}

	[Token(Token = "0x2000142")]
	private class RawData
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004B2")]
		public IntPtr Bounds; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40004B3")]
		public IntPtr Count; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40004B4")]
		public byte Data; //Field offset: 0x20

	}

	[Token(Token = "0x2000146")]
	private struct SorterGenericArray
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004BB")]
		private Array keys; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004BC")]
		private Array items; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004BD")]
		private IComparer comparer; //Field offset: 0x10

		[Address(RVA = "0x12BEB78", Offset = "0x12BEB78", Length = "0x7C")]
		[Token(Token = "0x6000CCF")]
		internal SorterGenericArray(Array keys, Array items, IComparer comparer) { }

		[Address(RVA = "0x12BF5B8", Offset = "0x12BF5B8", Length = "0x2C0")]
		[Token(Token = "0x6000CD7")]
		private void DownHeap(int i, int n, int lo) { }

		[Address(RVA = "0x12BF300", Offset = "0x12BF300", Length = "0x9C")]
		[Token(Token = "0x6000CD6")]
		private void Heapsort(int lo, int hi) { }

		[Address(RVA = "0x12BF120", Offset = "0x12BF120", Length = "0x1E0")]
		[Token(Token = "0x6000CD8")]
		private void InsertionSort(int lo, int hi) { }

		[Address(RVA = "0x12BF008", Offset = "0x12BF008", Length = "0x118")]
		[Token(Token = "0x6000CD4")]
		private void IntroSort(int lo, int hi, int depthLimit) { }

		[Address(RVA = "0x12BEEB4", Offset = "0x12BEEB4", Length = "0x154")]
		[Token(Token = "0x6000CD3")]
		private void IntrospectiveSort(int left, int length) { }

		[Address(RVA = "0x12BF39C", Offset = "0x12BF39C", Length = "0x21C")]
		[Token(Token = "0x6000CD5")]
		private int PickPivotAndPartition(int lo, int hi) { }

		[Address(RVA = "0x12BEEB0", Offset = "0x12BEEB0", Length = "0x4")]
		[Token(Token = "0x6000CD2")]
		internal void Sort(int left, int length) { }

		[Address(RVA = "0x12BEDC4", Offset = "0x12BEDC4", Length = "0xEC")]
		[Token(Token = "0x6000CD1")]
		private void Swap(int i, int j) { }

		[Address(RVA = "0x12BEBF4", Offset = "0x12BEBF4", Length = "0x1D0")]
		[Token(Token = "0x6000CD0")]
		internal void SwapIfGreaterWithItems(int a, int b) { }

	}

	[Token(Token = "0x2000145")]
	private struct SorterObjectArray
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004B8")]
		private Object[] keys; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004B9")]
		private Object[] items; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004BA")]
		private IComparer comparer; //Field offset: 0x10

		[Address(RVA = "0x12BDC3C", Offset = "0x12BDC3C", Length = "0x7C")]
		[Token(Token = "0x6000CC5")]
		internal SorterObjectArray(Object[] keys, Object[] items, IComparer comparer) { }

		[Address(RVA = "0x12BE81C", Offset = "0x12BE81C", Length = "0x35C")]
		[Token(Token = "0x6000CCD")]
		private void DownHeap(int i, int n, int lo) { }

		[Address(RVA = "0x12BE554", Offset = "0x12BE554", Length = "0x9C")]
		[Token(Token = "0x6000CCC")]
		private void Heapsort(int lo, int hi) { }

		[Address(RVA = "0x12BE2B4", Offset = "0x12BE2B4", Length = "0x2A0")]
		[Token(Token = "0x6000CCE")]
		private void InsertionSort(int lo, int hi) { }

		[Address(RVA = "0x12BE19C", Offset = "0x12BE19C", Length = "0x118")]
		[Token(Token = "0x6000CCA")]
		private void IntroSort(int lo, int hi, int depthLimit) { }

		[Address(RVA = "0x12BE050", Offset = "0x12BE050", Length = "0x14C")]
		[Token(Token = "0x6000CC9")]
		private void IntrospectiveSort(int left, int length) { }

		[Address(RVA = "0x12BE5F0", Offset = "0x12BE5F0", Length = "0x22C")]
		[Token(Token = "0x6000CCB")]
		private int PickPivotAndPartition(int lo, int hi) { }

		[Address(RVA = "0x12BE04C", Offset = "0x12BE04C", Length = "0x4")]
		[Token(Token = "0x6000CC8")]
		internal void Sort(int left, int length) { }

		[Address(RVA = "0x12BDEE8", Offset = "0x12BDEE8", Length = "0x164")]
		[Token(Token = "0x6000CC7")]
		private void Swap(int i, int j) { }

		[Address(RVA = "0x12BDCB8", Offset = "0x12BDCB8", Length = "0x230")]
		[Token(Token = "0x6000CC6")]
		internal void SwapIfGreaterWithItems(int a, int b) { }

	}


	[Token(Token = "0x1700010B")]
	public override bool IsFixedSize
	{
		[Address(RVA = "0x12BB8F0", Offset = "0x12BB8F0", Length = "0x8")]
		[Token(Token = "0x6000C38")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700010C")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0x12BB8F8", Offset = "0x12BB8F8", Length = "0x8")]
		[Token(Token = "0x6000C39")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700010D")]
	public override bool IsSynchronized
	{
		[Address(RVA = "0x12BB900", Offset = "0x12BB900", Length = "0x8")]
		[Token(Token = "0x6000C3A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700010F")]
	public int Length
	{
		[Address(RVA = "0x12B0328", Offset = "0x12B0328", Length = "0x60")]
		[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
		[Token(Token = "0x6000C8A")]
		 get { } //Length: 96
	}

	[Token(Token = "0x1700010A")]
	public long LongLength
	{
		[Address(RVA = "0x12BB3EC", Offset = "0x12BB3EC", Length = "0x64")]
		[Token(Token = "0x6000C32")]
		 get { } //Length: 100
	}

	[Token(Token = "0x17000110")]
	public int Rank
	{
		[Address(RVA = "0x12BA278", Offset = "0x12BA278", Length = "0x4")]
		[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
		[Token(Token = "0x6000C8B")]
		 get { } //Length: 4
	}

	[Token(Token = "0x1700010E")]
	public override object SyncRoot
	{
		[Address(RVA = "0x12BB908", Offset = "0x12BB908", Length = "0x4")]
		[Token(Token = "0x6000C3B")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000107")]
	private override int System.Collections.ICollection.Count
	{
		[Address(RVA = "0x12B9D14", Offset = "0x12B9D14", Length = "0x4")]
		[Token(Token = "0x6000C1B")]
		private get { } //Length: 4
	}

	[Token(Token = "0x17000108")]
	private override bool System.Collections.IList.IsReadOnly
	{
		[Address(RVA = "0x12B9D18", Offset = "0x12B9D18", Length = "0x8")]
		[Token(Token = "0x6000C1C")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000109")]
	private override object System.Collections.IList.Item
	{
		[Address(RVA = "0x12B9D20", Offset = "0x12B9D20", Length = "0x4")]
		[Token(Token = "0x6000C1D")]
		private get { } //Length: 4
		[Address(RVA = "0x12B9D24", Offset = "0x12B9D24", Length = "0x10")]
		[Token(Token = "0x6000C1E")]
		private set { } //Length: 16
	}

	[Address(RVA = "0x12BCDFC", Offset = "0x12BCDFC", Length = "0x8")]
	[Token(Token = "0x6000C77")]
	private Array() { }

	[Address(RVA = "0xEF9270", Offset = "0xEF9270", Length = "0xA0")]
	[Token(Token = "0x6000C19")]
	public static ReadOnlyCollection<T> AsReadOnly(T[] array) { }

	[Address(RVA = "0x12BB914", Offset = "0x12BB914", Length = "0x9C")]
	[Token(Token = "0x6000C3D")]
	public static int BinarySearch(Array array, object value, IComparer comparer) { }

	[Address(RVA = "0xEF95C4", Offset = "0xEF95C4", Length = "0x10C")]
	[Token(Token = "0x6000C42")]
	public static int BinarySearch(T[] array, int index, int length, T value) { }

	[Address(RVA = "0xEF9468", Offset = "0xEF9468", Length = "0x15C")]
	[Token(Token = "0x6000C41")]
	public static int BinarySearch(T[] array, T value, IComparer<T> comparer) { }

	[Address(RVA = "0xEF9310", Offset = "0xEF9310", Length = "0x158")]
	[Token(Token = "0x6000C40")]
	public static int BinarySearch(T[] array, T value) { }

	[Address(RVA = "0x12BACEC", Offset = "0x12BACEC", Length = "0x494")]
	[Token(Token = "0x6000C3E")]
	public static int BinarySearch(Array array, int index, int length, object value, IComparer comparer) { }

	[Address(RVA = "0x12BB90C", Offset = "0x12BB90C", Length = "0x8")]
	[Token(Token = "0x6000C3C")]
	public static int BinarySearch(Array array, int index, int length, object value) { }

	[Address(RVA = "0x12BAC5C", Offset = "0x12BAC5C", Length = "0x90")]
	[Token(Token = "0x6000C2C")]
	public static int BinarySearch(Array array, object value) { }

	[Address(RVA = "0xEF96D0", Offset = "0xEF96D0", Length = "0x2D8")]
	[Token(Token = "0x6000C43")]
	public static int BinarySearch(T[] array, int index, int length, T value, IComparer<T> comparer) { }

	[Address(RVA = "0x12BD4B4", Offset = "0x12BD4B4", Length = "0xD8")]
	[Token(Token = "0x6000CA9")]
	private static bool CanAssignArrayElement(Type source, Type target) { }

	[Address(RVA = "0x12B9FCC", Offset = "0x12B9FCC", Length = "0x114")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6000CA4")]
	public static void Clear(Array array, int index, int length) { }

	[Address(RVA = "0x12BD45C", Offset = "0x12BD45C", Length = "0x4")]
	[Token(Token = "0x6000CA5")]
	private static void ClearInternal(Array a, int index, int count) { }

	[Address(RVA = "0x12BA780", Offset = "0x12BA780", Length = "0x8")]
	[Token(Token = "0x6000C27")]
	public override object Clone() { }

	[Address(RVA = "0x12BAAE0", Offset = "0x12BAAE0", Length = "0xC")]
	[Token(Token = "0x6000C2A")]
	internal static int CombineHashCodes(int h1, int h2) { }

	[Address(RVA = "0x12BD58C", Offset = "0x12BD58C", Length = "0x4")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6000CAA")]
	public static void ConstrainedCopy(Array sourceArray, int sourceIndex, Array destinationArray, int destinationIndex, int length) { }

	[Address(RVA = "0xEF99A8", Offset = "0xEF99A8", Length = "0x258")]
	[Token(Token = "0x6000C2D")]
	public static TOutput[] ConvertAll(TInput[] array, Converter<TInput, TOutput> converter) { }

	[Address(RVA = "0x12BB180", Offset = "0x12BB180", Length = "0x70")]
	[Token(Token = "0x6000C2E")]
	public static void Copy(Array sourceArray, Array destinationArray, long length) { }

	[Address(RVA = "0x12BB2B4", Offset = "0x12BB2B4", Length = "0xC8")]
	[Token(Token = "0x6000C2F")]
	public static void Copy(Array sourceArray, long sourceIndex, Array destinationArray, long destinationIndex, long length) { }

	[Address(RVA = "0x12BB1F0", Offset = "0x12BB1F0", Length = "0xC4")]
	[ReliabilityContract(Consistency::MayCorruptInstance (2), Cer::MayFail (1))]
	[Token(Token = "0x6000CA6")]
	public static void Copy(Array sourceArray, Array destinationArray, int length) { }

	[Address(RVA = "0x12BA27C", Offset = "0x12BA27C", Length = "0x504")]
	[ReliabilityContract(Consistency::MayCorruptInstance (2), Cer::MayFail (1))]
	[Token(Token = "0x6000CA7")]
	public static void Copy(Array sourceArray, int sourceIndex, Array destinationArray, int destinationIndex, int length) { }

	[Address(RVA = "0x12BA1C8", Offset = "0x12BA1C8", Length = "0xB0")]
	[Token(Token = "0x6000C26")]
	public override void CopyTo(Array array, int index) { }

	[Address(RVA = "0x12BB37C", Offset = "0x12BB37C", Length = "0x70")]
	[Token(Token = "0x6000C30")]
	public void CopyTo(Array array, long index) { }

	[Address(RVA = "0x12BD460", Offset = "0x12BD460", Length = "0x54")]
	[Token(Token = "0x6000CA8")]
	private static ArrayTypeMismatchException CreateArrayTypeMismatchException() { }

	[Address(RVA = "0x12BD344", Offset = "0x12BD344", Length = "0x78")]
	[Token(Token = "0x6000C9F")]
	public static Array CreateInstance(Type elementType, int length) { }

	[Address(RVA = "0x12B9950", Offset = "0x12B9950", Length = "0x174")]
	[Token(Token = "0x6000C18")]
	public static Array CreateInstance(Type elementType, Int64[] lengths) { }

	[Address(RVA = "0x12BD3BC", Offset = "0x12BD3BC", Length = "0xA0")]
	[Token(Token = "0x6000CA1")]
	public static Array CreateInstance(Type elementType, int length1, int length2, int length3) { }

	[Address(RVA = "0x12BCF10", Offset = "0x12BCF10", Length = "0x3A4")]
	[Token(Token = "0x6000CA3")]
	public static Array CreateInstance(Type elementType, Int32[] lengths, Int32[] lowerBounds) { }

	[Address(RVA = "0x12B9AC4", Offset = "0x12B9AC4", Length = "0x250")]
	[Token(Token = "0x6000CA2")]
	public static Array CreateInstance(Type elementType, Int32[] lengths) { }

	[Address(RVA = "0x12BD2B8", Offset = "0x12BD2B8", Length = "0x88")]
	[Token(Token = "0x6000CA0")]
	public static Array CreateInstance(Type elementType, int length1, int length2) { }

	[Address(RVA = "0x12BCED0", Offset = "0x12BCED0", Length = "0x4")]
	[Token(Token = "0x6000C94")]
	internal static Array CreateInstanceImpl(Type elementType, Int32[] lengths, Int32[] bounds) { }

	[Address(RVA = "0xEF9C00", Offset = "0xEF9C00", Length = "0x64")]
	[Token(Token = "0x6000CAB")]
	public static T[] Empty() { }

	[Address(RVA = "0xEF9C64", Offset = "0xEF9C64", Length = "0x4C")]
	[Token(Token = "0x6000C69")]
	public static bool Exists(T[] array, Predicate<T> match) { }

	[Address(RVA = "0x12BCECC", Offset = "0x12BCECC", Length = "0x4")]
	[Token(Token = "0x6000C93")]
	internal static bool FastCopy(Array source, int source_idx, Array dest, int dest_idx, int length) { }

	[Address(RVA = "0xEF9DCC", Offset = "0xEF9DCC", Length = "0x1BC")]
	[Token(Token = "0x6000C6B")]
	public static void Fill(T[] array, T value, int startIndex, int count) { }

	[Address(RVA = "0xEF9CB0", Offset = "0xEF9CB0", Length = "0x11C")]
	[Token(Token = "0x6000C6A")]
	public static void Fill(T[] array, T value) { }

	[Address(RVA = "0xEF9F88", Offset = "0xEF9F88", Length = "0x1FC")]
	[Token(Token = "0x6000C6C")]
	public static T Find(T[] array, Predicate<T> match) { }

	[Address(RVA = "0xEFA184", Offset = "0xEFA184", Length = "0x35C")]
	[Token(Token = "0x6000C6D")]
	public static T[] FindAll(T[] array, Predicate<T> match) { }

	[Address(RVA = "0xEFA4E0", Offset = "0xEFA4E0", Length = "0x88")]
	[Token(Token = "0x6000C6E")]
	public static int FindIndex(T[] array, Predicate<T> match) { }

	[Address(RVA = "0xEFA568", Offset = "0xEFA568", Length = "0x98")]
	[Token(Token = "0x6000C6F")]
	public static int FindIndex(T[] array, int startIndex, Predicate<T> match) { }

	[Address(RVA = "0xEFA600", Offset = "0xEFA600", Length = "0x254")]
	[Token(Token = "0x6000C70")]
	public static int FindIndex(T[] array, int startIndex, int count, Predicate<T> match) { }

	[Address(RVA = "0xEFA854", Offset = "0xEFA854", Length = "0x214")]
	[Token(Token = "0x6000C71")]
	public static T FindLast(T[] array, Predicate<T> match) { }

	[Address(RVA = "0xEFAA68", Offset = "0xEFAA68", Length = "0x88")]
	[Token(Token = "0x6000C72")]
	public static int FindLastIndex(T[] array, Predicate<T> match) { }

	[Address(RVA = "0xEFAAF0", Offset = "0xEFAAF0", Length = "0x94")]
	[Token(Token = "0x6000C73")]
	public static int FindLastIndex(T[] array, int startIndex, Predicate<T> match) { }

	[Address(RVA = "0xEFAB84", Offset = "0xEFAB84", Length = "0x254")]
	[Token(Token = "0x6000C74")]
	public static int FindLastIndex(T[] array, int startIndex, int count, Predicate<T> match) { }

	[Address(RVA = "0xEFADD8", Offset = "0xEFADD8", Length = "0x190")]
	[Token(Token = "0x6000C31")]
	public static void ForEach(T[] array, Action<T> action) { }

	[Address(RVA = "0x12BB8F0", Offset = "0x12BB8F0", Length = "0x8")]
	[Token(Token = "0x6000C38")]
	public override bool get_IsFixedSize() { }

	[Address(RVA = "0x12BB8F8", Offset = "0x12BB8F8", Length = "0x8")]
	[Token(Token = "0x6000C39")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0x12BB900", Offset = "0x12BB900", Length = "0x8")]
	[Token(Token = "0x6000C3A")]
	public override bool get_IsSynchronized() { }

	[Address(RVA = "0x12B0328", Offset = "0x12B0328", Length = "0x60")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6000C8A")]
	public int get_Length() { }

	[Address(RVA = "0x12BB3EC", Offset = "0x12BB3EC", Length = "0x64")]
	[Token(Token = "0x6000C32")]
	public long get_LongLength() { }

	[Address(RVA = "0x12BA278", Offset = "0x12BA278", Length = "0x4")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6000C8B")]
	public int get_Rank() { }

	[Address(RVA = "0x12BB908", Offset = "0x12BB908", Length = "0x4")]
	[Token(Token = "0x6000C3B")]
	public override object get_SyncRoot() { }

	[Address(RVA = "0x12BCDA0", Offset = "0x12BCDA0", Length = "0x5C")]
	[Token(Token = "0x6000C76")]
	public override IEnumerator GetEnumerator() { }

	[Token(Token = "0x6000C88")]
	internal void GetGenericValueImpl(int pos, out T value) { }

	[Address(RVA = "0x12BB450", Offset = "0x12BB450", Length = "0x4")]
	[Token(Token = "0x6000C8D")]
	public int GetLength(int dimension) { }

	[Address(RVA = "0x12BB454", Offset = "0x12BB454", Length = "0x14")]
	[Token(Token = "0x6000C33")]
	public long GetLongLength(int dimension) { }

	[Address(RVA = "0x12B9FC8", Offset = "0x12B9FC8", Length = "0x4")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6000C8E")]
	public int GetLowerBound(int dimension) { }

	[Address(RVA = "0x12BB9B0", Offset = "0x12BB9B0", Length = "0xC")]
	[Token(Token = "0x6000C3F")]
	private static int GetMedian(int low, int hi) { }

	[Address(RVA = "0x12BCEC0", Offset = "0x12BCEC0", Length = "0x4")]
	[Token(Token = "0x6000C8C")]
	private int GetRank() { }

	[Address(RVA = "0x12BCE10", Offset = "0x12BCE10", Length = "0x14")]
	[Token(Token = "0x6000C7A")]
	internal byte GetRawSzArrayData() { }

	[Address(RVA = "0x12BCED4", Offset = "0x12BCED4", Length = "0x38")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6000C95")]
	public int GetUpperBound(int dimension) { }

	[Address(RVA = "0x12BB468", Offset = "0x12BB468", Length = "0x70")]
	[Token(Token = "0x6000C34")]
	public object GetValue(long index) { }

	[Address(RVA = "0x12BB4D8", Offset = "0x12BB4D8", Length = "0xA0")]
	[Token(Token = "0x6000C35")]
	public object GetValue(long index1, long index2) { }

	[Address(RVA = "0x12BB600", Offset = "0x12BB600", Length = "0xC8")]
	[Token(Token = "0x6000C36")]
	public object GetValue(long index1, long index2, long index3) { }

	[Address(RVA = "0x12BB768", Offset = "0x12BB768", Length = "0x184")]
	[Token(Token = "0x6000C37")]
	public object GetValue(Int64[] indices) { }

	[Address(RVA = "0x12BB8EC", Offset = "0x12BB8EC", Length = "0x4")]
	[Token(Token = "0x6000C8F")]
	public object GetValue(Int32[] indices) { }

	[Address(RVA = "0x12B0388", Offset = "0x12B0388", Length = "0x164")]
	[Token(Token = "0x6000C96")]
	public object GetValue(int index) { }

	[Address(RVA = "0x12BB578", Offset = "0x12BB578", Length = "0x88")]
	[Token(Token = "0x6000C97")]
	public object GetValue(int index1, int index2) { }

	[Address(RVA = "0x12BB6C8", Offset = "0x12BB6C8", Length = "0xA0")]
	[Token(Token = "0x6000C98")]
	public object GetValue(int index1, int index2, int index3) { }

	[Address(RVA = "0x12BCEC4", Offset = "0x12BCEC4", Length = "0x4")]
	[Token(Token = "0x6000C91")]
	internal object GetValueImpl(int pos) { }

	[Address(RVA = "0x12B9F04", Offset = "0x12B9F04", Length = "0x8C")]
	[Token(Token = "0x6000C44")]
	public static int IndexOf(Array array, object value) { }

	[Address(RVA = "0xEFAF68", Offset = "0xEFAF68", Length = "0x150")]
	[Token(Token = "0x6000C47")]
	public static int IndexOf(T[] array, T value) { }

	[Address(RVA = "0x12BB9BC", Offset = "0x12BB9BC", Length = "0x2A4")]
	[Token(Token = "0x6000C46")]
	public static int IndexOf(Array array, object value, int startIndex, int count) { }

	[Address(RVA = "0xEFB210", Offset = "0xEFB210", Length = "0x210")]
	[Token(Token = "0x6000C49")]
	public static int IndexOf(T[] array, T value, int startIndex, int count) { }

	[Address(RVA = "0xEFB0B8", Offset = "0xEFB0B8", Length = "0x158")]
	[Token(Token = "0x6000C48")]
	public static int IndexOf(T[] array, T value, int startIndex) { }

	[Address(RVA = "0x12BBC60", Offset = "0x12BBC60", Length = "0x9C")]
	[Token(Token = "0x6000C45")]
	public static int IndexOf(Array array, object value, int startIndex) { }

	[Address(RVA = "0xEFB420", Offset = "0xEFB420", Length = "0x12C")]
	[Token(Token = "0x6000CAD")]
	private static int IndexOfImpl(T[] array, T value, int startIndex, int count) { }

	[Address(RVA = "0x12BD590", Offset = "0x12BD590", Length = "0x51C")]
	[Token(Token = "0x6000CAC")]
	public void Initialize() { }

	[Address(RVA = "0xEFBDA4", Offset = "0xEFBDA4", Length = "0x138")]
	[Token(Token = "0x6000C86")]
	internal T InternalArray__get_Item(int index) { }

	[Address(RVA = "0xEFB54C", Offset = "0xEFB54C", Length = "0x48")]
	[Token(Token = "0x6000C7D")]
	internal void InternalArray__ICollection_Add(T item) { }

	[Address(RVA = "0x12BCE24", Offset = "0x12BCE24", Length = "0x4C")]
	[Token(Token = "0x6000C7C")]
	internal void InternalArray__ICollection_Clear() { }

	[Address(RVA = "0xEFB594", Offset = "0xEFB594", Length = "0x278")]
	[Token(Token = "0x6000C7F")]
	internal bool InternalArray__ICollection_Contains(T item) { }

	[Address(RVA = "0xEFB80C", Offset = "0xEFB80C", Length = "0x5C")]
	[Token(Token = "0x6000C80")]
	internal void InternalArray__ICollection_CopyTo(T[] array, int arrayIndex) { }

	[Address(RVA = "0x12BCE04", Offset = "0x12BCE04", Length = "0x4")]
	[Token(Token = "0x6000C78")]
	internal int InternalArray__ICollection_get_Count() { }

	[Address(RVA = "0x12BCE08", Offset = "0x12BCE08", Length = "0x8")]
	[Token(Token = "0x6000C79")]
	internal bool InternalArray__ICollection_get_IsReadOnly() { }

	[Address(RVA = "0xEFB868", Offset = "0xEFB868", Length = "0x48")]
	[Token(Token = "0x6000C7E")]
	internal bool InternalArray__ICollection_Remove(T item) { }

	[Address(RVA = "0xEFB8B0", Offset = "0xEFB8B0", Length = "0xBC")]
	[Token(Token = "0x6000C7B")]
	internal IEnumerator<T> InternalArray__IEnumerable_GetEnumerator() { }

	[Address(RVA = "0xEFBAA4", Offset = "0xEFBAA4", Length = "0x2B8")]
	[Token(Token = "0x6000C85")]
	internal int InternalArray__IndexOf(T item) { }

	[Address(RVA = "0xEFBD5C", Offset = "0xEFBD5C", Length = "0x48")]
	[Token(Token = "0x6000C83")]
	internal void InternalArray__Insert(int index, T item) { }

	[Address(RVA = "0x12BCE70", Offset = "0x12BCE70", Length = "0x4")]
	[Token(Token = "0x6000C82")]
	internal int InternalArray__IReadOnlyCollection_get_Count() { }

	[Address(RVA = "0xEFB96C", Offset = "0xEFB96C", Length = "0x138")]
	[Token(Token = "0x6000C81")]
	internal T InternalArray__IReadOnlyList_get_Item(int index) { }

	[Address(RVA = "0x12BCE74", Offset = "0x12BCE74", Length = "0x4C")]
	[Token(Token = "0x6000C84")]
	internal void InternalArray__RemoveAt(int index) { }

	[Address(RVA = "0xEFBEDC", Offset = "0xEFBEDC", Length = "0x1D0")]
	[Token(Token = "0x6000C87")]
	internal void InternalArray__set_Item(int index, T item) { }

	[Address(RVA = "0x12BBD84", Offset = "0x12BBD84", Length = "0x2A0")]
	[Token(Token = "0x6000C4C")]
	public static int LastIndexOf(Array array, object value, int startIndex, int count) { }

	[Address(RVA = "0x12BC024", Offset = "0x12BC024", Length = "0x58")]
	[Token(Token = "0x6000C4B")]
	public static int LastIndexOf(Array array, object value, int startIndex) { }

	[Address(RVA = "0xEFC0AC", Offset = "0xEFC0AC", Length = "0x150")]
	[Token(Token = "0x6000C4D")]
	public static int LastIndexOf(T[] array, T value) { }

	[Address(RVA = "0xEFC1FC", Offset = "0xEFC1FC", Length = "0x17C")]
	[Token(Token = "0x6000C4E")]
	public static int LastIndexOf(T[] array, T value, int startIndex) { }

	[Address(RVA = "0xEFC378", Offset = "0xEFC378", Length = "0x260")]
	[Token(Token = "0x6000C4F")]
	public static int LastIndexOf(T[] array, T value, int startIndex, int count) { }

	[Address(RVA = "0x12BBCFC", Offset = "0x12BBCFC", Length = "0x88")]
	[Token(Token = "0x6000C4A")]
	public static int LastIndexOf(Array array, object value) { }

	[Address(RVA = "0xEFC5D8", Offset = "0xEFC5D8", Length = "0x12C")]
	[Token(Token = "0x6000CAE")]
	private static int LastIndexOfImpl(T[] array, T value, int startIndex, int count) { }

	[Address(RVA = "0xEFC704", Offset = "0xEFC704", Length = "0x114")]
	[Token(Token = "0x6000C1A")]
	public static void Resize(ref T[] array, int newSize) { }

	[Address(RVA = "0x12BC07C", Offset = "0x12BC07C", Length = "0x84")]
	[Token(Token = "0x6000C50")]
	public static void Reverse(Array array) { }

	[Address(RVA = "0xEFC818", Offset = "0xEFC818", Length = "0x80")]
	[Token(Token = "0x6000C52")]
	public static void Reverse(T[] array) { }

	[Address(RVA = "0xEFC898", Offset = "0xEFC898", Length = "0x2A8")]
	[Token(Token = "0x6000C53")]
	public static void Reverse(T[] array, int index, int length) { }

	[Address(RVA = "0x12BC100", Offset = "0x12BC100", Length = "0x244")]
	[Token(Token = "0x6000C51")]
	public static void Reverse(Array array, int index, int length) { }

	[Token(Token = "0x6000C89")]
	internal void SetGenericValueImpl(int pos, ref T value) { }

	[Address(RVA = "0x12BC4EC", Offset = "0x12BC4EC", Length = "0xC8")]
	[Token(Token = "0x6000C56")]
	public void SetValue(object value, long index1, long index2, long index3) { }

	[Address(RVA = "0x12BC65C", Offset = "0x12BC65C", Length = "0x194")]
	[Token(Token = "0x6000C57")]
	public void SetValue(object value, Int64[] indices) { }

	[Address(RVA = "0x12BC5B4", Offset = "0x12BC5B4", Length = "0xA8")]
	[Token(Token = "0x6000C9B")]
	public void SetValue(object value, int index1, int index2, int index3) { }

	[Address(RVA = "0x12BC454", Offset = "0x12BC454", Length = "0x98")]
	[Token(Token = "0x6000C9A")]
	public void SetValue(object value, int index1, int index2) { }

	[Address(RVA = "0x12B9D34", Offset = "0x12B9D34", Length = "0x16C")]
	[Token(Token = "0x6000C99")]
	public void SetValue(object value, int index) { }

	[Address(RVA = "0x12BC7F0", Offset = "0x12BC7F0", Length = "0x4")]
	[Token(Token = "0x6000C90")]
	public void SetValue(object value, Int32[] indices) { }

	[Address(RVA = "0x12BC3B4", Offset = "0x12BC3B4", Length = "0xA0")]
	[Token(Token = "0x6000C55")]
	public void SetValue(object value, long index1, long index2) { }

	[Address(RVA = "0x12BC344", Offset = "0x12BC344", Length = "0x70")]
	[Token(Token = "0x6000C54")]
	public void SetValue(object value, long index) { }

	[Address(RVA = "0x12BCEC8", Offset = "0x12BCEC8", Length = "0x4")]
	[Token(Token = "0x6000C92")]
	internal void SetValueImpl(object value, int pos) { }

	[Address(RVA = "0xEFCD1C", Offset = "0xEFCD1C", Length = "0x8C")]
	[Token(Token = "0x6000C65")]
	public static void Sort(TKey[] keys, TValue[] items) { }

	[Address(RVA = "0xEFD0F4", Offset = "0xEFD0F4", Length = "0x254")]
	[Token(Token = "0x6000C68")]
	public static void Sort(TKey[] keys, TValue[] items, int index, int length, IComparer<TKey> comparer) { }

	[Address(RVA = "0x12BC7F4", Offset = "0x12BC7F4", Length = "0x8C")]
	[Token(Token = "0x6000C58")]
	public static void Sort(Array array) { }

	[Address(RVA = "0x12BCACC", Offset = "0x12BCACC", Length = "0x90")]
	[Token(Token = "0x6000C5A")]
	public static void Sort(Array array, IComparer comparer) { }

	[Address(RVA = "0x12BCB5C", Offset = "0x12BCB5C", Length = "0x14")]
	[Token(Token = "0x6000C5B")]
	public static void Sort(Array array, int index, int length, IComparer comparer) { }

	[Address(RVA = "0x12BCB70", Offset = "0x12BCB70", Length = "0x90")]
	[Token(Token = "0x6000C5C")]
	public static void Sort(Array keys, Array items) { }

	[Address(RVA = "0x12BCC00", Offset = "0x12BCC00", Length = "0x9C")]
	[Token(Token = "0x6000C5D")]
	public static void Sort(Array keys, Array items, IComparer comparer) { }

	[Address(RVA = "0x12BCC9C", Offset = "0x12BCC9C", Length = "0x8")]
	[Token(Token = "0x6000C5E")]
	public static void Sort(Array keys, Array items, int index, int length) { }

	[Address(RVA = "0x12BC880", Offset = "0x12BC880", Length = "0x238")]
	[Token(Token = "0x6000C5F")]
	public static void Sort(Array keys, Array items, int index, int length, IComparer comparer) { }

	[Address(RVA = "0x12BCAB8", Offset = "0x12BCAB8", Length = "0x14")]
	[Token(Token = "0x6000C59")]
	public static void Sort(Array array, int index, int length) { }

	[Address(RVA = "0xEFCDA8", Offset = "0xEFCDA8", Length = "0x54")]
	[Token(Token = "0x6000C61")]
	public static void Sort(T[] array, int index, int length) { }

	[Address(RVA = "0xEFCC94", Offset = "0xEFCC94", Length = "0x88")]
	[Token(Token = "0x6000C62")]
	public static void Sort(T[] array, IComparer<T> comparer) { }

	[Address(RVA = "0xEFCE94", Offset = "0xEFCE94", Length = "0x204")]
	[Token(Token = "0x6000C63")]
	public static void Sort(T[] array, int index, int length, IComparer<T> comparer) { }

	[Address(RVA = "0xEFCBC4", Offset = "0xEFCBC4", Length = "0xD0")]
	[Token(Token = "0x6000C64")]
	public static void Sort(T[] array, Comparison<T> comparison) { }

	[Address(RVA = "0xEFD098", Offset = "0xEFD098", Length = "0x5C")]
	[Token(Token = "0x6000C66")]
	public static void Sort(TKey[] keys, TValue[] items, int index, int length) { }

	[Address(RVA = "0xEFCB40", Offset = "0xEFCB40", Length = "0x84")]
	[Token(Token = "0x6000C60")]
	public static void Sort(T[] array) { }

	[Address(RVA = "0xEFCDFC", Offset = "0xEFCDFC", Length = "0x98")]
	[Token(Token = "0x6000C67")]
	public static void Sort(TKey[] keys, TValue[] items, IComparer<TKey> comparer) { }

	[Address(RVA = "0x12BCCA4", Offset = "0x12BCCA4", Length = "0xFC")]
	[Token(Token = "0x6000CAF")]
	private static void SortImpl(Array keys, Array items, int index, int length, IComparer comparer) { }

	[Address(RVA = "0x12B9D14", Offset = "0x12B9D14", Length = "0x4")]
	[Token(Token = "0x6000C1B")]
	private override int System.Collections.ICollection.get_Count() { }

	[Address(RVA = "0x12B9EA0", Offset = "0x12B9EA0", Length = "0x4C")]
	[Token(Token = "0x6000C1F")]
	private override int System.Collections.IList.Add(object value) { }

	[Address(RVA = "0x12B9F90", Offset = "0x12B9F90", Length = "0x38")]
	[Token(Token = "0x6000C21")]
	private override void System.Collections.IList.Clear() { }

	[Address(RVA = "0x12B9EEC", Offset = "0x12B9EEC", Length = "0x18")]
	[Token(Token = "0x6000C20")]
	private override bool System.Collections.IList.Contains(object value) { }

	[Address(RVA = "0x12B9D18", Offset = "0x12B9D18", Length = "0x8")]
	[Token(Token = "0x6000C1C")]
	private override bool System.Collections.IList.get_IsReadOnly() { }

	[Address(RVA = "0x12B9D20", Offset = "0x12B9D20", Length = "0x4")]
	[Token(Token = "0x6000C1D")]
	private override object System.Collections.IList.get_Item(int index) { }

	[Address(RVA = "0x12BA0E0", Offset = "0x12BA0E0", Length = "0x4")]
	[Token(Token = "0x6000C22")]
	private override int System.Collections.IList.IndexOf(object value) { }

	[Address(RVA = "0x12BA0E4", Offset = "0x12BA0E4", Length = "0x4C")]
	[Token(Token = "0x6000C23")]
	private override void System.Collections.IList.Insert(int index, object value) { }

	[Address(RVA = "0x12BA130", Offset = "0x12BA130", Length = "0x4C")]
	[Token(Token = "0x6000C24")]
	private override void System.Collections.IList.Remove(object value) { }

	[Address(RVA = "0x12BA17C", Offset = "0x12BA17C", Length = "0x4C")]
	[Token(Token = "0x6000C25")]
	private override void System.Collections.IList.RemoveAt(int index) { }

	[Address(RVA = "0x12B9D24", Offset = "0x12B9D24", Length = "0x10")]
	[Token(Token = "0x6000C1E")]
	private override void System.Collections.IList.set_Item(int index, object value) { }

	[Address(RVA = "0x12BA788", Offset = "0x12BA788", Length = "0x1D4")]
	[Token(Token = "0x6000C28")]
	private override int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }

	[Address(RVA = "0x12BA95C", Offset = "0x12BA95C", Length = "0x184")]
	[Token(Token = "0x6000C29")]
	private override bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }

	[Address(RVA = "0x12BAAEC", Offset = "0x12BAAEC", Length = "0x170")]
	[Token(Token = "0x6000C2B")]
	private override int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }

	[Address(RVA = "0xEFD348", Offset = "0xEFD348", Length = "0x1A0")]
	[Token(Token = "0x6000C75")]
	public static bool TrueForAll(T[] array, Predicate<T> match) { }

	[Address(RVA = "0x12BD340", Offset = "0x12BD340", Length = "0x4")]
	[Token(Token = "0x6000C9E")]
	internal static Array UnsafeCreateInstance(Type elementType, Int32[] lengths) { }

	[Address(RVA = "0x12BD2B4", Offset = "0x12BD2B4", Length = "0x4")]
	[Token(Token = "0x6000C9D")]
	internal static Array UnsafeCreateInstance(Type elementType, int length1, int length2) { }

	[Address(RVA = "0x12BCF0C", Offset = "0x12BCF0C", Length = "0x4")]
	[Token(Token = "0x6000C9C")]
	internal static Array UnsafeCreateInstance(Type elementType, Int32[] lengths, Int32[] lowerBounds) { }

	[Address(RVA = "0xEFD4E8", Offset = "0xEFD4E8", Length = "0x7C")]
	[Token(Token = "0x6000CB0")]
	internal static T UnsafeLoad(T[] array, int index) { }

	[Address(RVA = "0xEFD564", Offset = "0xEFD564", Length = "0xA0")]
	[Token(Token = "0x6000CB2")]
	internal static R UnsafeMov(S instance) { }

	[Address(RVA = "0xEFD604", Offset = "0xEFD604", Length = "0xB4")]
	[Token(Token = "0x6000CB1")]
	internal static void UnsafeStore(T[] array, int index, T value) { }

}


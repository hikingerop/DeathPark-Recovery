namespace UnityEngine.Rendering;

[Extension]
[Token(Token = "0x2000036")]
public static class CoreUnsafeUtils
{
	[Token(Token = "0x2000039")]
	public struct DefaultKeyGetter : IKeyGetter<T, T>
	{

		[Address(RVA = "0xFBBC88", Offset = "0xFBBC88", Length = "0x44")]
		[Token(Token = "0x600041E")]
		public override T Get(ref T v) { }

	}

	[Token(Token = "0x2000037")]
	internal struct FixedBufferStringQueue
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000BF")]
		private Byte* m_ReadCursor; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000C0")]
		private Byte* m_WriteCursor; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000C1")]
		private readonly Byte* m_BufferEnd; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000C2")]
		private readonly Byte* m_BufferStart; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000C3")]
		private readonly int m_BufferLength; //Field offset: 0x20
		[CompilerGenerated]
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40000C4")]
		private int <Count>k__BackingField; //Field offset: 0x24

		[Token(Token = "0x1700002B")]
		public private int Count
		{
			[Address(RVA = "0x18E3D60", Offset = "0x18E3D60", Length = "0x8")]
			[CompilerGenerated]
			[IsReadOnly]
			[Token(Token = "0x6000417")]
			 get { } //Length: 8
			[Address(RVA = "0x18E3D68", Offset = "0x18E3D68", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000418")]
			private set { } //Length: 8
		}

		[Address(RVA = "0x18E3D70", Offset = "0x18E3D70", Length = "0x30")]
		[Token(Token = "0x6000419")]
		public FixedBufferStringQueue(Byte* ptr, int length) { }

		[Address(RVA = "0x18E3DA0", Offset = "0x18E3DA0", Length = "0x1C")]
		[Token(Token = "0x600041C")]
		public void Clear() { }

		[Address(RVA = "0x18E3D60", Offset = "0x18E3D60", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000417")]
		public int get_Count() { }

		[Address(RVA = "0x18E3D68", Offset = "0x18E3D68", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000418")]
		private void set_Count(int value) { }

		[Address(RVA = "0x18E3E6C", Offset = "0x18E3E6C", Length = "0x78")]
		[Token(Token = "0x600041B")]
		public bool TryPop(out string v) { }

		[Address(RVA = "0x18E3DBC", Offset = "0x18E3DBC", Length = "0xB0")]
		[Token(Token = "0x600041A")]
		public bool TryPush(string v) { }

	}

	[Token(Token = "0x2000038")]
	internal interface IKeyGetter
	{

		[Token(Token = "0x600041D")]
		public TKey Get(ref TValue v) { }

	}

	[Token(Token = "0x200003A")]
	public struct UintKeyGetter : IKeyGetter<UInt32, UInt32>
	{

		[Address(RVA = "0x18E3EE4", Offset = "0x18E3EE4", Length = "0x8")]
		[Token(Token = "0x600041F")]
		public override uint Get(ref uint v) { }

	}

	[Token(Token = "0x200003B")]
	public struct UlongKeyGetter : IKeyGetter<UInt64, UInt64>
	{

		[Address(RVA = "0x18E3EEC", Offset = "0x18E3EEC", Length = "0x8")]
		[Token(Token = "0x6000420")]
		public override ulong Get(ref ulong v) { }

	}


	[Address(RVA = "0x18E3040", Offset = "0x18E3040", Length = "0x10")]
	[Token(Token = "0x60003FF")]
	private static void CalculateRadixParams(int radixBits, out int bitStates) { }

	[Address(RVA = "0x18E305C", Offset = "0x18E305C", Length = "0x20")]
	[Token(Token = "0x6000401")]
	private static void CalculateRadixSortSupportArrays(int bitStates, int arrayLength, UInt32* supportArray, out UInt32* bucketIndices, out UInt32* bucketSizes, out UInt32* bucketPrefix, out UInt32* arrayOutput) { }

	[Address(RVA = "0x18E3050", Offset = "0x18E3050", Length = "0xC")]
	[Token(Token = "0x6000400")]
	private static int CalculateRadixSupportSize(int bitStates, int arrayLength) { }

	[Address(RVA = "0x18E3B20", Offset = "0x18E3B20", Length = "0x60")]
	[Token(Token = "0x6000414")]
	public static void CombineHashes(int count, Hash128* hashes, Hash128* outHash) { }

	[Address(RVA = "0xF0B49C", Offset = "0xF0B49C", Length = "0x208")]
	[Token(Token = "0x6000413")]
	public static void CombineHashes(int count, Void* hashes, Hash128* outHash) { }

	[Address(RVA = "0x18E3A7C", Offset = "0x18E3A7C", Length = "0xA4")]
	[Token(Token = "0x6000412")]
	public static int CompareHashes(int oldHashCount, Hash128* oldHashes, int newHashCount, Hash128* newHashes, Int32* addIndices, Int32* removeIndices, out int addCount, out int remCount) { }

	[Address(RVA = "0xF0B6A4", Offset = "0xF0B6A4", Length = "0x6F4")]
	[Token(Token = "0x6000411")]
	public static int CompareHashes(int oldHashCount, Void* oldHashes, int newHashCount, Void* newHashes, Int32* addIndices, Int32* removeIndices, out int addCount, out int remCount) { }

	[Address(RVA = "0xF0BD98", Offset = "0xF0BD98", Length = "0x17C")]
	[Extension]
	[Token(Token = "0x60003FD")]
	public static void CopyTo(List<T> list, Void* dest, int count) { }

	[Address(RVA = "0xF0BF14", Offset = "0xF0BF14", Length = "0x18C")]
	[Extension]
	[Token(Token = "0x60003FE")]
	public static void CopyTo(T[] list, Void* dest, int count) { }

	[Address(RVA = "0x18E3B80", Offset = "0x18E3B80", Length = "0x1E0")]
	[Token(Token = "0x6000416")]
	public static bool HaveDuplicates(Int32[] arr) { }

	[Address(RVA = "0xF0C0A0", Offset = "0xF0C0A0", Length = "0x1C8")]
	[Token(Token = "0x6000410")]
	public static int IndexOf(Void* data, int count, T v) { }

	[Address(RVA = "0x18E34B4", Offset = "0x18E34B4", Length = "0xC0")]
	[Token(Token = "0x6000407")]
	public static void InsertionSort(NativeArray<UInt32> arr, int sortSize) { }

	[Address(RVA = "0x18E33C4", Offset = "0x18E33C4", Length = "0x60")]
	[Token(Token = "0x6000405")]
	private static void InsertionSort(UInt32* arr, int length) { }

	[Address(RVA = "0x18E3424", Offset = "0x18E3424", Length = "0x90")]
	[Token(Token = "0x6000406")]
	public static void InsertionSort(UInt32[] arr, int sortSize) { }

	[Address(RVA = "0x18E32A0", Offset = "0x18E32A0", Length = "0x124")]
	[Token(Token = "0x6000404")]
	public static void MergeSort(NativeArray<UInt32> arr, int sortSize, ref NativeArray<UInt32>& supportArray) { }

	[Address(RVA = "0x18E31A4", Offset = "0x18E31A4", Length = "0xFC")]
	[Token(Token = "0x6000403")]
	public static void MergeSort(UInt32[] arr, int sortSize, ref UInt32[] supportArray) { }

	[Address(RVA = "0x18E307C", Offset = "0x18E307C", Length = "0x128")]
	[Token(Token = "0x6000402")]
	private static void MergeSort(UInt32* array, UInt32* support, int length) { }

	[Address(RVA = "0xF0C268", Offset = "0xF0C268", Length = "0x71C")]
	[Token(Token = "0x6000415")]
	private static int Partition(Void* data, int left, int right) { }

	[Address(RVA = "0x18E398C", Offset = "0x18E398C", Length = "0x78")]
	[Token(Token = "0x600040B")]
	public static void QuickSort(UInt32[] arr, int left, int right) { }

	[Address(RVA = "0x18E3A04", Offset = "0x18E3A04", Length = "0x78")]
	[Token(Token = "0x600040C")]
	public static void QuickSort(UInt64[] arr, int left, int right) { }

	[Address(RVA = "0xF0C984", Offset = "0xF0C984", Length = "0x44")]
	[Token(Token = "0x600040D")]
	public static void QuickSort(int count, Void* data) { }

	[Address(RVA = "0xF0C9C8", Offset = "0xF0C9C8", Length = "0x44")]
	[Token(Token = "0x600040E")]
	public static void QuickSort(int count, Void* data) { }

	[Address(RVA = "0xF0CA0C", Offset = "0xF0CA0C", Length = "0x98")]
	[Token(Token = "0x600040F")]
	public static void QuickSort(Void* data, int left, int right) { }

	[Address(RVA = "0x18E3574", Offset = "0x18E3574", Length = "0x1B8")]
	[Token(Token = "0x6000408")]
	private static void RadixSort(UInt32* array, UInt32* support, int radixBits, int bitStates, int length) { }

	[Address(RVA = "0x18E3848", Offset = "0x18E3848", Length = "0x144")]
	[Token(Token = "0x600040A")]
	public static void RadixSort(NativeArray<UInt32> array, int sortSize, ref NativeArray<UInt32>& supportArray, int radixBits = 8) { }

	[Address(RVA = "0x18E372C", Offset = "0x18E372C", Length = "0x11C")]
	[Token(Token = "0x6000409")]
	public static void RadixSort(UInt32[] arr, int sortSize, ref UInt32[] supportArray, int radixBits = 8) { }

}


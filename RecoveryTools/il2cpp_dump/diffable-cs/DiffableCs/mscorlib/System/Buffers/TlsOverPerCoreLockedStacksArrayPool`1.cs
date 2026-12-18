namespace System.Buffers;

[Token(Token = "0x2000600")]
internal sealed class TlsOverPerCoreLockedStacksArrayPool : ArrayPool<T>
{
	[Token(Token = "0x2000603")]
	private sealed class LockedStack
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001824")]
		private readonly T[][] _arrays; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001825")]
		private int _count; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001826")]
		private uint _firstStackItemMS; //Field offset: 0x0

		[Address(RVA = "0x1015E5C", Offset = "0x1015E5C", Length = "0x50")]
		[Token(Token = "0x6002D0B")]
		public LockedStack() { }

		[Address(RVA = "0x1015BC8", Offset = "0x1015BC8", Length = "0x294")]
		[Token(Token = "0x6002D0A")]
		public void Trim(uint tickCount, int id, MemoryPressure<T> pressure, int bucketSize) { }

		[Address(RVA = "0x1015B58", Offset = "0x1015B58", Length = "0x70")]
		[Token(Token = "0x6002D09")]
		public T[] TryPop() { }

		[Address(RVA = "0x1015A4C", Offset = "0x1015A4C", Length = "0x10C")]
		[Token(Token = "0x6002D08")]
		public bool TryPush(T[] array) { }

	}

	[Token(Token = "0x2000601")]
	private enum MemoryPressure
	{
		Low = 0,
		Medium = 1,
		High = 2,
	}

	[Token(Token = "0x2000602")]
	private sealed class PerCoreLockedStacks
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001823")]
		private readonly LockedStack<T>[] _perCoreStacks; //Field offset: 0x0

		[Address(RVA = "0x102CAC8", Offset = "0x102CAC8", Length = "0x13C")]
		[Token(Token = "0x6002D04")]
		public PerCoreLockedStacks() { }

		[Address(RVA = "0x102CDFC", Offset = "0x102CDFC", Length = "0xBC")]
		[Token(Token = "0x6002D07")]
		public bool Trim(uint tickCount, int id, MemoryPressure<T> pressure, Int32[] bucketSizes) { }

		[Address(RVA = "0x102CCDC", Offset = "0x102CCDC", Length = "0x120")]
		[Token(Token = "0x6002D06")]
		public T[] TryPop() { }

		[Address(RVA = "0x102CC04", Offset = "0x102CC04", Length = "0xD8")]
		[Token(Token = "0x6002D05")]
		public void TryPush(T[] array) { }

	}

	[ThreadStatic]
	[Token(Token = "0x400181B")]
	private static T[][] t_tlsBuckets; //Field offset: 0xFFFFFFFF
	[Token(Token = "0x400181D")]
	private static readonly bool s_trimBuffers; //Field offset: 0x0
	[Token(Token = "0x400181E")]
	private static readonly ConditionalWeakTable<T[][], Object> s_allTlsBuckets; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001819")]
	private readonly Int32[] _bucketArraySizes; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400181A")]
	private readonly PerCoreLockedStacks<T>[] _buckets; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400181C")]
	private int _callbackCreated; //Field offset: 0x0

	[Token(Token = "0x17000731")]
	private int Id
	{
		[Address(RVA = "0x10732B4", Offset = "0x10732B4", Length = "0x18")]
		[Token(Token = "0x6002CFC")]
		private get { } //Length: 24
	}

	[Address(RVA = "0x10745A8", Offset = "0x10745A8", Length = "0x16C")]
	[Token(Token = "0x6002D03")]
	private static TlsOverPerCoreLockedStacksArrayPool`1() { }

	[Address(RVA = "0x107311C", Offset = "0x107311C", Length = "0x100")]
	[Token(Token = "0x6002CFA")]
	public TlsOverPerCoreLockedStacksArrayPool`1() { }

	[Address(RVA = "0x107321C", Offset = "0x107321C", Length = "0x98")]
	[Token(Token = "0x6002CFB")]
	private PerCoreLockedStacks<T> CreatePerCoreLockedStacks(int bucketIndex) { }

	[Address(RVA = "0x1074410", Offset = "0x1074410", Length = "0xDC")]
	[Token(Token = "0x6002D00")]
	private static bool Gen2GcCallbackFunc(object target) { }

	[Address(RVA = "0x10732B4", Offset = "0x10732B4", Length = "0x18")]
	[Token(Token = "0x6002CFC")]
	private int get_Id() { }

	[Address(RVA = "0x10744EC", Offset = "0x10744EC", Length = "0xB4")]
	[Token(Token = "0x6002D01")]
	private static MemoryPressure<T> GetMemoryPressure() { }

	[Address(RVA = "0x10745A0", Offset = "0x10745A0", Length = "0x8")]
	[Token(Token = "0x6002D02")]
	private static bool GetTrimBuffers() { }

	[Address(RVA = "0x10732CC", Offset = "0x10732CC", Length = "0x3AC")]
	[Token(Token = "0x6002CFD")]
	public virtual T[] Rent(int minimumLength) { }

	[Address(RVA = "0x1073678", Offset = "0x1073678", Length = "0x4DC")]
	[Token(Token = "0x6002CFE")]
	public virtual void Return(T[] array, bool clearArray = false) { }

	[Address(RVA = "0x1073B54", Offset = "0x1073B54", Length = "0x8BC")]
	[Token(Token = "0x6002CFF")]
	public bool Trim() { }

}


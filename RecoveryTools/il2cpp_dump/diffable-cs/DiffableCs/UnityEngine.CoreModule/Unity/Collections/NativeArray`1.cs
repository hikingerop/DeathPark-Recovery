namespace Unity.Collections;

[DebuggerDisplay("Length = {m_Length}")]
[DebuggerTypeProxy(typeof(NativeArrayDebugView`1))]
[DefaultMember("Item")]
[NativeContainer]
[NativeContainerSupportsDeallocateOnJobCompletion]
[NativeContainerSupportsDeferredConvertListToArray]
[NativeContainerSupportsMinMaxWriteRestriction]
[Token(Token = "0x2000050")]
public struct NativeArray : IDisposable, IEnumerable<T>, IEnumerable, IEquatable<NativeArray`1<T>>
{
	[ExcludeFromDocs]
	[Token(Token = "0x2000051")]
	internal struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000F8")]
		private NativeArray<T> m_Array; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000F9")]
		private int m_Index; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000FA")]
		private T value; //Field offset: 0x0

		[Token(Token = "0x1700001C")]
		public override T Current
		{
			[Address(RVA = "0xFD62F0", Offset = "0xFD62F0", Length = "0x8C")]
			[Token(Token = "0x60000D7")]
			 get { } //Length: 140
		}

		[Token(Token = "0x1700001D")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xFD637C", Offset = "0xFD637C", Length = "0x150")]
			[Token(Token = "0x60000D8")]
			private get { } //Length: 336
		}

		[Address(RVA = "0xFD5EC4", Offset = "0xFD5EC4", Length = "0x118")]
		[Token(Token = "0x60000D3")]
		public Enumerator(ref NativeArray<T>& array) { }

		[Address(RVA = "0xFD5FDC", Offset = "0xFD5FDC", Length = "0x4")]
		[Token(Token = "0x60000D4")]
		public override void Dispose() { }

		[Address(RVA = "0xFD62F0", Offset = "0xFD62F0", Length = "0x8C")]
		[Token(Token = "0x60000D7")]
		public override T get_Current() { }

		[Address(RVA = "0xFD5FE0", Offset = "0xFD5FE0", Length = "0x2B0")]
		[Token(Token = "0x60000D5")]
		public override bool MoveNext() { }

		[Address(RVA = "0xFD6290", Offset = "0xFD6290", Length = "0x60")]
		[Token(Token = "0x60000D6")]
		public override void Reset() { }

		[Address(RVA = "0xFD637C", Offset = "0xFD637C", Length = "0x150")]
		[Token(Token = "0x60000D8")]
		private override object System.Collections.IEnumerator.get_Current() { }

	}

	[DebuggerDisplay("Length = {Length}")]
	[DebuggerTypeProxy(typeof(NativeArrayReadOnlyDebugView`1))]
	[DefaultMember("Item")]
	[NativeContainer]
	[NativeContainerIsReadOnly]
	[Token(Token = "0x2000052")]
	internal struct ReadOnly : IEnumerable<T>, IEnumerable
	{
		[ExcludeFromDocs]
		[Token(Token = "0x2000053")]
		internal struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000FD")]
			private ReadOnly<T> m_Array; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000FE")]
			private int m_Index; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000FF")]
			private T value; //Field offset: 0x0

			[Token(Token = "0x17000020")]
			public override T Current
			{
				[Address(RVA = "0xFD6FB8", Offset = "0xFD6FB8", Length = "0x8C")]
				[Token(Token = "0x60000E3")]
				 get { } //Length: 140
			}

			[Token(Token = "0x17000021")]
			private override object System.Collections.IEnumerator.Current
			{
				[Address(RVA = "0xFD7044", Offset = "0xFD7044", Length = "0x150")]
				[Token(Token = "0x60000E4")]
				private get { } //Length: 336
			}

			[Address(RVA = "0xFD6B8C", Offset = "0xFD6B8C", Length = "0x118")]
			[Token(Token = "0x60000DF")]
			public Enumerator(in ReadOnly<T> array) { }

			[Address(RVA = "0xFD6CA4", Offset = "0xFD6CA4", Length = "0x4")]
			[Token(Token = "0x60000E0")]
			public override void Dispose() { }

			[Address(RVA = "0xFD6FB8", Offset = "0xFD6FB8", Length = "0x8C")]
			[Token(Token = "0x60000E3")]
			public override T get_Current() { }

			[Address(RVA = "0xFD6CA8", Offset = "0xFD6CA8", Length = "0x2B0")]
			[Token(Token = "0x60000E1")]
			public override bool MoveNext() { }

			[Address(RVA = "0xFD6F58", Offset = "0xFD6F58", Length = "0x60")]
			[Token(Token = "0x60000E2")]
			public override void Reset() { }

			[Address(RVA = "0xFD7044", Offset = "0xFD7044", Length = "0x150")]
			[Token(Token = "0x60000E4")]
			private override object System.Collections.IEnumerator.get_Current() { }

		}

		[FieldOffset(Offset = "0x0")]
		[NativeDisableUnsafePtrRestriction]
		[Token(Token = "0x40000FB")]
		internal Void* m_Buffer; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000FC")]
		internal int m_Length; //Field offset: 0x0

		[Token(Token = "0x1700001F")]
		public T Item
		{
			[Address(RVA = "0x103D7E0", Offset = "0x103D7E0", Length = "0x110")]
			[Token(Token = "0x60000DB")]
			 get { } //Length: 272
		}

		[Token(Token = "0x1700001E")]
		public int Length
		{
			[Address(RVA = "0x103D7D8", Offset = "0x103D7D8", Length = "0x8")]
			[Token(Token = "0x60000DA")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x103D7CC", Offset = "0x103D7CC", Length = "0xC")]
		[Token(Token = "0x60000D9")]
		internal ReadOnly(Void* buffer, int length) { }

		[Address(RVA = "0x103D7E0", Offset = "0x103D7E0", Length = "0x110")]
		[Token(Token = "0x60000DB")]
		public T get_Item(int index) { }

		[Address(RVA = "0x103D7D8", Offset = "0x103D7D8", Length = "0x8")]
		[Token(Token = "0x60000DA")]
		public int get_Length() { }

		[Address(RVA = "0x103D8F0", Offset = "0x103D8F0", Length = "0xF4")]
		[Token(Token = "0x60000DC")]
		public Enumerator<T> GetEnumerator() { }

		[Address(RVA = "0x103D9E4", Offset = "0x103D9E4", Length = "0xE4")]
		[Token(Token = "0x60000DD")]
		private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		[Address(RVA = "0x103DAC8", Offset = "0x103DAC8", Length = "0xE4")]
		[Token(Token = "0x60000DE")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x40000F5")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.ContentLoadModule", "UnityEngine.TilemapModule"})]
	internal Void* m_Buffer; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000F6")]
	internal int m_Length; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000F7")]
	internal Allocator m_AllocatorLabel; //Field offset: 0x0

	[Token(Token = "0x1700001B")]
	public bool IsCreated
	{
		[Address(RVA = "0x101F3E0", Offset = "0x101F3E0", Length = "0x10")]
		[Token(Token = "0x60000BD")]
		 get { } //Length: 16
	}

	[Token(Token = "0x1700001A")]
	public T Item
	{
		[Address(RVA = "0x101F19C", Offset = "0x101F19C", Length = "0x110")]
		[Token(Token = "0x60000BB")]
		 get { } //Length: 272
		[Address(RVA = "0x101F2AC", Offset = "0x101F2AC", Length = "0x134")]
		[Token(Token = "0x60000BC")]
		[WriteAccessRequired]
		 set { } //Length: 308
	}

	[Token(Token = "0x17000019")]
	public int Length
	{
		[Address(RVA = "0x101F194", Offset = "0x101F194", Length = "0x8")]
		[Token(Token = "0x60000BA")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x101EEAC", Offset = "0x101EEAC", Length = "0xD8")]
	[Token(Token = "0x60000B6")]
	public NativeArray`1(int length, Allocator allocator, NativeArrayOptions options = 1) { }

	[Address(RVA = "0x101EF84", Offset = "0x101EF84", Length = "0x90")]
	[Token(Token = "0x60000B7")]
	public NativeArray`1(T[] array, Allocator allocator) { }

	[Address(RVA = "0x101F014", Offset = "0x101F014", Length = "0xCC")]
	[Token(Token = "0x60000B8")]
	public NativeArray`1(NativeArray<T> array, Allocator allocator) { }

	[Address(RVA = "0x101F0E0", Offset = "0x101F0E0", Length = "0xB4")]
	[Token(Token = "0x60000B9")]
	private static void Allocate(int length, Allocator allocator, out NativeArray<T>& array) { }

	[Address(RVA = "0x101FE2C", Offset = "0x101FE2C", Length = "0x58")]
	[Token(Token = "0x60000D0")]
	public ReadOnly<T> AsReadOnly() { }

	[Address(RVA = "0x101FE84", Offset = "0x101FE84", Length = "0xC0")]
	[IsReadOnly]
	[Token(Token = "0x60000D1")]
	public ReadOnlySpan<T> AsReadOnlySpan() { }

	[Address(RVA = "0x101FAB0", Offset = "0x101FAB0", Length = "0x80")]
	[Token(Token = "0x60000CA")]
	public static void Copy(NativeArray<T> src, int srcIndex, NativeArray<T> dst, int dstIndex, int length) { }

	[Address(RVA = "0x101FA40", Offset = "0x101FA40", Length = "0x70")]
	[Token(Token = "0x60000C9")]
	public static void Copy(NativeArray<T> src, NativeArray<T> dst, int length) { }

	[Address(RVA = "0x101F9D8", Offset = "0x101F9D8", Length = "0x68")]
	[Token(Token = "0x60000C8")]
	public static void Copy(T[] src, NativeArray<T> dst) { }

	[Address(RVA = "0x101F950", Offset = "0x101F950", Length = "0x88")]
	[Token(Token = "0x60000C7")]
	public static void Copy(NativeArray<T> src, NativeArray<T> dst) { }

	[Address(RVA = "0x101F4B0", Offset = "0x101F4B0", Length = "0x58")]
	[Token(Token = "0x60000BF")]
	[WriteAccessRequired]
	public void CopyFrom(NativeArray<T> array) { }

	[Address(RVA = "0x101FC40", Offset = "0x101FC40", Length = "0x158")]
	[Token(Token = "0x60000CC")]
	private static void CopySafe(T[] src, int srcIndex, NativeArray<T> dst, int dstIndex, int length) { }

	[Address(RVA = "0x101FB30", Offset = "0x101FB30", Length = "0x110")]
	[Token(Token = "0x60000CB")]
	private static void CopySafe(NativeArray<T> src, int srcIndex, NativeArray<T> dst, int dstIndex, int length) { }

	[Address(RVA = "0x101F3F0", Offset = "0x101F3F0", Length = "0xC0")]
	[Token(Token = "0x60000BE")]
	[WriteAccessRequired]
	public override void Dispose() { }

	[Address(RVA = "0x101F7FC", Offset = "0x101F7FC", Length = "0xEC")]
	[Token(Token = "0x60000C4")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x101F7D8", Offset = "0x101F7D8", Length = "0x24")]
	[Token(Token = "0x60000C3")]
	public override bool Equals(NativeArray<T> other) { }

	[Address(RVA = "0x101F3E0", Offset = "0x101F3E0", Length = "0x10")]
	[Token(Token = "0x60000BD")]
	public bool get_IsCreated() { }

	[Address(RVA = "0x101F19C", Offset = "0x101F19C", Length = "0x110")]
	[Token(Token = "0x60000BB")]
	public T get_Item(int index) { }

	[Address(RVA = "0x101F194", Offset = "0x101F194", Length = "0x8")]
	[Token(Token = "0x60000BA")]
	public int get_Length() { }

	[Address(RVA = "0x101F508", Offset = "0x101F508", Length = "0xF4")]
	[Token(Token = "0x60000C0")]
	public Enumerator<T> GetEnumerator() { }

	[Address(RVA = "0x101F8E8", Offset = "0x101F8E8", Length = "0x18")]
	[Token(Token = "0x60000C5")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x101FD98", Offset = "0x101FD98", Length = "0x94")]
	[Token(Token = "0x60000CF")]
	public NativeArray<T> GetSubArray(int start, int length) { }

	[Address(RVA = "0xEED73C", Offset = "0xEED73C", Length = "0x44")]
	[Token(Token = "0x60000CD")]
	private NativeArray<U> InternalReinterpret(int length) { }

	[Address(RVA = "0x101F900", Offset = "0x101F900", Length = "0x50")]
	[Token(Token = "0x60000C6")]
	public static bool op_Equality(NativeArray<T> left, NativeArray<T> right) { }

	[Address(RVA = "0x101FF44", Offset = "0x101FF44", Length = "0x38")]
	[Token(Token = "0x60000D2")]
	public static ReadOnlySpan<T> op_Implicit(in NativeArray<T>& source) { }

	[Address(RVA = "0xEED780", Offset = "0xEED780", Length = "0xBC")]
	[Token(Token = "0x60000CE")]
	public NativeArray<U> Reinterpret(int expectedTypeSize) { }

	[Address(RVA = "0x101F2AC", Offset = "0x101F2AC", Length = "0x134")]
	[Token(Token = "0x60000BC")]
	[WriteAccessRequired]
	public void set_Item(int index, T value) { }

	[Address(RVA = "0x101F5FC", Offset = "0x101F5FC", Length = "0xF8")]
	[Token(Token = "0x60000C1")]
	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	[Address(RVA = "0x101F6F4", Offset = "0x101F6F4", Length = "0xE4")]
	[Token(Token = "0x60000C2")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}


namespace System.Threading;

[DebuggerDisplay("IsValueCreated={IsValueCreated}, Value={ValueForDebugDisplay}, Count={ValuesCountForDebugDisplay}")]
[DebuggerTypeProxy(typeof(SystemThreading_ThreadLocalDebugView`1))]
[Token(Token = "0x20001EF")]
public class ThreadLocal : IDisposable
{
	[Token(Token = "0x20001F3")]
	private class FinalizationHelper
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400094D")]
		internal LinkedSlotVolatile<T>[] SlotArray; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400094E")]
		private bool m_trackAllValues; //Field offset: 0x0

		[Address(RVA = "0xFEC920", Offset = "0xFEC920", Length = "0x30")]
		[Token(Token = "0x600119D")]
		internal FinalizationHelper(LinkedSlotVolatile<T>[] slotArray, bool trackAllValues) { }

		[Address(RVA = "0xFEC950", Offset = "0xFEC950", Length = "0x374")]
		[Token(Token = "0x600119E")]
		protected virtual void Finalize() { }

	}

	[Token(Token = "0x20001F2")]
	private class IdManager
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400094B")]
		private int m_nextIdToTry; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400094C")]
		private List<Boolean> m_freeIds; //Field offset: 0x0

		[Address(RVA = "0xFFB840", Offset = "0xFFB840", Length = "0x7C")]
		[Token(Token = "0x600119C")]
		public IdManager() { }

		[Address(RVA = "0xFFB570", Offset = "0xFFB570", Length = "0x1AC")]
		[Token(Token = "0x600119A")]
		internal int GetId() { }

		[Address(RVA = "0xFFB71C", Offset = "0xFFB71C", Length = "0x124")]
		[Token(Token = "0x600119B")]
		internal void ReturnId(int id) { }

	}

	[Token(Token = "0x20001F1")]
	private sealed class LinkedSlot
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000947")]
		internal LinkedSlot<T> Next; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000948")]
		internal LinkedSlot<T> Previous; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000949")]
		internal LinkedSlotVolatile<T>[] SlotArray; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400094A")]
		internal T Value; //Field offset: 0x0

		[Address(RVA = "0x1010844", Offset = "0x1010844", Length = "0x58")]
		[Token(Token = "0x6001199")]
		internal LinkedSlot(LinkedSlotVolatile<T>[] slotArray) { }

	}

	[Token(Token = "0x20001F0")]
	private struct LinkedSlotVolatile
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000946")]
		internal LinkedSlot<T> Value; //Field offset: 0x0

	}

	[ThreadStatic]
	[Token(Token = "0x400093F")]
	private static LinkedSlotVolatile<T>[] ts_slotArray; //Field offset: 0xFFFFFFFF
	[ThreadStatic]
	[Token(Token = "0x4000940")]
	private static FinalizationHelper<T> ts_finalizationHelper; //Field offset: 0xFFFFFFFF
	[Token(Token = "0x4000943")]
	private static IdManager<T> s_idManager; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400093E")]
	private Func<T> m_valueFactory; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000941")]
	private int m_idComplement; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000942")]
	private bool m_initialized; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000944")]
	private LinkedSlot<T> m_linkedSlot; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000945")]
	private bool m_trackAllValues; //Field offset: 0x0

	[Token(Token = "0x1700019F")]
	public bool IsValueCreated
	{
		[Address(RVA = "0x10723E8", Offset = "0x10723E8", Length = "0xE8")]
		[Token(Token = "0x6001195")]
		 get { } //Length: 232
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x1700019E")]
	public T Value
	{
		[Address(RVA = "0x10715A0", Offset = "0x10715A0", Length = "0x1AC")]
		[Token(Token = "0x6001190")]
		 get { } //Length: 428
		[Address(RVA = "0x107174C", Offset = "0x107174C", Length = "0x1D8")]
		[Token(Token = "0x6001191")]
		 set { } //Length: 472
	}

	[Address(RVA = "0x10727A0", Offset = "0x10727A0", Length = "0x7C4")]
	[Token(Token = "0x6001198")]
	private static ThreadLocal`1() { }

	[Address(RVA = "0x1070E64", Offset = "0x1070E64", Length = "0x88")]
	[Token(Token = "0x6001189")]
	public ThreadLocal`1() { }

	[Address(RVA = "0x1070EEC", Offset = "0x1070EEC", Length = "0xD4")]
	[Token(Token = "0x600118A")]
	public ThreadLocal`1(Func<T> valueFactory) { }

	[Address(RVA = "0x1071FBC", Offset = "0x1071FBC", Length = "0x42C")]
	[Token(Token = "0x6001194")]
	private void CreateLinkedSlot(LinkedSlotVolatile<T>[] slotArray, int id, T value) { }

	[Address(RVA = "0x10710F4", Offset = "0x10710F4", Length = "0x6C")]
	[Token(Token = "0x600118D")]
	public override void Dispose() { }

	[Address(RVA = "0x1071160", Offset = "0x1071160", Length = "0x300")]
	[Token(Token = "0x600118E")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x107105C", Offset = "0x107105C", Length = "0x98")]
	[Token(Token = "0x600118C")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x10723E8", Offset = "0x10723E8", Length = "0xE8")]
	[Token(Token = "0x6001195")]
	public bool get_IsValueCreated() { }

	[Address(RVA = "0x10715A0", Offset = "0x10715A0", Length = "0x1AC")]
	[Token(Token = "0x6001190")]
	public T get_Value() { }

	[Address(RVA = "0x1072760", Offset = "0x1072760", Length = "0x40")]
	[Token(Token = "0x6001197")]
	private static int GetNewTableSize(int minSize) { }

	[Address(RVA = "0x1071924", Offset = "0x1071924", Length = "0x24C")]
	[Token(Token = "0x6001192")]
	private T GetValueSlow() { }

	[Address(RVA = "0x10724D0", Offset = "0x10724D0", Length = "0x290")]
	[Token(Token = "0x6001196")]
	private void GrowTable(ref LinkedSlotVolatile<T>[] table, int minLength) { }

	[Address(RVA = "0x1070FC0", Offset = "0x1070FC0", Length = "0x9C")]
	[Token(Token = "0x600118B")]
	private void Initialize(Func<T> valueFactory, bool trackAllValues) { }

	[Address(RVA = "0x107174C", Offset = "0x107174C", Length = "0x1D8")]
	[Token(Token = "0x6001191")]
	public void set_Value(T value) { }

	[Address(RVA = "0x1071B70", Offset = "0x1071B70", Length = "0x44C")]
	[Token(Token = "0x6001193")]
	private void SetValueSlow(T value, LinkedSlotVolatile<T>[] slotArray) { }

	[Address(RVA = "0x1071460", Offset = "0x1071460", Length = "0x140")]
	[Token(Token = "0x600118F")]
	public virtual string ToString() { }

}


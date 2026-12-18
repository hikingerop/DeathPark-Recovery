namespace UnityEngine.Rendering;

[Token(Token = "0x2000051")]
public class ObjectPool
{
	[Token(Token = "0x2000052")]
	internal struct PooledObject : IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400012C")]
		private readonly T m_ToReturn; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400012D")]
		private readonly ObjectPool<T> m_Pool; //Field offset: 0x0

		[Address(RVA = "0x1031464", Offset = "0x1031464", Length = "0x164")]
		[Token(Token = "0x6000497")]
		internal PooledObject(T value, ObjectPool<T> pool) { }

		[Address(RVA = "0x10315C8", Offset = "0x10315C8", Length = "0x174")]
		[Token(Token = "0x6000498")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000127")]
	private readonly Stack<T> m_Stack; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000128")]
	private readonly UnityAction<T> m_ActionOnGet; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000129")]
	private readonly UnityAction<T> m_ActionOnRelease; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400012A")]
	private readonly bool m_CollectionCheck; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400012B")]
	private int <countAll>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x1700003D")]
	public int countActive
	{
		[Address(RVA = "0x102763C", Offset = "0x102763C", Length = "0x20")]
		[Token(Token = "0x6000491")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700003C")]
	public private int countAll
	{
		[Address(RVA = "0x102762C", Offset = "0x102762C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600048F")]
		 get { } //Length: 8
		[Address(RVA = "0x1027634", Offset = "0x1027634", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000490")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700003E")]
	public int countInactive
	{
		[Address(RVA = "0x102765C", Offset = "0x102765C", Length = "0x18")]
		[Token(Token = "0x6000492")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x1027674", Offset = "0x1027674", Length = "0x94")]
	[Token(Token = "0x6000493")]
	public ObjectPool`1(UnityAction<T> actionOnGet, UnityAction<T> actionOnRelease, bool collectionCheck = true) { }

	[Address(RVA = "0x1027708", Offset = "0x1027708", Length = "0x174")]
	[Token(Token = "0x6000494")]
	public T Get() { }

	[Address(RVA = "0x102787C", Offset = "0x102787C", Length = "0x174")]
	[Token(Token = "0x6000495")]
	public PooledObject<T> Get(out T v) { }

	[Address(RVA = "0x102763C", Offset = "0x102763C", Length = "0x20")]
	[Token(Token = "0x6000491")]
	public int get_countActive() { }

	[Address(RVA = "0x102762C", Offset = "0x102762C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600048F")]
	public int get_countAll() { }

	[Address(RVA = "0x102765C", Offset = "0x102765C", Length = "0x18")]
	[Token(Token = "0x6000492")]
	public int get_countInactive() { }

	[Address(RVA = "0x10279F0", Offset = "0x10279F0", Length = "0x134")]
	[Token(Token = "0x6000496")]
	public void Release(T element) { }

	[Address(RVA = "0x1027634", Offset = "0x1027634", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000490")]
	private void set_countAll(int value) { }

}


namespace UnityEngine.Pool;

[Token(Token = "0x2000293")]
public class ObjectPool : IDisposable, IPool, IObjectPool<T>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40006E0")]
	internal readonly List<T> m_List; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40006E1")]
	private readonly Func<T> m_CreateFunc; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40006E2")]
	private readonly Action<T> m_ActionOnGet; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40006E3")]
	private readonly Action<T> m_ActionOnRelease; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40006E4")]
	private readonly Action<T> m_ActionOnDestroy; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40006E5")]
	private readonly int m_MaxSize; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40006E6")]
	internal bool m_CollectionCheck; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40006E7")]
	private T m_FreshlyReleased; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40006E8")]
	private int <CountAll>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x17000249")]
	public private int CountAll
	{
		[Address(RVA = "0x1026AFC", Offset = "0x1026AFC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D90")]
		 get { } //Length: 8
		[Address(RVA = "0x1026B04", Offset = "0x1026B04", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D91")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700024A")]
	public override int CountInactive
	{
		[Address(RVA = "0x1026B0C", Offset = "0x1026B0C", Length = "0x24")]
		[Token(Token = "0x6000D92")]
		 get { } //Length: 36
	}

	[Address(RVA = "0x1026B30", Offset = "0x1026B30", Length = "0x184")]
	[Token(Token = "0x6000D93")]
	public ObjectPool`1(Func<T> createFunc, Action<T> actionOnGet = null, Action<T> actionOnRelease = null, Action<T> actionOnDestroy = null, bool collectionCheck = true, int defaultCapacity = 10, int maxSize = 10000) { }

	[Address(RVA = "0x1026EA0", Offset = "0x1026EA0", Length = "0x240")]
	[Token(Token = "0x6000D97")]
	public override void Clear() { }

	[Address(RVA = "0x10270E0", Offset = "0x10270E0", Length = "0x10")]
	[Token(Token = "0x6000D98")]
	public override void Dispose() { }

	[Address(RVA = "0x1026CB4", Offset = "0x1026CB4", Length = "0xD4")]
	[Token(Token = "0x6000D94")]
	public override T Get() { }

	[Address(RVA = "0x1026D88", Offset = "0x1026D88", Length = "0x60")]
	[Token(Token = "0x6000D95")]
	public override PooledObject<T> Get(out T v) { }

	[Address(RVA = "0x1026AFC", Offset = "0x1026AFC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D90")]
	public int get_CountAll() { }

	[Address(RVA = "0x1026B0C", Offset = "0x1026B0C", Length = "0x24")]
	[Token(Token = "0x6000D92")]
	public override int get_CountInactive() { }

	[Address(RVA = "0x1026DE8", Offset = "0x1026DE8", Length = "0xB8")]
	[Token(Token = "0x6000D96")]
	public override void Release(T element) { }

	[Address(RVA = "0x1026B04", Offset = "0x1026B04", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D91")]
	private void set_CountAll(int value) { }

}


namespace UnityEngine.UIElements;

[EventCategory(EventCategory::Default (0))]
[Token(Token = "0x20001CB")]
public abstract class EventBase : EventBase
{
	[CompilerGenerated]
	[Token(Token = "0x20001CC")]
	private sealed class <>c
	{
		[Token(Token = "0x4000840")]
		public static readonly <>c<T> <>9; //Field offset: 0x0

		[Address(RVA = "0xF6668C", Offset = "0xF6668C", Length = "0xD8")]
		[Token(Token = "0x6000D36")]
		private static <>c() { }

		[Address(RVA = "0xF66764", Offset = "0xF66764", Length = "0x8")]
		[Token(Token = "0x6000D37")]
		public <>c() { }

		[Address(RVA = "0xF6676C", Offset = "0xF6676C", Length = "0x24")]
		[Token(Token = "0x6000D38")]
		internal T <.cctor>b__15_0() { }

	}

	[Token(Token = "0x400083C")]
	private static readonly long s_TypeId; //Field offset: 0x0
	[Token(Token = "0x400083D")]
	private static readonly ObjectPool<T> s_Pool; //Field offset: 0x0
	[Token(Token = "0x400083F")]
	internal static readonly EventCategory EventCategory; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400083E")]
	private int m_RefCount; //Field offset: 0x0

	[Token(Token = "0x17000263")]
	public virtual long eventTypeId
	{
		[Address(RVA = "0xFE6214", Offset = "0xFE6214", Length = "0x5C")]
		[Token(Token = "0x6000D34")]
		 get { } //Length: 92
	}

	[Address(RVA = "0xFE6270", Offset = "0xFE6270", Length = "0x2F8")]
	[Token(Token = "0x6000D35")]
	private static EventBase`1() { }

	[Address(RVA = "0xFE5D3C", Offset = "0xFE5D3C", Length = "0x84")]
	[Token(Token = "0x6000D2C")]
	protected EventBase`1() { }

	[Address(RVA = "0xFE6158", Offset = "0xFE6158", Length = "0x10")]
	[Token(Token = "0x6000D32")]
	internal virtual void Acquire() { }

	[Address(RVA = "0xFE6168", Offset = "0xFE6168", Length = "0xAC")]
	[Token(Token = "0x6000D33")]
	public virtual void Dispose() { }

	[Address(RVA = "0xFE6214", Offset = "0xFE6214", Length = "0x5C")]
	[Token(Token = "0x6000D34")]
	public virtual long get_eventTypeId() { }

	[Address(RVA = "0xFE5ECC", Offset = "0xFE5ECC", Length = "0xF8")]
	[Token(Token = "0x6000D2F")]
	public static T GetPooled() { }

	[Address(RVA = "0xFE5FC4", Offset = "0xFE5FC4", Length = "0xA0")]
	[Token(Token = "0x6000D30")]
	internal static T GetPooled(EventBase e) { }

	[Address(RVA = "0xFE5E3C", Offset = "0xFE5E3C", Length = "0x90")]
	[Token(Token = "0x6000D2E")]
	protected virtual void Init() { }

	[Address(RVA = "0xFE6064", Offset = "0xFE6064", Length = "0xF4")]
	[Token(Token = "0x6000D31")]
	private static void ReleasePooled(T evt) { }

	[Address(RVA = "0xFE5CA0", Offset = "0xFE5CA0", Length = "0x9C")]
	[Token(Token = "0x6000D2B")]
	internal static void SetCreateFunction(Func<T> createMethod) { }

	[Address(RVA = "0xFE5DC0", Offset = "0xFE5DC0", Length = "0x7C")]
	[Token(Token = "0x6000D2D")]
	public static long TypeId() { }

}


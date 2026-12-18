namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000530")]
internal class LinkedPool
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001179")]
	private readonly Func<T> m_CreateFunc; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400117A")]
	private readonly Action<T> m_ResetAction; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400117B")]
	private readonly int m_Limit; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400117C")]
	private T m_PoolFirst; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400117D")]
	private int <Count>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x17000988")]
	public private int Count
	{
		[Address(RVA = "0x101077C", Offset = "0x101077C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002512")]
		 get { } //Length: 8
		[Address(RVA = "0x1010784", Offset = "0x1010784", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002513")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x10106DC", Offset = "0x10106DC", Length = "0xA0")]
	[Token(Token = "0x6002511")]
	public LinkedPool`1(Func<T> createFunc, Action<T> resetAction, int limit = 10000) { }

	[Address(RVA = "0x101078C", Offset = "0x101078C", Length = "0xC")]
	[Token(Token = "0x6002514")]
	public void Clear() { }

	[Address(RVA = "0x1010798", Offset = "0x1010798", Length = "0x78")]
	[Token(Token = "0x6002515")]
	public T Get() { }

	[Address(RVA = "0x101077C", Offset = "0x101077C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002512")]
	public int get_Count() { }

	[Address(RVA = "0x1010810", Offset = "0x1010810", Length = "0x34")]
	[Token(Token = "0x6002516")]
	public void Return(T item) { }

	[Address(RVA = "0x1010784", Offset = "0x1010784", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002513")]
	private void set_Count(int value) { }

}


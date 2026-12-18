namespace UnityEngine.Rendering;

[Token(Token = "0x2000026")]
public static class CommandBufferPool
{
	[CompilerGenerated]
	[Token(Token = "0x2000027")]
	private sealed class <>c
	{
		[Token(Token = "0x40000A0")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x18E28D4", Offset = "0x18E28D4", Length = "0x5C")]
		[Token(Token = "0x60003C7")]
		private static <>c() { }

		[Address(RVA = "0x18E2930", Offset = "0x18E2930", Length = "0x8")]
		[Token(Token = "0x60003C8")]
		public <>c() { }

		[Address(RVA = "0x18E2938", Offset = "0x18E2938", Length = "0x18")]
		[Token(Token = "0x60003C9")]
		internal void <.cctor>b__4_0(CommandBuffer x) { }

	}

	[Token(Token = "0x400009F")]
	private static ObjectPool<CommandBuffer> s_BufferPool; //Field offset: 0x0

	[Address(RVA = "0x18E27C0", Offset = "0x18E27C0", Length = "0x114")]
	[Token(Token = "0x60003C6")]
	private static CommandBufferPool() { }

	[Address(RVA = "0x18E25E8", Offset = "0x18E25E8", Length = "0xB0")]
	[Token(Token = "0x60003C3")]
	public static CommandBuffer Get() { }

	[Address(RVA = "0x18E2698", Offset = "0x18E2698", Length = "0xA8")]
	[Token(Token = "0x60003C4")]
	public static CommandBuffer Get(string name) { }

	[Address(RVA = "0x18E2740", Offset = "0x18E2740", Length = "0x80")]
	[Token(Token = "0x60003C5")]
	public static void Release(CommandBuffer buffer) { }

}


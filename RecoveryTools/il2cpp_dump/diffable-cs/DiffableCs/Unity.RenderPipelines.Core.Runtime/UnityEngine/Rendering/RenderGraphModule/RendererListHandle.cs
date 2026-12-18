namespace UnityEngine.Rendering.RenderGraphModule;

[DebuggerDisplay("RendererList ({handle})")]
[MovedFrom(True, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
[Token(Token = "0x2000269")]
public struct RendererListHandle
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000AAF")]
	internal RendererListHandleType type; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000AB0")]
	private bool m_IsValid; //Field offset: 0x4
	[CompilerGenerated]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000AB1")]
	private int <handle>k__BackingField; //Field offset: 0x8

	[Token(Token = "0x17000220")]
	internal int handle
	{
		[Address(RVA = "0x1978374", Offset = "0x1978374", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6001114")]
		internal get { } //Length: 8
		[Address(RVA = "0x197837C", Offset = "0x197837C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001115")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1975E6C", Offset = "0x1975E6C", Length = "0x14")]
	[Token(Token = "0x6001116")]
	internal RendererListHandle(int handle, RendererListHandleType type = 0) { }

	[Address(RVA = "0x1978374", Offset = "0x1978374", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6001114")]
	internal int get_handle() { }

	[Address(RVA = "0x1978488", Offset = "0x1978488", Length = "0x8")]
	[Token(Token = "0x6001119")]
	public bool IsValid() { }

	[Address(RVA = "0x1972B8C", Offset = "0x1972B8C", Length = "0x8")]
	[Token(Token = "0x6001117")]
	public static int op_Implicit(RendererListHandle handle) { }

	[Address(RVA = "0x1978384", Offset = "0x1978384", Length = "0x104")]
	[Token(Token = "0x6001118")]
	public static RendererList op_Implicit(RendererListHandle rendererList) { }

	[Address(RVA = "0x197837C", Offset = "0x197837C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001115")]
	private void set_handle(int value) { }

}


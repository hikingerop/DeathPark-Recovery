namespace UnityEngine.Rendering.RenderGraphModule;

[DebuggerDisplay("Buffer ({handle.index})")]
[MovedFrom(True, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
[Token(Token = "0x200025A")]
public struct BufferHandle
{
	[Token(Token = "0x4000A7F")]
	private static BufferHandle s_NullHandle; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A80")]
	internal ResourceHandle handle; //Field offset: 0x0

	[Token(Token = "0x1700021E")]
	public static BufferHandle nullHandle
	{
		[Address(RVA = "0x1971CE4", Offset = "0x1971CE4", Length = "0x5C")]
		[Token(Token = "0x600107C")]
		 get { } //Length: 92
	}

	[Address(RVA = "0x1971FE4", Offset = "0x1971FE4", Length = "0x4")]
	[Token(Token = "0x6001081")]
	private static BufferHandle() { }

	[Address(RVA = "0x1971D40", Offset = "0x1971D40", Length = "0x14")]
	[Token(Token = "0x600107D")]
	internal BufferHandle(in ResourceHandle h) { }

	[Address(RVA = "0x1971D54", Offset = "0x1971D54", Length = "0x40")]
	[Token(Token = "0x600107E")]
	internal BufferHandle(int handle, bool shared = false) { }

	[Address(RVA = "0x1971CE4", Offset = "0x1971CE4", Length = "0x5C")]
	[Token(Token = "0x600107C")]
	public static BufferHandle get_nullHandle() { }

	[Address(RVA = "0x1971E74", Offset = "0x1971E74", Length = "0xD0")]
	[Token(Token = "0x6001080")]
	public bool IsValid() { }

	[Address(RVA = "0x1971D94", Offset = "0x1971D94", Length = "0xE0")]
	[Token(Token = "0x600107F")]
	public static GraphicsBuffer op_Implicit(BufferHandle buffer) { }

}


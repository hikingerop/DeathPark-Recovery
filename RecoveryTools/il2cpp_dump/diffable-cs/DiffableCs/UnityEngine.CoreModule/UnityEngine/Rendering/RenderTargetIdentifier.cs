namespace UnityEngine.Rendering;

[Token(Token = "0x20002DD")]
public struct RenderTargetIdentifier : IEquatable<RenderTargetIdentifier>
{
	[Token(Token = "0x400081F")]
	public const int AllDepthSlices = -1; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000820")]
	private BuiltinRenderTextureType m_Type; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000821")]
	private int m_NameID; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000822")]
	private int m_InstanceID; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000823")]
	private IntPtr m_BufferPointer; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000824")]
	private int m_MipLevel; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000825")]
	private CubemapFace m_CubeFace; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000826")]
	private int m_DepthSlice; //Field offset: 0x20

	[Address(RVA = "0x1A4D99C", Offset = "0x1A4D99C", Length = "0x20")]
	[Token(Token = "0x6000EE5")]
	public RenderTargetIdentifier(BuiltinRenderTextureType type) { }

	[Address(RVA = "0x1A4D9BC", Offset = "0x1A4D9BC", Length = "0x20")]
	[Token(Token = "0x6000EE6")]
	public RenderTargetIdentifier(int nameID) { }

	[Address(RVA = "0x1A4D9DC", Offset = "0x1A4D9DC", Length = "0x2C")]
	[Token(Token = "0x6000EE7")]
	public RenderTargetIdentifier(RenderTargetIdentifier renderTargetIdentifier, int mipLevel, CubemapFace cubeFace = -1, int depthSlice = 0) { }

	[Address(RVA = "0x1A4DA08", Offset = "0x1A4DA08", Length = "0x120")]
	[Token(Token = "0x6000EE8")]
	public RenderTargetIdentifier(Texture tex) { }

	[Address(RVA = "0x1A4DB28", Offset = "0x1A4DB28", Length = "0x20")]
	[Token(Token = "0x6000EE9")]
	public RenderTargetIdentifier(RenderBuffer buf, int mipLevel = 0, CubemapFace cubeFace = -1, int depthSlice = 0) { }

	[Address(RVA = "0x1A4DEC0", Offset = "0x1A4DEC0", Length = "0x7C")]
	[Token(Token = "0x6000EF0")]
	public override bool Equals(RenderTargetIdentifier rhs) { }

	[Address(RVA = "0x1A4DF3C", Offset = "0x1A4DF3C", Length = "0x90")]
	[Token(Token = "0x6000EF1")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A4DE74", Offset = "0x1A4DE74", Length = "0x4C")]
	[Token(Token = "0x6000EEF")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A4DB48", Offset = "0x1A4DB48", Length = "0x20")]
	[Token(Token = "0x6000EEA")]
	public static RenderTargetIdentifier op_Implicit(BuiltinRenderTextureType type) { }

	[Address(RVA = "0x1A4DB68", Offset = "0x1A4DB68", Length = "0x20")]
	[Token(Token = "0x6000EEB")]
	public static RenderTargetIdentifier op_Implicit(int nameID) { }

	[Address(RVA = "0x1A4DB88", Offset = "0x1A4DB88", Length = "0x40")]
	[Token(Token = "0x6000EEC")]
	public static RenderTargetIdentifier op_Implicit(Texture tex) { }

	[Address(RVA = "0x1A4DBC8", Offset = "0x1A4DBC8", Length = "0x24")]
	[Token(Token = "0x6000EED")]
	public static RenderTargetIdentifier op_Implicit(RenderBuffer buf) { }

	[Address(RVA = "0x1A4DFCC", Offset = "0x1A4DFCC", Length = "0x34")]
	[Token(Token = "0x6000EF2")]
	public static bool op_Inequality(RenderTargetIdentifier lhs, RenderTargetIdentifier rhs) { }

	[Address(RVA = "0x1A4DBEC", Offset = "0x1A4DBEC", Length = "0x288")]
	[Token(Token = "0x6000EEE")]
	public virtual string ToString() { }

}


namespace UnityEngine.Experimental.U2D;

[NativeHeader("Runtime/2D/Renderer/SpriteRendererGroup.h")]
[RequiredByNativeCode]
[Token(Token = "0x200038B")]
internal struct SpriteIntermediateRendererInfo
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000C8C")]
	public int SpriteID; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000C8D")]
	public int TextureID; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000C8E")]
	public int MaterialID; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000C8F")]
	public Color Color; //Field offset: 0xC
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000C90")]
	public Matrix4x4 Transform; //Field offset: 0x1C
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000C91")]
	public Bounds Bounds; //Field offset: 0x5C
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000C92")]
	public int Layer; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000C93")]
	public int SortingLayer; //Field offset: 0x78
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000C94")]
	public int SortingOrder; //Field offset: 0x7C
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000C95")]
	public ulong SceneCullingMask; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000C96")]
	public IntPtr IndexData; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000C97")]
	public IntPtr VertexData; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000C98")]
	public int IndexCount; //Field offset: 0x98
	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x4000C99")]
	public int VertexCount; //Field offset: 0x9C
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000C9A")]
	public int ShaderChannelMask; //Field offset: 0xA0

}


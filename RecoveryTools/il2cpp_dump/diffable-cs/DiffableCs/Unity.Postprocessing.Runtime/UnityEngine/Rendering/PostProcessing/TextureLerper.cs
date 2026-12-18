namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x200008D")]
internal class TextureLerper
{
	[Token(Token = "0x40002FF")]
	private static TextureLerper m_Instance; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000300")]
	private CommandBuffer m_Command; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000301")]
	private PropertySheetFactory m_PropertySheets; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000302")]
	private PostProcessResources m_Resources; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000303")]
	private List<RenderTexture> m_Recycled; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000304")]
	private List<RenderTexture> m_Actives; //Field offset: 0x30

	[Token(Token = "0x1700004E")]
	internal static TextureLerper instance
	{
		[Address(RVA = "0x17D5610", Offset = "0x17D5610", Length = "0x74")]
		[Token(Token = "0x600025B")]
		internal get { } //Length: 116
	}

	[Address(RVA = "0x17D5684", Offset = "0x17D5684", Length = "0x98")]
	[Token(Token = "0x600025C")]
	private TextureLerper() { }

	[Address(RVA = "0x17D571C", Offset = "0x17D571C", Length = "0x24")]
	[Token(Token = "0x600025D")]
	internal void BeginFrame(PostProcessRenderContext context) { }

	[Address(RVA = "0x17D6980", Offset = "0x17D6980", Length = "0x3B4")]
	[Token(Token = "0x6000262")]
	internal void Clear() { }

	[Address(RVA = "0x17D5740", Offset = "0x17D5740", Length = "0x2EC")]
	[Token(Token = "0x600025E")]
	internal void EndFrame() { }

	[Address(RVA = "0x17D5A2C", Offset = "0x17D5A2C", Length = "0x2C0")]
	[Token(Token = "0x600025F")]
	private RenderTexture Get(RenderTextureFormat format, int w, int h, int d = 1, bool enableRandomWrite = false, bool force3D = false) { }

	[Address(RVA = "0x17D5610", Offset = "0x17D5610", Length = "0x74")]
	[Token(Token = "0x600025B")]
	internal static TextureLerper get_instance() { }

	[Address(RVA = "0x17D5CEC", Offset = "0x17D5CEC", Length = "0x6B8")]
	[Token(Token = "0x6000260")]
	internal Texture Lerp(Texture from, Texture to, float t) { }

	[Address(RVA = "0x17D63A4", Offset = "0x17D63A4", Length = "0x5DC")]
	[Token(Token = "0x6000261")]
	internal Texture Lerp(Texture from, Color to, float t) { }

}


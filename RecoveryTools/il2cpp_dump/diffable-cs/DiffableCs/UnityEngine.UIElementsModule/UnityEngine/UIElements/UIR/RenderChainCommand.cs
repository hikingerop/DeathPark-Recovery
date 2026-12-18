namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000580")]
internal class RenderChainCommand : LinkedPoolItem<RenderChainCommand>
{
	[Token(Token = "0x40013BE")]
	private static readonly int k_ID_MainTex; //Field offset: 0x0
	[Token(Token = "0x40013BF")]
	private static ProfilerMarker s_ImmediateOverheadMarker; //Field offset: 0x8
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40013B4")]
	internal VisualElement owner; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40013B5")]
	internal RenderChainCommand prev; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40013B6")]
	internal RenderChainCommand next; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40013B7")]
	internal bool isTail; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40013B8")]
	internal CommandType type; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40013B9")]
	internal State state; //Field offset: 0x38
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40013BA")]
	internal MeshHandle mesh; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40013BB")]
	internal int indexOffset; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x40013BC")]
	internal int indexCount; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40013BD")]
	internal Action callback; //Field offset: 0x60

	[Address(RVA = "0x1BED70C", Offset = "0x1BED70C", Length = "0xAC")]
	[Token(Token = "0x60026E9")]
	private static RenderChainCommand() { }

	[Address(RVA = "0x1BED6C4", Offset = "0x1BED6C4", Length = "0x48")]
	[Token(Token = "0x60026E8")]
	public RenderChainCommand() { }

	[Address(RVA = "0x1BED444", Offset = "0x1BED444", Length = "0x16C")]
	[Token(Token = "0x60026E3")]
	private void Blit(Texture source, RenderTexture destination, float depth) { }

	[Address(RVA = "0x1BED5B0", Offset = "0x1BED5B0", Length = "0x114")]
	[Token(Token = "0x60026E6")]
	private static Rect CombineScissorRects(Rect r0, Rect r1) { }

	[Address(RVA = "0x1BEC3B0", Offset = "0x1BEC3B0", Length = "0xA2C")]
	[Token(Token = "0x60026E2")]
	internal void ExecuteNonDrawMesh(DrawParams drawParams, float pixelsPerPoint, ref Exception immediateException) { }

	[Address(RVA = "0x1BED2C8", Offset = "0x1BED2C8", Length = "0x17C")]
	[Token(Token = "0x60026E5")]
	public static void PopScissor(DrawParams drawParams, float pixelsPerPoint) { }

	[Address(RVA = "0x1BED144", Offset = "0x1BED144", Length = "0x184")]
	[Token(Token = "0x60026E4")]
	public static void PushScissor(DrawParams drawParams, Rect scissor, float pixelsPerPoint) { }

	[Address(RVA = "0x1BECDDC", Offset = "0x1BECDDC", Length = "0x368")]
	[Token(Token = "0x60026E7")]
	private static RectInt RectPointsToPixelsAndFlipYAxis(Rect rect, float pixelsPerPoint) { }

	[Address(RVA = "0x1BEC38C", Offset = "0x1BEC38C", Length = "0x24")]
	[Token(Token = "0x60026E1")]
	internal void Reset() { }

}


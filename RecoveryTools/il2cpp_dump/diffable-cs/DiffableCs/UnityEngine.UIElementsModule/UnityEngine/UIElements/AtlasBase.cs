namespace UnityEngine.UIElements;

[Token(Token = "0x2000005")]
internal abstract class AtlasBase
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000001")]
	internal TextureRegistry textureRegistry; //Field offset: 0x10

	[Address(RVA = "0x1B201B4", Offset = "0x1B201B4", Length = "0x98")]
	[Token(Token = "0x6000011")]
	protected AtlasBase() { }

	[Address(RVA = "0x1B20094", Offset = "0x1B20094", Length = "0xC")]
	[Token(Token = "0x600000C")]
	internal void InvokeAssignedToPanel(IPanel panel) { }

	[Address(RVA = "0x1B200A0", Offset = "0x1B200A0", Length = "0xC")]
	[Token(Token = "0x600000D")]
	internal void InvokeRemovedFromPanel(IPanel panel) { }

	[Address(RVA = "0x1B200AC", Offset = "0x1B200AC", Length = "0xC")]
	[Token(Token = "0x600000E")]
	internal void InvokeUpdateDynamicTextures(IPanel panel) { }

	[Address(RVA = "0x1B20088", Offset = "0x1B20088", Length = "0x4")]
	[Token(Token = "0x6000009")]
	protected override void OnAssignedToPanel(IPanel panel) { }

	[Address(RVA = "0x1B2008C", Offset = "0x1B2008C", Length = "0x4")]
	[Token(Token = "0x600000A")]
	protected override void OnRemovedFromPanel(IPanel panel) { }

	[Address(RVA = "0x1B20090", Offset = "0x1B20090", Length = "0x4")]
	[Token(Token = "0x600000B")]
	protected override void OnUpdateDynamicTextures(IPanel panel) { }

	[Address(RVA = "0x1B200B8", Offset = "0x1B200B8", Length = "0xE0")]
	[Token(Token = "0x600000F")]
	protected static void RepaintTexturedElements(IPanel panel) { }

	[Address(RVA = "0x1B20084", Offset = "0x1B20084", Length = "0x4")]
	[Token(Token = "0x6000008")]
	public override void Reset() { }

	[Address(RVA = "0x1B20080", Offset = "0x1B20080", Length = "0x4")]
	[Token(Token = "0x6000007")]
	public override void ReturnAtlas(VisualElement ctx, Texture2D src, TextureId atlas) { }

	[Address(RVA = "0x1B20198", Offset = "0x1B20198", Length = "0x1C")]
	[Token(Token = "0x6000010")]
	protected void SetDynamicTexture(TextureId id, Texture texture) { }

	[Address(RVA = "0x1B20008", Offset = "0x1B20008", Length = "0x78")]
	[Token(Token = "0x6000006")]
	public override bool TryGetAtlas(VisualElement ctx, Texture2D src, out TextureId atlas, out RectInt atlasRect) { }

}


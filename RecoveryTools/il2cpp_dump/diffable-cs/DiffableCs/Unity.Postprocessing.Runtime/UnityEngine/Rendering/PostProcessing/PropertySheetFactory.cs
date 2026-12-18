namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x2000084")]
public sealed class PropertySheetFactory
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000254")]
	private readonly Dictionary<Shader, PropertySheet> m_Sheets; //Field offset: 0x10

	[Address(RVA = "0x17C3C60", Offset = "0x17C3C60", Length = "0x80")]
	[Token(Token = "0x60001FB")]
	public PropertySheetFactory() { }

	[Address(RVA = "0x17D0340", Offset = "0x17D0340", Length = "0xE0")]
	[Obsolete("Use PropertySheet.Get(Shader) with a direct reference to the Shader instead.")]
	[Token(Token = "0x60001FC")]
	public PropertySheet Get(string shaderName) { }

	[Address(RVA = "0x17BDFC8", Offset = "0x17BDFC8", Length = "0x20C")]
	[Token(Token = "0x60001FD")]
	public PropertySheet Get(Shader shader) { }

	[Address(RVA = "0x17C4CA4", Offset = "0x17C4CA4", Length = "0x1EC")]
	[Token(Token = "0x60001FE")]
	public void Release() { }

}


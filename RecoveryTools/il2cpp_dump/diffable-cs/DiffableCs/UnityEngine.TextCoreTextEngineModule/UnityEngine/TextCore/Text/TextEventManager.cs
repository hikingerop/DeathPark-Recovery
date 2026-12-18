namespace UnityEngine.TextCore.Text;

[Token(Token = "0x2000043")]
public static class TextEventManager
{
	[Token(Token = "0x40001C1")]
	public static readonly FastAction<Boolean, Material> MATERIAL_PROPERTY_EVENT; //Field offset: 0x0
	[Token(Token = "0x40001C2")]
	public static readonly FastAction<Boolean, Object> FONT_PROPERTY_EVENT; //Field offset: 0x8
	[Token(Token = "0x40001C3")]
	public static readonly FastAction<Boolean, Object> SPRITE_ASSET_PROPERTY_EVENT; //Field offset: 0x10
	[Token(Token = "0x40001C4")]
	public static readonly FastAction<Boolean, Object> TEXTMESHPRO_PROPERTY_EVENT; //Field offset: 0x18
	[Token(Token = "0x40001C5")]
	public static readonly FastAction<GameObject, Material, Material> DRAG_AND_DROP_MATERIAL_EVENT; //Field offset: 0x20
	[Token(Token = "0x40001C6")]
	public static readonly FastAction<Boolean> TEXT_STYLE_PROPERTY_EVENT; //Field offset: 0x28
	[Token(Token = "0x40001C7")]
	public static readonly FastAction<Object> COLOR_GRADIENT_PROPERTY_EVENT; //Field offset: 0x30
	[Token(Token = "0x40001C8")]
	public static readonly FastAction TMP_SETTINGS_PROPERTY_EVENT; //Field offset: 0x38
	[Token(Token = "0x40001C9")]
	public static readonly FastAction RESOURCE_LOAD_EVENT; //Field offset: 0x40
	[Token(Token = "0x40001CA")]
	public static readonly FastAction<Boolean, Object> TEXTMESHPRO_UGUI_PROPERTY_EVENT; //Field offset: 0x48
	[Token(Token = "0x40001CB")]
	public static readonly FastAction OnPreRenderObject_Event; //Field offset: 0x50
	[Token(Token = "0x40001CC")]
	public static readonly FastAction<Object> TEXT_CHANGED_EVENT; //Field offset: 0x58

	[Address(RVA = "0x1AFA604", Offset = "0x1AFA604", Length = "0x2B8")]
	[Token(Token = "0x60001AF")]
	private static TextEventManager() { }

	[Address(RVA = "0x1AFA568", Offset = "0x1AFA568", Length = "0x9C")]
	[Token(Token = "0x60001AE")]
	public static void ON_FONT_PROPERTY_CHANGED(bool isChanged, object font) { }

}


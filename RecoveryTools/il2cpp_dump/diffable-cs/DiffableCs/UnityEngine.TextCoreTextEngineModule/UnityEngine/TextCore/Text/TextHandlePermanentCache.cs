namespace UnityEngine.TextCore.Text;

[Token(Token = "0x200005C")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal class TextHandlePermanentCache
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000357")]
	internal LinkedList<TextInfo> s_TextInfoPool; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000358")]
	private object syncRoot; //Field offset: 0x18

	[Address(RVA = "0x1B05674", Offset = "0x1B05674", Length = "0xA8")]
	[Token(Token = "0x60002AC")]
	public TextHandlePermanentCache() { }

	[Address(RVA = "0x1B05B0C", Offset = "0x1B05B0C", Length = "0x228")]
	[Token(Token = "0x60002AA")]
	public override void AddTextInfoToCache(TextHandle textHandle) { }

	[Address(RVA = "0x1B02D90", Offset = "0x1B02D90", Length = "0x128")]
	[Token(Token = "0x60002AB")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	public void RemoveTextInfoFromCache(TextHandle textHandle) { }

}


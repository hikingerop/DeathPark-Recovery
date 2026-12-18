namespace UnityEngine.TextCore.Text;

[Token(Token = "0x200005D")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal class TextHandleTemporaryCache
{
	[Token(Token = "0x400035A")]
	internal const int s_MinFramesInCache = 2; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000359")]
	internal LinkedList<TextInfo> s_TextInfoPool; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400035B")]
	internal int currentFrame; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400035C")]
	private object syncRoot; //Field offset: 0x20

	[Address(RVA = "0x1B055CC", Offset = "0x1B055CC", Length = "0xA8")]
	[Token(Token = "0x60002B3")]
	public TextHandleTemporaryCache() { }

	[Address(RVA = "0x1B028B0", Offset = "0x1B028B0", Length = "0x4E0")]
	[Token(Token = "0x60002AE")]
	public void AddTextInfoToCache(TextHandle textHandle, int hashCode) { }

	[Address(RVA = "0x1B05D34", Offset = "0x1B05D34", Length = "0x104")]
	[Token(Token = "0x60002AD")]
	public void ClearTemporaryCache() { }

	[Address(RVA = "0x1B05F94", Offset = "0x1B05F94", Length = "0x28C")]
	[Token(Token = "0x60002B1")]
	private void RecycleTextInfoFromCache(TextHandle textHandle) { }

	[Address(RVA = "0x1B05E64", Offset = "0x1B05E64", Length = "0x130")]
	[Token(Token = "0x60002B0")]
	private void RefreshCaching(TextHandle textHandle) { }

	[Address(RVA = "0x1B06220", Offset = "0x1B06220", Length = "0x21C")]
	[Token(Token = "0x60002AF")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	public override void RemoveTextInfoFromCache(TextHandle textHandle) { }

	[Address(RVA = "0x1B02F24", Offset = "0x1B02F24", Length = "0x1C")]
	[Token(Token = "0x60002B2")]
	public void UpdateCurrentFrame() { }

}


namespace UnityEngine.TextCore.Text;

[ExcludeFromObjectFactory]
[ExcludeFromPreset]
[Token(Token = "0x200003D")]
public class TextStyleSheet : ScriptableObject
{
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000184")]
	private List<TextStyle> m_StyleList; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000185")]
	private Dictionary<Int32, TextStyle> m_StyleLookupDictionary; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000186")]
	private object styleLookupLock; //Field offset: 0x28

	[Token(Token = "0x17000051")]
	internal List<TextStyle> styles
	{
		[Address(RVA = "0x1AF8B6C", Offset = "0x1AF8B6C", Length = "0x8")]
		[Token(Token = "0x600019A")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1AF8FDC", Offset = "0x1AF8FDC", Length = "0xAC")]
	[Token(Token = "0x60001A0")]
	public TextStyleSheet() { }

	[Address(RVA = "0x1AF8B6C", Offset = "0x1AF8B6C", Length = "0x8")]
	[Token(Token = "0x600019A")]
	internal List<TextStyle> get_styles() { }

	[Address(RVA = "0x1AF8E0C", Offset = "0x1AF8E0C", Length = "0x130")]
	[Token(Token = "0x600019C")]
	public TextStyle GetStyle(int hashCode) { }

	[Address(RVA = "0x1AF8F3C", Offset = "0x1AF8F3C", Length = "0x9C")]
	[Token(Token = "0x600019D")]
	public TextStyle GetStyle(string name) { }

	[Address(RVA = "0x1AF8B78", Offset = "0x1AF8B78", Length = "0x294")]
	[Token(Token = "0x600019F")]
	private void LoadStyleDictionaryInternal() { }

	[Address(RVA = "0x1AF8FD8", Offset = "0x1AF8FD8", Length = "0x4")]
	[Token(Token = "0x600019E")]
	public void RefreshStyles() { }

	[Address(RVA = "0x1AF8B74", Offset = "0x1AF8B74", Length = "0x4")]
	[Token(Token = "0x600019B")]
	private void Reset() { }

}


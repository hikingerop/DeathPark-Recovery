namespace UnityEngine.TextCore.Text;

[Token(Token = "0x200006A")]
public class UnicodeLineBreakingRules
{
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x4000485")]
	private TextAsset m_UnicodeLineBreakingRules; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000486")]
	private TextAsset m_LeadingCharacters; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000487")]
	private TextAsset m_FollowingCharacters; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000488")]
	private bool m_UseModernHangulLineBreakingRules; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000489")]
	private HashSet<UInt32> m_LeadingCharactersLookup; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400048A")]
	private HashSet<UInt32> m_FollowingCharactersLookup; //Field offset: 0x38

	[Token(Token = "0x1700007A")]
	internal HashSet<UInt32> followingCharactersLookup
	{
		[Address(RVA = "0x1B08A9C", Offset = "0x1B08A9C", Length = "0x24")]
		[Token(Token = "0x60002EC")]
		internal get { } //Length: 36
	}

	[Token(Token = "0x17000079")]
	internal HashSet<UInt32> leadingCharactersLookup
	{
		[Address(RVA = "0x1B0888C", Offset = "0x1B0888C", Length = "0x24")]
		[Token(Token = "0x60002EB")]
		internal get { } //Length: 36
	}

	[Token(Token = "0x1700007B")]
	public bool useModernHangulLineBreakingRules
	{
		[Address(RVA = "0x1B08AC0", Offset = "0x1B08AC0", Length = "0x8")]
		[Token(Token = "0x60002ED")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1B08BB8", Offset = "0x1B08BB8", Length = "0x8")]
	[Token(Token = "0x60002F0")]
	public UnicodeLineBreakingRules() { }

	[Address(RVA = "0x1B08A9C", Offset = "0x1B08A9C", Length = "0x24")]
	[Token(Token = "0x60002EC")]
	internal HashSet<UInt32> get_followingCharactersLookup() { }

	[Address(RVA = "0x1B0888C", Offset = "0x1B0888C", Length = "0x24")]
	[Token(Token = "0x60002EB")]
	internal HashSet<UInt32> get_leadingCharactersLookup() { }

	[Address(RVA = "0x1B08AC0", Offset = "0x1B08AC0", Length = "0x8")]
	[Token(Token = "0x60002ED")]
	public bool get_useModernHangulLineBreakingRules() { }

	[Address(RVA = "0x1B08AC8", Offset = "0x1B08AC8", Length = "0xF0")]
	[Token(Token = "0x60002EF")]
	private static HashSet<UInt32> GetCharacters(TextAsset file) { }

	[Address(RVA = "0x1B088B0", Offset = "0x1B088B0", Length = "0x1EC")]
	[Token(Token = "0x60002EE")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal void LoadLineBreakingRules() { }

}


namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000014")]
internal class Changelog
{
	[Token(Token = "0x400005A")]
	private const string k_ChangelogEntryPattern = "(##\s\[[0-9]+\.[0-9]+\.[0-9]+(\-[a-zA-Z]+(\.[0-9]+)*)*\])"; //Field offset: 0x0
	[Token(Token = "0x400005B")]
	private const string k_VersionInfoPattern = "(?<=##\s\[).*(?=\])"; //Field offset: 0x0
	[Token(Token = "0x400005C")]
	private const string k_VersionDatePattern = "(?<=##\s\[.*\]\s-\s)[0-9-]*"; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x400005D")]
	private List<ChangelogEntry> m_Entries; //Field offset: 0x10

	[Token(Token = "0x17000023")]
	public ReadOnlyCollection<ChangelogEntry> entries
	{
		[Address(RVA = "0x17F524C", Offset = "0x17F524C", Length = "0x7C")]
		[Token(Token = "0x600007D")]
		 get { } //Length: 124
	}

	[Address(RVA = "0x17F52C8", Offset = "0x17F52C8", Length = "0x278")]
	[Token(Token = "0x600007E")]
	public Changelog(string log) { }

	[Address(RVA = "0x17F5540", Offset = "0x17F5540", Length = "0x168")]
	[Token(Token = "0x600007F")]
	private ChangelogEntry CreateEntry(string version, string contents) { }

	[Address(RVA = "0x17F524C", Offset = "0x17F524C", Length = "0x7C")]
	[Token(Token = "0x600007D")]
	public ReadOnlyCollection<ChangelogEntry> get_entries() { }

}


namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000013")]
internal class ChangelogEntry
{
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x4000058")]
	private SemVer m_VersionInfo; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000059")]
	private string m_ReleaseNotes; //Field offset: 0x18

	[Token(Token = "0x17000022")]
	public string releaseNotes
	{
		[Address(RVA = "0x17F51B4", Offset = "0x17F51B4", Length = "0x8")]
		[Token(Token = "0x600007A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000021")]
	public SemVer versionInfo
	{
		[Address(RVA = "0x17F51AC", Offset = "0x17F51AC", Length = "0x8")]
		[Token(Token = "0x6000079")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x17F51BC", Offset = "0x17F51BC", Length = "0x2C")]
	[Token(Token = "0x600007B")]
	public ChangelogEntry(SemVer version, string releaseNotes) { }

	[Address(RVA = "0x17F51B4", Offset = "0x17F51B4", Length = "0x8")]
	[Token(Token = "0x600007A")]
	public string get_releaseNotes() { }

	[Address(RVA = "0x17F51AC", Offset = "0x17F51AC", Length = "0x8")]
	[Token(Token = "0x6000079")]
	public SemVer get_versionInfo() { }

	[Address(RVA = "0x17F51E8", Offset = "0x17F51E8", Length = "0x64")]
	[Token(Token = "0x600007C")]
	public virtual string ToString() { }

}


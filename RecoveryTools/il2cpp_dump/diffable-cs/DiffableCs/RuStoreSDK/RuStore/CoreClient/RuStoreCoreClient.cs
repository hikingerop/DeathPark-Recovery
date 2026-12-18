namespace RuStore.CoreClient;

[Token(Token = "0x2000056")]
public class RuStoreCoreClient
{
	[Token(Token = "0x40000CC")]
	public static string PluginVersion; //Field offset: 0x0
	[Token(Token = "0x40000CD")]
	private static RuStoreCoreClient instance; //Field offset: 0x8
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000CE")]
	private readonly AndroidJavaObject <clientWrapper>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000068")]
	private AndroidJavaObject clientWrapper
	{
		[Address(RVA = "0x13A80BC", Offset = "0x13A80BC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600010D")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000069")]
	public static RuStoreCoreClient Instance
	{
		[Address(RVA = "0x13A1444", Offset = "0x13A1444", Length = "0x9C")]
		[Token(Token = "0x600010E")]
		 get { } //Length: 156
	}

	[Address(RVA = "0x13A85FC", Offset = "0x13A85FC", Length = "0x6C")]
	[Token(Token = "0x6000115")]
	private static RuStoreCoreClient() { }

	[Address(RVA = "0x13A80C4", Offset = "0x13A80C4", Length = "0x1C8")]
	[Token(Token = "0x600010F")]
	private RuStoreCoreClient() { }

	[Address(RVA = "0x13A80BC", Offset = "0x13A80BC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600010D")]
	private AndroidJavaObject get_clientWrapper() { }

	[Address(RVA = "0x13A1444", Offset = "0x13A1444", Length = "0x9C")]
	[Token(Token = "0x600010E")]
	public static RuStoreCoreClient get_Instance() { }

	[Address(RVA = "0x13A828C", Offset = "0x13A828C", Length = "0xE8")]
	[Token(Token = "0x6000114")]
	private bool IsPlatformSupported(Action<RuStoreError> onFailure = null) { }

	[Address(RVA = "0x13A14E0", Offset = "0x13A14E0", Length = "0xFC")]
	[Token(Token = "0x6000110")]
	public bool IsRuStoreInstalled() { }

	[Address(RVA = "0x13A844C", Offset = "0x13A844C", Length = "0xD8")]
	[Token(Token = "0x6000112")]
	public void openRuStore() { }

	[Address(RVA = "0x13A8524", Offset = "0x13A8524", Length = "0xD8")]
	[Token(Token = "0x6000113")]
	public void openRuStoreAuthorization() { }

	[Address(RVA = "0x13A8374", Offset = "0x13A8374", Length = "0xD8")]
	[Token(Token = "0x6000111")]
	public void openRuStoreDownloadInstruction() { }

}


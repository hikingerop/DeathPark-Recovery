namespace UnityEngine.Purchasing;

[Token(Token = "0x20000C8")]
internal class StoreConfiguration
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001A2")]
	private AppStore <androidStore>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x1700004F")]
	public private AppStore androidStore
	{
		[Address(RVA = "0x189556C", Offset = "0x189556C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600027D")]
		 get { } //Length: 8
		[Address(RVA = "0x1895574", Offset = "0x1895574", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600027E")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x189557C", Offset = "0x189557C", Length = "0x28")]
	[Token(Token = "0x600027F")]
	public StoreConfiguration(AppStore store) { }

	[Address(RVA = "0x18955A4", Offset = "0x18955A4", Length = "0x254")]
	[Token(Token = "0x6000280")]
	public static StoreConfiguration Deserialize(string json) { }

	[Address(RVA = "0x189556C", Offset = "0x189556C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600027D")]
	public AppStore get_androidStore() { }

	[Address(RVA = "0x1895574", Offset = "0x1895574", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600027E")]
	private void set_androidStore(AppStore value) { }

}


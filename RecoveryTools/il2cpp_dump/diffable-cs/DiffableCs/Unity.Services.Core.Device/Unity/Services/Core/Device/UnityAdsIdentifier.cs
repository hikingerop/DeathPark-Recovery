namespace Unity.Services.Core.Device;

[Token(Token = "0x2000005")]
internal class UnityAdsIdentifier : IUserIdentifierProvider
{

	[Token(Token = "0x17000003")]
	private static string IdentifierForInstallAndroid
	{
		[Address(RVA = "0x199B158", Offset = "0x199B158", Length = "0x78")]
		[Token(Token = "0x6000011")]
		private get { } //Length: 120
		[Address(RVA = "0x199B1D8", Offset = "0x199B1D8", Length = "0x68")]
		[Token(Token = "0x6000012")]
		private set { } //Length: 104
	}

	[Token(Token = "0x17000002")]
	public override string UserId
	{
		[Address(RVA = "0x199B154", Offset = "0x199B154", Length = "0x4")]
		[Token(Token = "0x600000F")]
		 get { } //Length: 4
		[Address(RVA = "0x199B1D0", Offset = "0x199B1D0", Length = "0x8")]
		[Token(Token = "0x6000010")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x199A26C", Offset = "0x199A26C", Length = "0x8")]
	[Token(Token = "0x6000013")]
	public UnityAdsIdentifier() { }

	[Address(RVA = "0x199B158", Offset = "0x199B158", Length = "0x78")]
	[Token(Token = "0x6000011")]
	private static string get_IdentifierForInstallAndroid() { }

	[Address(RVA = "0x199B154", Offset = "0x199B154", Length = "0x4")]
	[Token(Token = "0x600000F")]
	public override string get_UserId() { }

	[Address(RVA = "0x199B1D8", Offset = "0x199B1D8", Length = "0x68")]
	[Token(Token = "0x6000012")]
	private static void set_IdentifierForInstallAndroid(string value) { }

	[Address(RVA = "0x199B1D0", Offset = "0x199B1D0", Length = "0x8")]
	[Token(Token = "0x6000010")]
	public override void set_UserId(string value) { }

}


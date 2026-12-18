namespace CAS;

[Token(Token = "0x2000008")]
[WikiPage("https://docs.page/cleveradssolutions/docs/Unity/Initialize-SDK")]
public static class MobileAds
{
	[Token(Token = "0x400000B")]
	public const string wrapperVersion = "4.8.0"; //Field offset: 0x0

	[Token(Token = "0x14000001")]
	public static event Action OnApplicationBackground
	{
		[Address(RVA = "0xEC007C", Offset = "0xEC007C", Length = "0xCC")]
		[Token(Token = "0x600000F")]
		 add { } //Length: 204
		[Address(RVA = "0xEC0238", Offset = "0xEC0238", Length = "0xD0")]
		[Token(Token = "0x6000010")]
		 remove { } //Length: 208
	}

	[Token(Token = "0x14000002")]
	public static event Action OnApplicationForeground
	{
		[Address(RVA = "0xEC0308", Offset = "0xEC0308", Length = "0xD0")]
		[Token(Token = "0x6000011")]
		 add { } //Length: 208
		[Address(RVA = "0xEC03D8", Offset = "0xEC03D8", Length = "0xD0")]
		[Token(Token = "0x6000012")]
		 remove { } //Length: 208
	}

	[Token(Token = "0x17000002")]
	public static IMediationManager manager
	{
		[Address(RVA = "0xEBFE7C", Offset = "0xEBFE7C", Length = "0x4C")]
		[Token(Token = "0x600000D")]
		 get { } //Length: 76
	}

	[Token(Token = "0x17000001")]
	public static IAdsSettings settings
	{
		[Address(RVA = "0xEBFD90", Offset = "0xEBFD90", Length = "0x4C")]
		[Token(Token = "0x600000C")]
		 get { } //Length: 76
	}

	[Token(Token = "0x17000003")]
	public static ITargetingOptions targetingOptions
	{
		[Address(RVA = "0xEBFFA8", Offset = "0xEBFFA8", Length = "0x4C")]
		[Token(Token = "0x600000E")]
		 get { } //Length: 76
	}

	[Address(RVA = "0xEC007C", Offset = "0xEC007C", Length = "0xCC")]
	[Token(Token = "0x600000F")]
	public static void add_OnApplicationBackground(Action value) { }

	[Address(RVA = "0xEC0308", Offset = "0xEC0308", Length = "0xD0")]
	[Token(Token = "0x6000011")]
	public static void add_OnApplicationForeground(Action value) { }

	[Address(RVA = "0xEC070C", Offset = "0xEC070C", Length = "0x4C")]
	[Token(Token = "0x6000015")]
	public static IManagerBuilder BuildManager() { }

	[Address(RVA = "0xEBFE7C", Offset = "0xEBFE7C", Length = "0x4C")]
	[Token(Token = "0x600000D")]
	public static IMediationManager get_manager() { }

	[Address(RVA = "0xEBFD90", Offset = "0xEBFD90", Length = "0x4C")]
	[Token(Token = "0x600000C")]
	public static IAdsSettings get_settings() { }

	[Address(RVA = "0xEBFFA8", Offset = "0xEBFFA8", Length = "0x4C")]
	[Token(Token = "0x600000E")]
	public static ITargetingOptions get_targetingOptions() { }

	[Address(RVA = "0xEC09B0", Offset = "0xEC09B0", Length = "0x4C")]
	[Token(Token = "0x6000017")]
	public static AdNetwork[] GetActiveNetworks() { }

	[Address(RVA = "0xEC05E4", Offset = "0xEC05E4", Length = "0x4C")]
	[Token(Token = "0x6000014")]
	public static float GetDeviceScreenScale() { }

	[Address(RVA = "0xEC04A8", Offset = "0xEC04A8", Length = "0x4C")]
	[Token(Token = "0x6000013")]
	public static string GetSDKVersion() { }

	[Address(RVA = "0xEC0B2C", Offset = "0xEC0B2C", Length = "0x54")]
	[Token(Token = "0x6000018")]
	public static bool IsActiveNetwork(AdNetwork network) { }

	[Address(RVA = "0xEC0238", Offset = "0xEC0238", Length = "0xD0")]
	[Token(Token = "0x6000010")]
	public static void remove_OnApplicationBackground(Action value) { }

	[Address(RVA = "0xEC03D8", Offset = "0xEC03D8", Length = "0xD0")]
	[Token(Token = "0x6000012")]
	public static void remove_OnApplicationForeground(Action value) { }

	[Address(RVA = "0xEC0C64", Offset = "0xEC0C64", Length = "0x54")]
	[Token(Token = "0x6000019")]
	public static void ReportCustomRevenue(string json) { }

	[Address(RVA = "0xEC0D98", Offset = "0xEC0D98", Length = "0x4")]
	[Obsolete("Use ShowIfRequired() or Show() methods for ConsentFlow insntance.")]
	[Token(Token = "0x600001A")]
	public static void ShowConsentFlow(ConsentFlow flow) { }

	[Address(RVA = "0xEC088C", Offset = "0xEC088C", Length = "0x4C")]
	[Token(Token = "0x6000016")]
	public static void ValidateIntegration() { }

}


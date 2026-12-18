namespace CAS;

[Token(Token = "0x200000F")]
internal static class CASFactory
{
	[Token(Token = "0x400004A")]
	private static IAppStateEventClient appStateEventClient; //Field offset: 0x0
	[Token(Token = "0x400004B")]
	private static IAdsSettings settings; //Field offset: 0x8
	[Token(Token = "0x400004C")]
	private static List<CASManagerBase> managers; //Field offset: 0x10
	[CompilerGenerated]
	[Token(Token = "0x400004D")]
	private static ManagerStateChanges OnManagerStateChanged; //Field offset: 0x18
	[Token(Token = "0x400004E")]
	internal static Status consentFlowStatus; //Field offset: 0x20

	[Token(Token = "0x14000027")]
	internal static event ManagerStateChanges OnManagerStateChanged
	{
		[Address(RVA = "0xEC51E0", Offset = "0xEC51E0", Length = "0xDC")]
		[CompilerGenerated]
		[Token(Token = "0x60000A1")]
		internal add { } //Length: 220
		[Address(RVA = "0xEC52BC", Offset = "0xEC52BC", Length = "0xDC")]
		[CompilerGenerated]
		[Token(Token = "0x60000A2")]
		internal remove { } //Length: 220
	}

	[Token(Token = "0x17000010")]
	internal static bool isDebug
	{
		[Address(RVA = "0xEC5398", Offset = "0xEC5398", Length = "0xC8")]
		[Token(Token = "0x60000A3")]
		internal get { } //Length: 200
	}

	[Address(RVA = "0xEC6F20", Offset = "0xEC6F20", Length = "0x4C")]
	[Token(Token = "0x60000BB")]
	private static CASFactory() { }

	[Address(RVA = "0xEC51E0", Offset = "0xEC51E0", Length = "0xDC")]
	[CompilerGenerated]
	[Token(Token = "0x60000A1")]
	internal static void add_OnManagerStateChanged(ManagerStateChanges value) { }

	[Address(RVA = "0xEC5D50", Offset = "0xEC5D50", Length = "0x490")]
	[Token(Token = "0x60000AF")]
	internal static IMediationManager CreateManager(CASInitSettings initSettings) { }

	[Address(RVA = "0xEC54B8", Offset = "0xEC54B8", Length = "0x434")]
	[Token(Token = "0x60000A6")]
	private static IAdsSettings CreateSettigns(CASInitSettings initSettings) { }

	[Address(RVA = "0xEC5398", Offset = "0xEC5398", Length = "0xC8")]
	[Token(Token = "0x60000A3")]
	internal static bool get_isDebug() { }

	[Address(RVA = "0xEC660C", Offset = "0xEC660C", Length = "0xF0")]
	[Token(Token = "0x60000B3")]
	internal static string GetActiveMediationPattern() { }

	[Address(RVA = "0xEC09FC", Offset = "0xEC09FC", Length = "0x130")]
	[Token(Token = "0x60000B4")]
	internal static AdNetwork[] GetActiveNetworks() { }

	[Address(RVA = "0xEBFDDC", Offset = "0xEBFDDC", Length = "0xA0")]
	[Token(Token = "0x60000A9")]
	internal static IAdsSettings GetAdsSettings() { }

	[Address(RVA = "0xEC0148", Offset = "0xEC0148", Length = "0xF0")]
	[Token(Token = "0x60000A8")]
	internal static IAppStateEventClient GetAppStateEventClient() { }

	[Address(RVA = "0xEC0630", Offset = "0xEC0630", Length = "0xDC")]
	[Token(Token = "0x60000AC")]
	internal static float GetDeviceScreenScale() { }

	[Address(RVA = "0xEBFEC8", Offset = "0xEBFEC8", Length = "0xE0")]
	[Token(Token = "0x60000A4")]
	internal static IMediationManager GetMainManagerOrNull() { }

	[Address(RVA = "0xEC04F4", Offset = "0xEC04F4", Length = "0xF0")]
	[Token(Token = "0x60000AB")]
	internal static string GetSDKVersion() { }

	[Address(RVA = "0xEBFFF4", Offset = "0xEBFFF4", Length = "0x88")]
	[Token(Token = "0x60000AA")]
	internal static ITargetingOptions GetTargetingOptions() { }

	[Address(RVA = "0xEC6D68", Offset = "0xEC6D68", Length = "0x1B8")]
	[Token(Token = "0x60000B7")]
	internal static void HandleConsentFlow(ConsentFlow flow, Status status) { }

	[Address(RVA = "0xEC0B80", Offset = "0xEC0B80", Length = "0xE4")]
	[Token(Token = "0x60000B5")]
	internal static bool IsActiveNetwork(AdNetwork network) { }

	[Address(RVA = "0xEC357C", Offset = "0xEC357C", Length = "0x108")]
	[Token(Token = "0x60000AE")]
	public static bool IsAutoload(AdType type) { }

	[Address(RVA = "0xEC0758", Offset = "0xEC0758", Length = "0x134")]
	[Token(Token = "0x60000A7")]
	internal static CASInitSettings LoadDefaultBuiderFromResources() { }

	[Address(RVA = "0xEC5460", Offset = "0xEC5460", Length = "0x58")]
	[Token(Token = "0x60000A5")]
	private static CASInitSettings LoadInitSettingsFromResources() { }

	[Address(RVA = "0xEC41D4", Offset = "0xEC41D4", Length = "0x120")]
	[Token(Token = "0x60000B1")]
	internal static void OnManagerInitialized(CASManagerBase manager) { }

	[Address(RVA = "0xEC52BC", Offset = "0xEC52BC", Length = "0xDC")]
	[CompilerGenerated]
	[Token(Token = "0x60000A2")]
	internal static void remove_OnManagerStateChanged(ManagerStateChanges value) { }

	[Address(RVA = "0xEC0CB8", Offset = "0xEC0CB8", Length = "0xE0")]
	[Token(Token = "0x60000AD")]
	internal static void ReportCustomRevenue(string json) { }

	[Address(RVA = "0xEC4F10", Offset = "0xEC4F10", Length = "0x1B4")]
	[Token(Token = "0x60000BA")]
	internal static void RuntimeLog(AdSize adSize, string message) { }

	[Address(RVA = "0xEC42F4", Offset = "0xEC42F4", Length = "0x1B4")]
	[Token(Token = "0x60000B9")]
	internal static void RuntimeLog(int adType, string message) { }

	[Address(RVA = "0xEBF8C4", Offset = "0xEBF8C4", Length = "0x254")]
	[Token(Token = "0x60000B6")]
	internal static void ShowConsentFlow(ConsentFlow flow, bool ifRequired) { }

	[Address(RVA = "0xEC6264", Offset = "0xEC6264", Length = "0x18C")]
	[Token(Token = "0x60000B0")]
	internal static bool TryGetManagerByIndexAsync(int index, ManagerStateChanges managerStateHandler) { }

	[Address(RVA = "0xEC63F0", Offset = "0xEC63F0", Length = "0x158")]
	[Token(Token = "0x60000B8")]
	internal static void UnityLog(string message) { }

	[Address(RVA = "0xEC08D8", Offset = "0xEC08D8", Length = "0xD8")]
	[Token(Token = "0x60000B2")]
	internal static void ValidateIntegration() { }

}


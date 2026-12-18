namespace CAS.Android;

[Token(Token = "0x2000013")]
internal static class CASJavaBridge
{
	[Token(Token = "0x4000074")]
	internal const string PluginPackage = "com.cleveradssolutions.plugin.unity"; //Field offset: 0x0
	[Token(Token = "0x4000075")]
	internal const string BridgeBuilderClass = "com.cleveradssolutions.plugin.unity.CASBridgeBuilder"; //Field offset: 0x0
	[Token(Token = "0x4000076")]
	internal const string SettingsClass = "com.cleveradssolutions.plugin.unity.CASBridgeSettings"; //Field offset: 0x0
	[Token(Token = "0x4000077")]
	internal const string AdCallbackClass = "com.cleveradssolutions.plugin.unity.CASCallback"; //Field offset: 0x0
	[Token(Token = "0x4000078")]
	internal const string AdViewClass = "com.cleveradssolutions.plugin.unity.CASView"; //Field offset: 0x0
	[Token(Token = "0x4000079")]
	internal const string ConsentFlowClass = "com.cleveradssolutions.plugin.unity.CASConsentFlow"; //Field offset: 0x0
	[Token(Token = "0x400007A")]
	internal const string SimpleCallbackClass = "com.cleveradssolutions.plugin.unity.CASSimpleCallback"; //Field offset: 0x0
	[Token(Token = "0x400007B")]
	internal const string AppStateEventNotifierClass = "com.cleveradssolutions.plugin.unity.AppStateEventNotifier"; //Field offset: 0x0
	[Token(Token = "0x400007C")]
	internal static bool executeEventsOnUnityThread; //Field offset: 0x0

	[Address(RVA = "0xEC7DD4", Offset = "0xEC7DD4", Length = "0x50")]
	[Token(Token = "0x600010D")]
	private static CASJavaBridge() { }

	[Address(RVA = "0xEC7C88", Offset = "0xEC7C88", Length = "0x14C")]
	[Token(Token = "0x600010C")]
	internal static void ExecuteEvent(Action adEvent) { }

}


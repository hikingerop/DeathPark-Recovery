namespace UnityEngine.Analytics;

[NativeHeader("Modules/UnityAnalytics/Public/UnityAnalytics.h")]
[NativeHeader("Modules/UnityAnalyticsCommon/Public/UnityAnalyticsCommon.h")]
[NativeHeader("Modules/UnityConnect/UnityConnectSettings.h")]
[NativeHeader("Modules/UnityAnalytics/Public/Events/UserCustomEvent.h")]
[Token(Token = "0x200000E")]
public static class Analytics
{

	[Address(RVA = "0x1D133B0", Offset = "0x1D133B0", Length = "0xA4")]
	[Token(Token = "0x6000027")]
	public static AnalyticsResult CustomEvent(string customEventName) { }

	[Address(RVA = "0x1D13454", Offset = "0x1D13454", Length = "0x1D8")]
	[Token(Token = "0x6000028")]
	public static AnalyticsResult CustomEvent(string customEventName, IDictionary<String, Object> eventData) { }

	[Address(RVA = "0x1D13158", Offset = "0x1D13158", Length = "0x28")]
	[ThreadSafe]
	[Token(Token = "0x6000024")]
	internal static bool IsInitialized() { }

	[Address(RVA = "0x1D1332C", Offset = "0x1D1332C", Length = "0x48")]
	[StaticAccessor("GetUnityAnalytics()", StaticAccessorType::Dot (0))]
	[Token(Token = "0x6000026")]
	private static AnalyticsResult SendCustomEvent(CustomEventData eventData) { }

	[Address(RVA = "0x1D13374", Offset = "0x1D13374", Length = "0x3C")]
	[Token(Token = "0x600002A")]
	private static AnalyticsResult SendCustomEvent_Injected(IntPtr eventData) { }

	[Address(RVA = "0x1D13180", Offset = "0x1D13180", Length = "0x170")]
	[StaticAccessor("GetUnityAnalytics()", StaticAccessorType::Dot (0))]
	[Token(Token = "0x6000025")]
	private static AnalyticsResult SendCustomEventName(string customEventName) { }

	[Address(RVA = "0x1D132F0", Offset = "0x1D132F0", Length = "0x3C")]
	[Token(Token = "0x6000029")]
	private static AnalyticsResult SendCustomEventName_Injected(ref ManagedSpanWrapper customEventName) { }

}


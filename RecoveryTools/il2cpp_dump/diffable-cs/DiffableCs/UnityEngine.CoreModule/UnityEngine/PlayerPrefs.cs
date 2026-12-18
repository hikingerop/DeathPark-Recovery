namespace UnityEngine;

[NativeHeader("Runtime/Utilities/PlayerPrefs.h")]
[Token(Token = "0x2000137")]
public class PlayerPrefs
{

	[Address(RVA = "0x1A2A084", Offset = "0x1A2A084", Length = "0x168")]
	[Token(Token = "0x6000942")]
	public static void DeleteKey(string key) { }

	[Address(RVA = "0x1A2A1EC", Offset = "0x1A2A1EC", Length = "0x3C")]
	[Token(Token = "0x600094B")]
	private static void DeleteKey_Injected(ref ManagedSpanWrapper key) { }

	[Address(RVA = "0x1A29960", Offset = "0x1A29960", Length = "0x17C")]
	[Token(Token = "0x600093C")]
	public static float GetFloat(string key, float defaultValue) { }

	[Address(RVA = "0x1A29B28", Offset = "0x1A29B28", Length = "0x8")]
	[Token(Token = "0x600093D")]
	public static float GetFloat(string key) { }

	[Address(RVA = "0x1A29ADC", Offset = "0x1A29ADC", Length = "0x4C")]
	[Token(Token = "0x6000948")]
	private static float GetFloat_Injected(ref ManagedSpanWrapper key, float defaultValue) { }

	[Address(RVA = "0x1A29744", Offset = "0x1A29744", Length = "0x178")]
	[Token(Token = "0x6000939")]
	public static int GetInt(string key, int defaultValue) { }

	[Address(RVA = "0x1A29900", Offset = "0x1A29900", Length = "0x8")]
	[Token(Token = "0x600093A")]
	public static int GetInt(string key) { }

	[Address(RVA = "0x1A298BC", Offset = "0x1A298BC", Length = "0x44")]
	[Token(Token = "0x6000947")]
	private static int GetInt_Injected(ref ManagedSpanWrapper key, int defaultValue) { }

	[Address(RVA = "0x1A29B88", Offset = "0x1A29B88", Length = "0x2B0")]
	[Token(Token = "0x600093F")]
	public static string GetString(string key, string defaultValue) { }

	[Address(RVA = "0x1A29E8C", Offset = "0x1A29E8C", Length = "0x48")]
	[Token(Token = "0x6000940")]
	public static string GetString(string key) { }

	[Address(RVA = "0x1A29E38", Offset = "0x1A29E38", Length = "0x54")]
	[Token(Token = "0x6000949")]
	private static void GetString_Injected(ref ManagedSpanWrapper key, ref ManagedSpanWrapper defaultValue, out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x1A29ED4", Offset = "0x1A29ED4", Length = "0x174")]
	[Token(Token = "0x6000941")]
	public static bool HasKey(string key) { }

	[Address(RVA = "0x1A2A048", Offset = "0x1A2A048", Length = "0x3C")]
	[Token(Token = "0x600094A")]
	private static bool HasKey_Injected(ref ManagedSpanWrapper key) { }

	[Address(RVA = "0x1A2A228", Offset = "0x1A2A228", Length = "0x28")]
	[NativeMethod("Sync")]
	[Token(Token = "0x6000943")]
	public static void Save() { }

	[Address(RVA = "0x1A29908", Offset = "0x1A29908", Length = "0x58")]
	[Token(Token = "0x600093B")]
	public static void SetFloat(string key, float value) { }

	[Address(RVA = "0x1A296EC", Offset = "0x1A296EC", Length = "0x58")]
	[Token(Token = "0x6000938")]
	public static void SetInt(string key, int value) { }

	[Address(RVA = "0x1A29B30", Offset = "0x1A29B30", Length = "0x58")]
	[Token(Token = "0x600093E")]
	public static void SetString(string key, string value) { }

	[Address(RVA = "0x1A2929C", Offset = "0x1A2929C", Length = "0x184")]
	[NativeMethod("SetFloat")]
	[Token(Token = "0x6000936")]
	private static bool TrySetFloat(string key, float value) { }

	[Address(RVA = "0x1A29420", Offset = "0x1A29420", Length = "0x4C")]
	[Token(Token = "0x6000945")]
	private static bool TrySetFloat_Injected(ref ManagedSpanWrapper key, float value) { }

	[Address(RVA = "0x1A290DC", Offset = "0x1A290DC", Length = "0x17C")]
	[NativeMethod("SetInt")]
	[Token(Token = "0x6000935")]
	private static bool TrySetInt(string key, int value) { }

	[Address(RVA = "0x1A29258", Offset = "0x1A29258", Length = "0x44")]
	[Token(Token = "0x6000944")]
	private static bool TrySetInt_Injected(ref ManagedSpanWrapper key, int value) { }

	[Address(RVA = "0x1A2946C", Offset = "0x1A2946C", Length = "0x23C")]
	[NativeMethod("SetString")]
	[Token(Token = "0x6000937")]
	private static bool TrySetSetString(string key, string value) { }

	[Address(RVA = "0x1A296A8", Offset = "0x1A296A8", Length = "0x44")]
	[Token(Token = "0x6000946")]
	private static bool TrySetSetString_Injected(ref ManagedSpanWrapper key, ref ManagedSpanWrapper value) { }

}


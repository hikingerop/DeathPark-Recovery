namespace Unity.Services.Core.Device;

[Token(Token = "0x2000003")]
internal static class AndroidUtils
{

	[Address(RVA = "0x199A7F0", Offset = "0x199A7F0", Length = "0x130")]
	[Token(Token = "0x6000007")]
	public static AndroidJavaObject GetSharedPreferences(AndroidJavaObject context, string name, int mode = 0) { }

	[Address(RVA = "0x199A920", Offset = "0x199A920", Length = "0x128")]
	[Token(Token = "0x6000008")]
	public static AndroidJavaObject GetSharedPreferences(string name, int mode = 0) { }

	[Address(RVA = "0x199A654", Offset = "0x199A654", Length = "0x19C")]
	[Token(Token = "0x6000006")]
	public static AndroidJavaObject GetUnityActivity() { }

	[Address(RVA = "0x199AA48", Offset = "0x199AA48", Length = "0x13C")]
	[Token(Token = "0x6000009")]
	public static string SharedPreferencesGetString(string name, string key, string defValue = "") { }

	[Address(RVA = "0x199AB84", Offset = "0x199AB84", Length = "0x258")]
	[Token(Token = "0x600000A")]
	public static string SharedPreferencesGetString(AndroidJavaObject preferences, string key, string defValue = "") { }

	[Address(RVA = "0x199ADDC", Offset = "0x199ADDC", Length = "0x130")]
	[Token(Token = "0x600000B")]
	public static void SharedPreferencesPutString(string name, string key, string value) { }

	[Address(RVA = "0x199AF0C", Offset = "0x199AF0C", Length = "0x248")]
	[Token(Token = "0x600000C")]
	public static void SharedPreferencesPutString(AndroidJavaObject preferences, string key, string value) { }

}


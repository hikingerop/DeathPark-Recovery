namespace UnityEngine;

[NativeConditional("PLATFORM_ANDROID")]
[NativeHeader("Modules/AndroidJNI/Public/AndroidJNIBindingsHelpers.h")]
[StaticAccessor("AndroidJNIBindingsHelpers", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x2000004")]
[UsedByNativeCode]
public static class AndroidJNIHelper
{

	[Token(Token = "0x17000001")]
	public static bool debug
	{
		[Address(RVA = "0x19CD6B8", Offset = "0x19CD6B8", Length = "0x28")]
		[Token(Token = "0x6000001")]
		 get { } //Length: 40
		[Address(RVA = "0x19CD6E0", Offset = "0x19CD6E0", Length = "0x3C")]
		[Token(Token = "0x6000002")]
		 set { } //Length: 60
	}

	[Address(RVA = "0x19D0D2C", Offset = "0x19D0D2C", Length = "0x68")]
	[Token(Token = "0x600001B")]
	public static IntPtr Box(sbyte value) { }

	[Address(RVA = "0x19D1004", Offset = "0x19D1004", Length = "0x68")]
	[Token(Token = "0x6000022")]
	public static IntPtr Box(bool value) { }

	[Address(RVA = "0x19D0F9C", Offset = "0x19D0F9C", Length = "0x68")]
	[Token(Token = "0x6000021")]
	public static IntPtr Box(char value) { }

	[Address(RVA = "0x19D0F34", Offset = "0x19D0F34", Length = "0x68")]
	[Token(Token = "0x6000020")]
	public static IntPtr Box(double value) { }

	[Address(RVA = "0x19D0ECC", Offset = "0x19D0ECC", Length = "0x68")]
	[Token(Token = "0x600001F")]
	public static IntPtr Box(float value) { }

	[Address(RVA = "0x19D0E64", Offset = "0x19D0E64", Length = "0x68")]
	[Token(Token = "0x600001E")]
	public static IntPtr Box(long value) { }

	[Address(RVA = "0x19D0DFC", Offset = "0x19D0DFC", Length = "0x68")]
	[Token(Token = "0x600001D")]
	public static IntPtr Box(int value) { }

	[Address(RVA = "0x19D0D94", Offset = "0x19D0D94", Length = "0x68")]
	[Token(Token = "0x600001C")]
	public static IntPtr Box(short value) { }

	[Address(RVA = "0x19D0A2C", Offset = "0x19D0A2C", Length = "0x1B0")]
	[Token(Token = "0x600001A")]
	private static IntPtr Box(jvalue val, string boxedClass, string signature) { }

	[Address(RVA = "0xEF1A2C", Offset = "0xEF1A2C", Length = "0xDC")]
	[Token(Token = "0x6000016")]
	public static ArrayType ConvertFromJNIArray(IntPtr array) { }

	[Address(RVA = "0x19CE2D8", Offset = "0x19CE2D8", Length = "0x54")]
	[Token(Token = "0x600000D")]
	public static IntPtr ConvertToJNIArray(Array array) { }

	[Address(RVA = "0x19CE0E0", Offset = "0x19CE0E0", Length = "0x148")]
	[Token(Token = "0x600000C")]
	public static IntPtr CreateJavaProxy(AndroidJavaProxy proxy) { }

	[Address(RVA = "0x19CE034", Offset = "0x19CE034", Length = "0x54")]
	[Token(Token = "0x600000B")]
	public static IntPtr CreateJavaRunnable(AndroidJavaRunnable jrunnable) { }

	[Address(RVA = "0x19CEFE0", Offset = "0x19CEFE0", Length = "0xBC")]
	[Token(Token = "0x600000E")]
	public static jvalue[] CreateJNIArgArray(Object[] args) { }

	[Address(RVA = "0x19CF5A8", Offset = "0x19CF5A8", Length = "0x12C")]
	[Token(Token = "0x600000F")]
	public static void CreateJNIArgArray(Object[] args, Span<jvalue> jniArgs) { }

	[Address(RVA = "0x19CF6D4", Offset = "0x19CF6D4", Length = "0x90")]
	[Token(Token = "0x6000010")]
	public static void DeleteJNIArgArray(Object[] args, jvalue[] jniArgs) { }

	[Address(RVA = "0x19CF8D0", Offset = "0x19CF8D0", Length = "0x6C")]
	[Token(Token = "0x6000011")]
	public static void DeleteJNIArgArray(Object[] args, Span<jvalue> jniArgs) { }

	[Address(RVA = "0x19CD6B8", Offset = "0x19CD6B8", Length = "0x28")]
	[Token(Token = "0x6000001")]
	public static bool get_debug() { }

	[Address(RVA = "0x19CD71C", Offset = "0x19CD71C", Length = "0x48")]
	[Token(Token = "0x6000003")]
	public static IntPtr GetConstructorID(IntPtr javaClass) { }

	[Address(RVA = "0x19CD764", Offset = "0x19CD764", Length = "0x64")]
	[Token(Token = "0x6000004")]
	public static IntPtr GetConstructorID(IntPtr javaClass, string signature) { }

	[Address(RVA = "0x19CF93C", Offset = "0x19CF93C", Length = "0x64")]
	[Token(Token = "0x6000012")]
	public static IntPtr GetConstructorID(IntPtr jclass, Object[] args) { }

	[Address(RVA = "0xEF1B08", Offset = "0xEF1B08", Length = "0x7C")]
	[Token(Token = "0x6000018")]
	public static IntPtr GetFieldID(IntPtr jclass, string fieldName, bool isStatic) { }

	[Address(RVA = "0x19CDD08", Offset = "0x19CDD08", Length = "0x7C")]
	[Token(Token = "0x600000A")]
	public static IntPtr GetFieldID(IntPtr javaClass, string fieldName, string signature, bool isStatic) { }

	[Address(RVA = "0x19CDD84", Offset = "0x19CDD84", Length = "0x8")]
	[Token(Token = "0x6000009")]
	public static IntPtr GetFieldID(IntPtr javaClass, string fieldName, string signature) { }

	[Address(RVA = "0x19CDCAC", Offset = "0x19CDCAC", Length = "0x5C")]
	[Token(Token = "0x6000008")]
	public static IntPtr GetFieldID(IntPtr javaClass, string fieldName) { }

	[Address(RVA = "0x19CFA0C", Offset = "0x19CFA0C", Length = "0x7C")]
	[Token(Token = "0x6000013")]
	public static IntPtr GetMethodID(IntPtr jclass, string methodName, Object[] args, bool isStatic) { }

	[Address(RVA = "0x19CDA8C", Offset = "0x19CDA8C", Length = "0x8")]
	[Token(Token = "0x6000006")]
	public static IntPtr GetMethodID(IntPtr javaClass, string methodName, string signature) { }

	[Address(RVA = "0x19CDA10", Offset = "0x19CDA10", Length = "0x7C")]
	[Token(Token = "0x6000007")]
	public static IntPtr GetMethodID(IntPtr javaClass, string methodName, string signature, bool isStatic) { }

	[Address(RVA = "0x19CD9B4", Offset = "0x19CD9B4", Length = "0x5C")]
	[Token(Token = "0x6000005")]
	public static IntPtr GetMethodID(IntPtr javaClass, string methodName) { }

	[Address(RVA = "0xEF1B84", Offset = "0xEF1B84", Length = "0x84")]
	[Token(Token = "0x6000017")]
	public static IntPtr GetMethodID(IntPtr jclass, string methodName, Object[] args, bool isStatic) { }

	[Address(RVA = "0x19D0880", Offset = "0x19D0880", Length = "0x54")]
	[Token(Token = "0x6000015")]
	public static string GetSignature(Object[] args) { }

	[Address(RVA = "0x19CFB0C", Offset = "0x19CFB0C", Length = "0x54")]
	[Token(Token = "0x6000014")]
	public static string GetSignature(object obj) { }

	[Address(RVA = "0xEF1C08", Offset = "0xEF1C08", Length = "0x64")]
	[Token(Token = "0x6000019")]
	public static string GetSignature(Object[] args) { }

	[Address(RVA = "0x19D106C", Offset = "0x19D106C", Length = "0xD4")]
	[Token(Token = "0x6000023")]
	private static IntPtr GetUnboxMethod(IntPtr obj, string methodName, string signature) { }

	[Address(RVA = "0x19CD6E0", Offset = "0x19CD6E0", Length = "0x3C")]
	[Token(Token = "0x6000002")]
	public static void set_debug(bool value) { }

	[Address(RVA = "0x19D1838", Offset = "0x19D1838", Length = "0x88")]
	[Token(Token = "0x600002A")]
	public static void Unbox(IntPtr obj, out char value) { }

	[Address(RVA = "0x19D1250", Offset = "0x19D1250", Length = "0x88")]
	[Token(Token = "0x6000024")]
	public static void Unbox(IntPtr obj, out sbyte value) { }

	[Address(RVA = "0x19D1348", Offset = "0x19D1348", Length = "0x88")]
	[Token(Token = "0x6000025")]
	public static void Unbox(IntPtr obj, out short value) { }

	[Address(RVA = "0x19D1440", Offset = "0x19D1440", Length = "0x88")]
	[Token(Token = "0x6000026")]
	public static void Unbox(IntPtr obj, out int value) { }

	[Address(RVA = "0x19D1538", Offset = "0x19D1538", Length = "0x88")]
	[Token(Token = "0x6000027")]
	public static void Unbox(IntPtr obj, out long value) { }

	[Address(RVA = "0x19D1630", Offset = "0x19D1630", Length = "0x88")]
	[Token(Token = "0x6000028")]
	public static void Unbox(IntPtr obj, out float value) { }

	[Address(RVA = "0x19D1734", Offset = "0x19D1734", Length = "0x88")]
	[Token(Token = "0x6000029")]
	public static void Unbox(IntPtr obj, out double value) { }

	[Address(RVA = "0x19D1930", Offset = "0x19D1930", Length = "0x8C")]
	[Token(Token = "0x600002B")]
	public static void Unbox(IntPtr obj, out bool value) { }

}


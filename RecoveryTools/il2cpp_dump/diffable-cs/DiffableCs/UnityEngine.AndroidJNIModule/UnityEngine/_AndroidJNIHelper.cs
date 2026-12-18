namespace UnityEngine;

[Token(Token = "0x2000010")]
[UsedByNativeCode]
internal sealed class _AndroidJNIHelper
{
	[Token(Token = "0x4000024")]
	private static int FRAME_SIZE_FOR_ARRAYS; //Field offset: 0x0

	[Address(RVA = "0x19E18DC", Offset = "0x19E18DC", Length = "0x4C")]
	[Token(Token = "0x600021D")]
	private static _AndroidJNIHelper() { }

	[Address(RVA = "0x19E18D4", Offset = "0x19E18D4", Length = "0x8")]
	[Token(Token = "0x600021C")]
	public _AndroidJNIHelper() { }

	[Address(RVA = "0x19DD1E0", Offset = "0x19DD1E0", Length = "0x8A4")]
	[Token(Token = "0x600020D")]
	public static AndroidJavaObject Box(object obj) { }

	[Address(RVA = "0xF60FA4", Offset = "0xF60FA4", Length = "0xAF0")]
	[Token(Token = "0x6000210")]
	public static ArrayType ConvertFromJNIArray(IntPtr array) { }

	[Address(RVA = "0x19CE32C", Offset = "0x19CE32C", Length = "0xCB4")]
	[Token(Token = "0x600020F")]
	public static IntPtr ConvertToJNIArray(Array array) { }

	[Address(RVA = "0x19CE250", Offset = "0x19CE250", Length = "0x88")]
	[Token(Token = "0x6000207")]
	public static IntPtr CreateJavaProxy(IntPtr player, IntPtr delegateHandle, AndroidJavaProxy proxy) { }

	[Address(RVA = "0x19CE088", Offset = "0x19CE088", Length = "0x58")]
	[Token(Token = "0x6000208")]
	public static IntPtr CreateJavaRunnable(AndroidJavaRunnable jrunnable) { }

	[Address(RVA = "0x19CF09C", Offset = "0x19CF09C", Length = "0x50C")]
	[Token(Token = "0x600020A")]
	public static void CreateJNIArgArray(Object[] args, Span<jvalue> ret) { }

	[Address(RVA = "0x19CF764", Offset = "0x19CF764", Length = "0x16C")]
	[Token(Token = "0x600020E")]
	public static void DeleteJNIArgArray(Object[] args, Span<jvalue> jniArgs) { }

	[Address(RVA = "0x19CD7C8", Offset = "0x19CD7C8", Length = "0x1EC")]
	[Token(Token = "0x6000215")]
	public static IntPtr GetConstructorID(IntPtr jclass, string signature) { }

	[Address(RVA = "0x19CF9A0", Offset = "0x19CF9A0", Length = "0x6C")]
	[Token(Token = "0x6000211")]
	public static IntPtr GetConstructorID(IntPtr jclass, Object[] args) { }

	[Address(RVA = "0x19CDD8C", Offset = "0x19CDD8C", Length = "0x2A8")]
	[Token(Token = "0x6000218")]
	public static IntPtr GetFieldID(IntPtr jclass, string fieldName, string signature, bool isStatic) { }

	[Address(RVA = "0xF61A94", Offset = "0xF61A94", Length = "0xBC")]
	[Token(Token = "0x6000214")]
	public static IntPtr GetFieldID(IntPtr jclass, string fieldName, bool isStatic) { }

	[Address(RVA = "0x19CDA94", Offset = "0x19CDA94", Length = "0x218")]
	[Token(Token = "0x6000216")]
	public static IntPtr GetMethodID(IntPtr jclass, string methodName, string signature, bool isStatic) { }

	[Address(RVA = "0x19CFA88", Offset = "0x19CFA88", Length = "0x84")]
	[Token(Token = "0x6000212")]
	public static IntPtr GetMethodID(IntPtr jclass, string methodName, Object[] args, bool isStatic) { }

	[Address(RVA = "0xF61B50", Offset = "0xF61B50", Length = "0x90")]
	[Token(Token = "0x6000213")]
	public static IntPtr GetMethodID(IntPtr jclass, string methodName, Object[] args, bool isStatic) { }

	[Address(RVA = "0x19E1840", Offset = "0x19E1840", Length = "0x94")]
	[Token(Token = "0x6000217")]
	private static IntPtr GetMethodIDFallback(IntPtr jclass, string methodName, string signature, bool isStatic) { }

	[Address(RVA = "0x19CFB60", Offset = "0x19CFB60", Length = "0xD20")]
	[Token(Token = "0x6000219")]
	public static string GetSignature(object obj) { }

	[Address(RVA = "0x19D08D4", Offset = "0x19D08D4", Length = "0x158")]
	[Token(Token = "0x600021A")]
	public static string GetSignature(Object[] args) { }

	[Address(RVA = "0xF61BE0", Offset = "0xF61BE0", Length = "0x218")]
	[Token(Token = "0x600021B")]
	public static string GetSignature(Object[] args) { }

	[Address(RVA = "0x19E0F60", Offset = "0x19E0F60", Length = "0xE8")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000209")]
	public static IntPtr InvokeJavaProxyMethod(AndroidJavaProxy proxy, IntPtr jmethodName, IntPtr jargs) { }

	[Address(RVA = "0x19DDE2C", Offset = "0x19DDE2C", Length = "0xA10")]
	[Token(Token = "0x600020C")]
	public static object Unbox(AndroidJavaObject obj) { }

	[Address(RVA = "0x19E1048", Offset = "0x19E1048", Length = "0x7F8")]
	[Token(Token = "0x600020B")]
	public static object UnboxArray(AndroidJavaObject obj) { }

}


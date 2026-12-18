namespace UnityEngine;

[NativeConditional("PLATFORM_ANDROID")]
[NativeHeader("Modules/AndroidJNI/Public/AndroidJNIBindingsHelpers.h")]
[StaticAccessor("AndroidJNIBindingsHelpers", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x2000005")]
public static class AndroidJNI
{
	[Token(Token = "0x2000006")]
	private struct JStringBinding : IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000D")]
		private IntPtr javaString; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400000E")]
		private IntPtr chars; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400000F")]
		private int length; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000010")]
		private bool ownsRef; //Field offset: 0x14

		[Address(RVA = "0x19D8B30", Offset = "0x19D8B30", Length = "0x58")]
		[Token(Token = "0x600013A")]
		public override void Dispose() { }

		[Address(RVA = "0x19D3824", Offset = "0x19D3824", Length = "0x58")]
		[Token(Token = "0x6000139")]
		public virtual string ToString() { }

	}


	[Address(RVA = "0x19D25EC", Offset = "0x19D25EC", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x600004D")]
	public static IntPtr AllocObject(IntPtr clazz) { }

	[Address(RVA = "0x19D1ACC", Offset = "0x19D1ACC", Length = "0x28")]
	[ThreadSafe]
	[Token(Token = "0x600002E")]
	public static int AttachCurrentThread() { }

	[Address(RVA = "0x19D3FD0", Offset = "0x19D3FD0", Length = "0x80")]
	[Token(Token = "0x600006A")]
	public static bool CallBooleanMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D4050", Offset = "0x19D4050", Length = "0x9C")]
	[Token(Token = "0x600006B")]
	public static bool CallBooleanMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D40EC", Offset = "0x19D40EC", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x600006C")]
	public static bool CallBooleanMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args) { }

	[Address(RVA = "0x19D42A8", Offset = "0x19D42A8", Length = "0x4")]
	[Obsolete("AndroidJNI.CallByteMethod is obsolete. Use AndroidJNI.CallSByteMethod method instead")]
	[Token(Token = "0x6000070")]
	public static byte CallByteMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D4414", Offset = "0x19D4414", Length = "0x7C")]
	[Token(Token = "0x6000074")]
	public static char CallCharMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D4490", Offset = "0x19D4490", Length = "0x98")]
	[Token(Token = "0x6000075")]
	public static char CallCharMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D4528", Offset = "0x19D4528", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x6000076")]
	public static char CallCharMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args) { }

	[Address(RVA = "0x19D46E4", Offset = "0x19D46E4", Length = "0x7C")]
	[Token(Token = "0x600007A")]
	public static double CallDoubleMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D4760", Offset = "0x19D4760", Length = "0x98")]
	[Token(Token = "0x600007B")]
	public static double CallDoubleMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D47F8", Offset = "0x19D47F8", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x600007C")]
	public static double CallDoubleMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args) { }

	[Address(RVA = "0x19D45F8", Offset = "0x19D45F8", Length = "0x98")]
	[Token(Token = "0x6000078")]
	public static float CallFloatMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D457C", Offset = "0x19D457C", Length = "0x7C")]
	[Token(Token = "0x6000077")]
	public static float CallFloatMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D4690", Offset = "0x19D4690", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x6000079")]
	public static float CallFloatMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args) { }

	[Address(RVA = "0x19D3E68", Offset = "0x19D3E68", Length = "0x7C")]
	[Token(Token = "0x6000067")]
	public static int CallIntMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D3EE4", Offset = "0x19D3EE4", Length = "0x98")]
	[Token(Token = "0x6000068")]
	public static int CallIntMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D3F7C", Offset = "0x19D3F7C", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x6000069")]
	public static int CallIntMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args) { }

	[Address(RVA = "0x19D48C8", Offset = "0x19D48C8", Length = "0x98")]
	[Token(Token = "0x600007E")]
	public static long CallLongMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D484C", Offset = "0x19D484C", Length = "0x7C")]
	[Token(Token = "0x600007D")]
	public static long CallLongMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D4960", Offset = "0x19D4960", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x600007F")]
	public static long CallLongMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args) { }

	[Address(RVA = "0x19D3D00", Offset = "0x19D3D00", Length = "0x7C")]
	[Token(Token = "0x6000064")]
	public static IntPtr CallObjectMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D3D7C", Offset = "0x19D3D7C", Length = "0x98")]
	[Token(Token = "0x6000065")]
	public static IntPtr CallObjectMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D3E14", Offset = "0x19D3E14", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x6000066")]
	public static IntPtr CallObjectMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args) { }

	[Address(RVA = "0x19D4328", Offset = "0x19D4328", Length = "0x98")]
	[Token(Token = "0x6000072")]
	public static sbyte CallSByteMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D42AC", Offset = "0x19D42AC", Length = "0x7C")]
	[Token(Token = "0x6000071")]
	public static sbyte CallSByteMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D43C0", Offset = "0x19D43C0", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x6000073")]
	public static sbyte CallSByteMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args) { }

	[Address(RVA = "0x19D41BC", Offset = "0x19D41BC", Length = "0x98")]
	[Token(Token = "0x600006E")]
	public static short CallShortMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D4140", Offset = "0x19D4140", Length = "0x7C")]
	[Token(Token = "0x600006D")]
	public static short CallShortMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D4254", Offset = "0x19D4254", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x600006F")]
	public static short CallShortMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args) { }

	[Address(RVA = "0x19D5A08", Offset = "0x19D5A08", Length = "0x80")]
	[Token(Token = "0x60000A4")]
	public static bool CallStaticBooleanMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D5A88", Offset = "0x19D5A88", Length = "0x9C")]
	[Token(Token = "0x60000A5")]
	public static bool CallStaticBooleanMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D5B24", Offset = "0x19D5B24", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x60000A6")]
	public static bool CallStaticBooleanMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args) { }

	[Address(RVA = "0x19D5CE0", Offset = "0x19D5CE0", Length = "0x4")]
	[Obsolete("AndroidJNI.CallStaticByteMethod is obsolete. Use AndroidJNI.CallStaticSByteMethod method instead")]
	[Token(Token = "0x60000AA")]
	public static byte CallStaticByteMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D5E4C", Offset = "0x19D5E4C", Length = "0x7C")]
	[Token(Token = "0x60000AE")]
	public static char CallStaticCharMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D5EC8", Offset = "0x19D5EC8", Length = "0x98")]
	[Token(Token = "0x60000AF")]
	public static char CallStaticCharMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D5F60", Offset = "0x19D5F60", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x60000B0")]
	public static char CallStaticCharMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args) { }

	[Address(RVA = "0x19D6198", Offset = "0x19D6198", Length = "0x98")]
	[Token(Token = "0x60000B5")]
	public static double CallStaticDoubleMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D611C", Offset = "0x19D611C", Length = "0x7C")]
	[Token(Token = "0x60000B4")]
	public static double CallStaticDoubleMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D6230", Offset = "0x19D6230", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x60000B6")]
	public static double CallStaticDoubleMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args) { }

	[Address(RVA = "0x19D5FB4", Offset = "0x19D5FB4", Length = "0x7C")]
	[Token(Token = "0x60000B1")]
	public static float CallStaticFloatMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D6030", Offset = "0x19D6030", Length = "0x98")]
	[Token(Token = "0x60000B2")]
	public static float CallStaticFloatMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D60C8", Offset = "0x19D60C8", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x60000B3")]
	public static float CallStaticFloatMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args) { }

	[Address(RVA = "0x19D591C", Offset = "0x19D591C", Length = "0x98")]
	[Token(Token = "0x60000A2")]
	public static int CallStaticIntMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D58A0", Offset = "0x19D58A0", Length = "0x7C")]
	[Token(Token = "0x60000A1")]
	public static int CallStaticIntMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D59B4", Offset = "0x19D59B4", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x60000A3")]
	public static int CallStaticIntMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args) { }

	[Address(RVA = "0x19D6284", Offset = "0x19D6284", Length = "0x7C")]
	[Token(Token = "0x60000B7")]
	public static long CallStaticLongMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D6300", Offset = "0x19D6300", Length = "0x98")]
	[Token(Token = "0x60000B8")]
	public static long CallStaticLongMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D6398", Offset = "0x19D6398", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x60000B9")]
	public static long CallStaticLongMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args) { }

	[Address(RVA = "0x19D57B4", Offset = "0x19D57B4", Length = "0x98")]
	[Token(Token = "0x600009F")]
	public static IntPtr CallStaticObjectMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D5738", Offset = "0x19D5738", Length = "0x7C")]
	[Token(Token = "0x600009E")]
	public static IntPtr CallStaticObjectMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D584C", Offset = "0x19D584C", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x60000A0")]
	public static IntPtr CallStaticObjectMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args) { }

	[Address(RVA = "0x19D5CE4", Offset = "0x19D5CE4", Length = "0x7C")]
	[Token(Token = "0x60000AB")]
	public static sbyte CallStaticSByteMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D5D60", Offset = "0x19D5D60", Length = "0x98")]
	[Token(Token = "0x60000AC")]
	public static sbyte CallStaticSByteMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D5DF8", Offset = "0x19D5DF8", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x60000AD")]
	public static sbyte CallStaticSByteMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args) { }

	[Address(RVA = "0x19D5BF4", Offset = "0x19D5BF4", Length = "0x98")]
	[Token(Token = "0x60000A8")]
	public static short CallStaticShortMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D5B78", Offset = "0x19D5B78", Length = "0x7C")]
	[Token(Token = "0x60000A7")]
	public static short CallStaticShortMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D5C8C", Offset = "0x19D5C8C", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x60000A9")]
	public static short CallStaticShortMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args) { }

	[Address(RVA = "0x19D54FC", Offset = "0x19D54FC", Length = "0x74")]
	[Token(Token = "0x600009B")]
	public static string CallStaticStringMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D5480", Offset = "0x19D5480", Length = "0x7C")]
	[Token(Token = "0x600009A")]
	public static string CallStaticStringMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D5570", Offset = "0x19D5570", Length = "0xEC")]
	[Token(Token = "0x600009C")]
	public static string CallStaticStringMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args) { }

	[Address(RVA = "0x19D565C", Offset = "0x19D565C", Length = "0x80")]
	[ThreadSafe]
	[Token(Token = "0x600009D")]
	private static JStringBinding CallStaticStringMethodUnsafeInternal(IntPtr clazz, IntPtr methodID, jvalue* args) { }

	[Address(RVA = "0x19D56DC", Offset = "0x19D56DC", Length = "0x5C")]
	[Token(Token = "0x6000130")]
	private static void CallStaticStringMethodUnsafeInternal_Injected(IntPtr clazz, IntPtr methodID, jvalue* args, out JStringBinding ret) { }

	[Address(RVA = "0x19D63EC", Offset = "0x19D63EC", Length = "0x7C")]
	[Token(Token = "0x60000BA")]
	public static void CallStaticVoidMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D6468", Offset = "0x19D6468", Length = "0x98")]
	[Token(Token = "0x60000BB")]
	public static void CallStaticVoidMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D6500", Offset = "0x19D6500", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x60000BC")]
	public static void CallStaticVoidMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args) { }

	[Address(RVA = "0x19D3AC4", Offset = "0x19D3AC4", Length = "0x74")]
	[Token(Token = "0x6000061")]
	public static string CallStringMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D3A48", Offset = "0x19D3A48", Length = "0x7C")]
	[Token(Token = "0x6000060")]
	public static string CallStringMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D3B38", Offset = "0x19D3B38", Length = "0xEC")]
	[Token(Token = "0x6000062")]
	public static string CallStringMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args) { }

	[Address(RVA = "0x19D3C24", Offset = "0x19D3C24", Length = "0x80")]
	[ThreadSafe]
	[Token(Token = "0x6000063")]
	private static JStringBinding CallStringMethodUnsafeInternal(IntPtr obj, IntPtr methodID, jvalue* args) { }

	[Address(RVA = "0x19D3CA4", Offset = "0x19D3CA4", Length = "0x5C")]
	[Token(Token = "0x600012D")]
	private static void CallStringMethodUnsafeInternal_Injected(IntPtr obj, IntPtr methodID, jvalue* args, out JStringBinding ret) { }

	[Address(RVA = "0x19D4A30", Offset = "0x19D4A30", Length = "0x98")]
	[Token(Token = "0x6000081")]
	public static void CallVoidMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D49B4", Offset = "0x19D49B4", Length = "0x7C")]
	[Token(Token = "0x6000080")]
	public static void CallVoidMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D4AC8", Offset = "0x19D4AC8", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x6000082")]
	public static void CallVoidMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args) { }

	[Address(RVA = "0x19D2454", Offset = "0x19D2454", Length = "0x28")]
	[ThreadSafe]
	[Token(Token = "0x6000046")]
	internal static void CleanQueueGlobalRefs() { }

	[Address(RVA = "0x19D6EB8", Offset = "0x19D6EB8", Length = "0xD0")]
	[ThreadSafe]
	[Token(Token = "0x60000D4")]
	private static IntPtr ConvertToBooleanArray(Boolean[] array) { }

	[Address(RVA = "0x19D6F88", Offset = "0x19D6F88", Length = "0x3C")]
	[Token(Token = "0x6000133")]
	private static IntPtr ConvertToBooleanArray_Injected(ref ManagedSpanWrapper array) { }

	[Address(RVA = "0x19D23B4", Offset = "0x19D23B4", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x6000043")]
	public static void DeleteGlobalRef(IntPtr obj) { }

	[Address(RVA = "0x19D2530", Offset = "0x19D2530", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x600004A")]
	public static void DeleteLocalRef(IntPtr obj) { }

	[Address(RVA = "0x19D24B8", Offset = "0x19D24B8", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x6000048")]
	public static void DeleteWeakGlobalRef(IntPtr obj) { }

	[Address(RVA = "0x19D1AF4", Offset = "0x19D1AF4", Length = "0x28")]
	[ThreadSafe]
	[Token(Token = "0x600002F")]
	public static int DetachCurrentThread() { }

	[Address(RVA = "0x19D25B0", Offset = "0x19D25B0", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x600004C")]
	public static int EnsureLocalCapacity(int capacity) { }

	[Address(RVA = "0x19D2134", Offset = "0x19D2134", Length = "0x28")]
	[ThreadSafe]
	[Token(Token = "0x600003E")]
	public static void ExceptionClear() { }

	[Address(RVA = "0x19D210C", Offset = "0x19D210C", Length = "0x28")]
	[ThreadSafe]
	[Token(Token = "0x600003D")]
	public static void ExceptionDescribe() { }

	[Address(RVA = "0x19D20E4", Offset = "0x19D20E4", Length = "0x28")]
	[ThreadSafe]
	[Token(Token = "0x600003C")]
	public static IntPtr ExceptionOccurred() { }

	[Address(RVA = "0x19D215C", Offset = "0x19D215C", Length = "0x168")]
	[ThreadSafe]
	[Token(Token = "0x600003F")]
	public static void FatalError(string message) { }

	[Address(RVA = "0x19D22C4", Offset = "0x19D22C4", Length = "0x3C")]
	[Token(Token = "0x6000123")]
	private static void FatalError_Injected(ref ManagedSpanWrapper message) { }

	[Address(RVA = "0x19D1BA0", Offset = "0x19D1BA0", Length = "0x170")]
	[ThreadSafe]
	[Token(Token = "0x6000033")]
	public static IntPtr FindClass(string name) { }

	[Address(RVA = "0x19D1D10", Offset = "0x19D1D10", Length = "0x3C")]
	[Token(Token = "0x6000121")]
	private static IntPtr FindClass_Injected(ref ManagedSpanWrapper name) { }

	[Address(RVA = "0x19D75C4", Offset = "0x19D75C4", Length = "0x118")]
	[ThreadSafe]
	[Token(Token = "0x60000E8")]
	public static Boolean[] FromBooleanArray(IntPtr array) { }

	[Address(RVA = "0x19D76DC", Offset = "0x19D76DC", Length = "0x44")]
	[Token(Token = "0x6000135")]
	private static void FromBooleanArray_Injected(IntPtr array, out BlittableArrayWrapper ret) { }

	[Address(RVA = "0x19D7720", Offset = "0x19D7720", Length = "0x118")]
	[Obsolete("AndroidJNI.FromByteArray is obsolete. Use AndroidJNI.FromSByteArray method instead")]
	[ThreadSafe]
	[Token(Token = "0x60000E9")]
	public static Byte[] FromByteArray(IntPtr array) { }

	[Address(RVA = "0x19D7838", Offset = "0x19D7838", Length = "0x44")]
	[Token(Token = "0x6000136")]
	private static void FromByteArray_Injected(IntPtr array, out BlittableArrayWrapper ret) { }

	[Address(RVA = "0x19D78B8", Offset = "0x19D78B8", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x60000EB")]
	public static Char[] FromCharArray(IntPtr array) { }

	[Address(RVA = "0x19D79E4", Offset = "0x19D79E4", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x60000F0")]
	public static Double[] FromDoubleArray(IntPtr array) { }

	[Address(RVA = "0x19D79A8", Offset = "0x19D79A8", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x60000EF")]
	public static Single[] FromFloatArray(IntPtr array) { }

	[Address(RVA = "0x19D7930", Offset = "0x19D7930", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x60000ED")]
	public static Int32[] FromIntArray(IntPtr array) { }

	[Address(RVA = "0x19D796C", Offset = "0x19D796C", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x60000EE")]
	public static Int64[] FromLongArray(IntPtr array) { }

	[Address(RVA = "0x19D7A20", Offset = "0x19D7A20", Length = "0x118")]
	[ThreadSafe]
	[Token(Token = "0x60000F1")]
	public static IntPtr[] FromObjectArray(IntPtr array) { }

	[Address(RVA = "0x19D7B38", Offset = "0x19D7B38", Length = "0x44")]
	[Token(Token = "0x6000137")]
	private static void FromObjectArray_Injected(IntPtr array, out BlittableArrayWrapper ret) { }

	[Address(RVA = "0x19D1D88", Offset = "0x19D1D88", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x6000035")]
	public static IntPtr FromReflectedField(IntPtr refField) { }

	[Address(RVA = "0x19D1D4C", Offset = "0x19D1D4C", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x6000034")]
	public static IntPtr FromReflectedMethod(IntPtr refMethod) { }

	[Address(RVA = "0x19D787C", Offset = "0x19D787C", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x60000EA")]
	public static SByte[] FromSByteArray(IntPtr array) { }

	[Address(RVA = "0x19D78F4", Offset = "0x19D78F4", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x60000EC")]
	public static Int16[] FromShortArray(IntPtr array) { }

	[Address(RVA = "0x19D7B7C", Offset = "0x19D7B7C", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x60000F2")]
	public static int GetArrayLength(IntPtr array) { }

	[Address(RVA = "0x19D7E28", Offset = "0x19D7E28", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x60000FD")]
	public static bool GetBooleanArrayElement(IntPtr array, int index) { }

	[Address(RVA = "0x19D4D00", Offset = "0x19D4D00", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x6000086")]
	public static bool GetBooleanField(IntPtr obj, IntPtr fieldID) { }

	[Address(RVA = "0x19D7E6C", Offset = "0x19D7E6C", Length = "0x44")]
	[Obsolete("AndroidJNI.GetByteArrayElement is obsolete. Use AndroidJNI.GetSByteArrayElement method instead")]
	[Token(Token = "0x60000FE")]
	public static byte GetByteArrayElement(IntPtr array, int index) { }

	[Address(RVA = "0x19D4D44", Offset = "0x19D4D44", Length = "0x44")]
	[Obsolete("AndroidJNI.GetByteField is obsolete. Use AndroidJNI.GetSByteField method instead")]
	[Token(Token = "0x6000087")]
	public static byte GetByteField(IntPtr obj, IntPtr fieldID) { }

	[Address(RVA = "0x19D7EF4", Offset = "0x19D7EF4", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x6000100")]
	public static char GetCharArrayElement(IntPtr array, int index) { }

	[Address(RVA = "0x19D4DCC", Offset = "0x19D4DCC", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x6000089")]
	public static char GetCharField(IntPtr obj, IntPtr fieldID) { }

	[Address(RVA = "0xEF18B0", Offset = "0xEF18B0", Length = "0x10C")]
	[Token(Token = "0x6000118")]
	private static NativeArray<T> GetDirectBuffer(IntPtr buffer) { }

	[Address(RVA = "0x19D8564", Offset = "0x19D8564", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x6000116")]
	public static SByte* GetDirectBufferAddress(IntPtr buffer) { }

	[Address(RVA = "0x19D85A0", Offset = "0x19D85A0", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x6000117")]
	public static long GetDirectBufferCapacity(IntPtr buffer) { }

	[Address(RVA = "0x19D85DC", Offset = "0x19D85DC", Length = "0x48")]
	[Token(Token = "0x6000119")]
	public static NativeArray<Byte> GetDirectByteBuffer(IntPtr buffer) { }

	[Address(RVA = "0x19D8624", Offset = "0x19D8624", Length = "0x48")]
	[Token(Token = "0x600011A")]
	public static NativeArray<SByte> GetDirectSByteBuffer(IntPtr buffer) { }

	[Address(RVA = "0x19D8048", Offset = "0x19D8048", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x6000105")]
	public static double GetDoubleArrayElement(IntPtr array, int index) { }

	[Address(RVA = "0x19D4F20", Offset = "0x19D4F20", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x600008E")]
	public static double GetDoubleField(IntPtr obj, IntPtr fieldID) { }

	[Address(RVA = "0x19D2AAC", Offset = "0x19D2AAC", Length = "0x248")]
	[ThreadSafe]
	[Token(Token = "0x6000054")]
	public static IntPtr GetFieldID(IntPtr clazz, string name, string sig) { }

	[Address(RVA = "0x19D2CF4", Offset = "0x19D2CF4", Length = "0x54")]
	[Token(Token = "0x6000125")]
	private static IntPtr GetFieldID_Injected(IntPtr clazz, ref ManagedSpanWrapper name, ref ManagedSpanWrapper sig) { }

	[Address(RVA = "0x19D8004", Offset = "0x19D8004", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x6000104")]
	public static float GetFloatArrayElement(IntPtr array, int index) { }

	[Address(RVA = "0x19D4EDC", Offset = "0x19D4EDC", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x600008D")]
	public static float GetFloatField(IntPtr obj, IntPtr fieldID) { }

	[Address(RVA = "0x19D7F7C", Offset = "0x19D7F7C", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x6000102")]
	public static int GetIntArrayElement(IntPtr array, int index) { }

	[Address(RVA = "0x19D4E54", Offset = "0x19D4E54", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x600008B")]
	public static int GetIntField(IntPtr obj, IntPtr fieldID) { }

	[Address(RVA = "0x19D1AA4", Offset = "0x19D1AA4", Length = "0x28")]
	[StaticAccessor("jni", StaticAccessorType::DoubleColon (2))]
	[ThreadSafe]
	[Token(Token = "0x600002D")]
	public static IntPtr GetJavaVM() { }

	[Address(RVA = "0x19D7FC0", Offset = "0x19D7FC0", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x6000103")]
	public static long GetLongArrayElement(IntPtr array, int index) { }

	[Address(RVA = "0x19D4E98", Offset = "0x19D4E98", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x600008C")]
	public static long GetLongField(IntPtr obj, IntPtr fieldID) { }

	[Address(RVA = "0x19D2810", Offset = "0x19D2810", Length = "0x248")]
	[ThreadSafe]
	[Token(Token = "0x6000053")]
	public static IntPtr GetMethodID(IntPtr clazz, string name, string sig) { }

	[Address(RVA = "0x19D2A58", Offset = "0x19D2A58", Length = "0x54")]
	[Token(Token = "0x6000124")]
	private static IntPtr GetMethodID_Injected(IntPtr clazz, ref ManagedSpanWrapper name, ref ManagedSpanWrapper sig) { }

	[Address(RVA = "0x19D808C", Offset = "0x19D808C", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x6000106")]
	public static IntPtr GetObjectArrayElement(IntPtr array, int index) { }

	[Address(RVA = "0x19D2790", Offset = "0x19D2790", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x6000051")]
	public static IntPtr GetObjectClass(IntPtr obj) { }

	[Address(RVA = "0x19D4CBC", Offset = "0x19D4CBC", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x6000085")]
	public static IntPtr GetObjectField(IntPtr obj, IntPtr fieldID) { }

	[Address(RVA = "0x19D242C", Offset = "0x19D242C", Length = "0x28")]
	[ThreadSafe]
	[Token(Token = "0x6000045")]
	internal static uint GetQueueGlobalRefsCount() { }

	[Address(RVA = "0x19D7EB0", Offset = "0x19D7EB0", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x60000FF")]
	public static sbyte GetSByteArrayElement(IntPtr array, int index) { }

	[Address(RVA = "0x19D4D88", Offset = "0x19D4D88", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x6000088")]
	public static sbyte GetSByteField(IntPtr obj, IntPtr fieldID) { }

	[Address(RVA = "0x19D7F38", Offset = "0x19D7F38", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x6000101")]
	public static short GetShortArrayElement(IntPtr array, int index) { }

	[Address(RVA = "0x19D4E10", Offset = "0x19D4E10", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x600008A")]
	public static short GetShortField(IntPtr obj, IntPtr fieldID) { }

	[Address(RVA = "0x19D6738", Offset = "0x19D6738", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x60000C0")]
	public static bool GetStaticBooleanField(IntPtr clazz, IntPtr fieldID) { }

	[Address(RVA = "0x19D677C", Offset = "0x19D677C", Length = "0x44")]
	[Obsolete("AndroidJNI.GetStaticByteField is obsolete. Use AndroidJNI.GetStaticSByteField method instead")]
	[Token(Token = "0x60000C1")]
	public static byte GetStaticByteField(IntPtr clazz, IntPtr fieldID) { }

	[Address(RVA = "0x19D6804", Offset = "0x19D6804", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x60000C3")]
	public static char GetStaticCharField(IntPtr clazz, IntPtr fieldID) { }

	[Address(RVA = "0x19D6958", Offset = "0x19D6958", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x60000C8")]
	public static double GetStaticDoubleField(IntPtr clazz, IntPtr fieldID) { }

	[Address(RVA = "0x19D2FE4", Offset = "0x19D2FE4", Length = "0x248")]
	[ThreadSafe]
	[Token(Token = "0x6000056")]
	public static IntPtr GetStaticFieldID(IntPtr clazz, string name, string sig) { }

	[Address(RVA = "0x19D322C", Offset = "0x19D322C", Length = "0x54")]
	[Token(Token = "0x6000127")]
	private static IntPtr GetStaticFieldID_Injected(IntPtr clazz, ref ManagedSpanWrapper name, ref ManagedSpanWrapper sig) { }

	[Address(RVA = "0x19D6914", Offset = "0x19D6914", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x60000C7")]
	public static float GetStaticFloatField(IntPtr clazz, IntPtr fieldID) { }

	[Address(RVA = "0x19D688C", Offset = "0x19D688C", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x60000C5")]
	public static int GetStaticIntField(IntPtr clazz, IntPtr fieldID) { }

	[Address(RVA = "0x19D68D0", Offset = "0x19D68D0", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x60000C6")]
	public static long GetStaticLongField(IntPtr clazz, IntPtr fieldID) { }

	[Address(RVA = "0x19D2D48", Offset = "0x19D2D48", Length = "0x248")]
	[ThreadSafe]
	[Token(Token = "0x6000055")]
	public static IntPtr GetStaticMethodID(IntPtr clazz, string name, string sig) { }

	[Address(RVA = "0x19D2F90", Offset = "0x19D2F90", Length = "0x54")]
	[Token(Token = "0x6000126")]
	private static IntPtr GetStaticMethodID_Injected(IntPtr clazz, ref ManagedSpanWrapper name, ref ManagedSpanWrapper sig) { }

	[Address(RVA = "0x19D66F4", Offset = "0x19D66F4", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x60000BF")]
	public static IntPtr GetStaticObjectField(IntPtr clazz, IntPtr fieldID) { }

	[Address(RVA = "0x19D67C0", Offset = "0x19D67C0", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x60000C2")]
	public static sbyte GetStaticSByteField(IntPtr clazz, IntPtr fieldID) { }

	[Address(RVA = "0x19D6848", Offset = "0x19D6848", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x60000C4")]
	public static short GetStaticShortField(IntPtr clazz, IntPtr fieldID) { }

	[Address(RVA = "0x19D6554", Offset = "0x19D6554", Length = "0xDC")]
	[Token(Token = "0x60000BD")]
	public static string GetStaticStringField(IntPtr clazz, IntPtr fieldID) { }

	[Address(RVA = "0x19D6630", Offset = "0x19D6630", Length = "0x70")]
	[ThreadSafe]
	[Token(Token = "0x60000BE")]
	private static JStringBinding GetStaticStringFieldInternal(IntPtr clazz, IntPtr fieldID) { }

	[Address(RVA = "0x19D66A0", Offset = "0x19D66A0", Length = "0x54")]
	[Token(Token = "0x6000131")]
	private static void GetStaticStringFieldInternal_Injected(IntPtr clazz, IntPtr fieldID, out JStringBinding ret) { }

	[Address(RVA = "0x19D36E8", Offset = "0x19D36E8", Length = "0xD4")]
	[Token(Token = "0x600005B")]
	public static string GetStringChars(IntPtr str) { }

	[Address(RVA = "0x19D37BC", Offset = "0x19D37BC", Length = "0x68")]
	[ThreadSafe]
	[Token(Token = "0x600005C")]
	private static JStringBinding GetStringCharsInternal(IntPtr str) { }

	[Address(RVA = "0x19D387C", Offset = "0x19D387C", Length = "0x44")]
	[Token(Token = "0x600012B")]
	private static void GetStringCharsInternal_Injected(IntPtr str, out JStringBinding ret) { }

	[Address(RVA = "0x19D4B1C", Offset = "0x19D4B1C", Length = "0xDC")]
	[Token(Token = "0x6000083")]
	public static string GetStringField(IntPtr obj, IntPtr fieldID) { }

	[Address(RVA = "0x19D4BF8", Offset = "0x19D4BF8", Length = "0x70")]
	[ThreadSafe]
	[Token(Token = "0x6000084")]
	private static JStringBinding GetStringFieldInternal(IntPtr obj, IntPtr fieldID) { }

	[Address(RVA = "0x19D4C68", Offset = "0x19D4C68", Length = "0x54")]
	[Token(Token = "0x600012E")]
	private static void GetStringFieldInternal_Injected(IntPtr obj, IntPtr fieldID, out JStringBinding ret) { }

	[Address(RVA = "0x19D38C0", Offset = "0x19D38C0", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x600005D")]
	public static int GetStringLength(IntPtr str) { }

	[Address(RVA = "0x19D3938", Offset = "0x19D3938", Length = "0xCC")]
	[ThreadSafe]
	[Token(Token = "0x600005F")]
	public static string GetStringUTFChars(IntPtr str) { }

	[Address(RVA = "0x19D3A04", Offset = "0x19D3A04", Length = "0x44")]
	[Token(Token = "0x600012C")]
	private static void GetStringUTFChars_Injected(IntPtr str, out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x19D38FC", Offset = "0x19D38FC", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x600005E")]
	public static int GetStringUTFLength(IntPtr str) { }

	[Address(RVA = "0x19D1E6C", Offset = "0x19D1E6C", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x6000038")]
	public static IntPtr GetSuperclass(IntPtr clazz) { }

	[Address(RVA = "0x19D1B78", Offset = "0x19D1B78", Length = "0x28")]
	[ThreadSafe]
	[Token(Token = "0x6000032")]
	public static int GetVersion() { }

	[Address(RVA = "0x19D1B1C", Offset = "0x19D1B1C", Length = "0x20")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000030")]
	private static void InvokeAction(Action action) { }

	[Address(RVA = "0x19D1B3C", Offset = "0x19D1B3C", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x6000031")]
	public static void InvokeAttached(Action action) { }

	[Address(RVA = "0x19D1EA8", Offset = "0x19D1EA8", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x6000039")]
	public static bool IsAssignableFrom(IntPtr clazz1, IntPtr clazz2) { }

	[Address(RVA = "0x19D27CC", Offset = "0x19D27CC", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x6000052")]
	public static bool IsInstanceOf(IntPtr obj, IntPtr clazz) { }

	[Address(RVA = "0x19D256C", Offset = "0x19D256C", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x600004B")]
	public static bool IsSameObject(IntPtr obj1, IntPtr obj2) { }

	[Address(RVA = "0x19D7BB8", Offset = "0x19D7BB8", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x60000F3")]
	public static IntPtr NewBooleanArray(int size) { }

	[Address(RVA = "0x19D7BF4", Offset = "0x19D7BF4", Length = "0x3C")]
	[Obsolete("AndroidJNI.NewByteArray is obsolete. Use AndroidJNI.NewSByteArray method instead")]
	[Token(Token = "0x60000F4")]
	public static IntPtr NewByteArray(int size) { }

	[Address(RVA = "0x19D7C6C", Offset = "0x19D7C6C", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x60000F6")]
	public static IntPtr NewCharArray(int size) { }

	[Address(RVA = "0x19D850C", Offset = "0x19D850C", Length = "0x58")]
	[Token(Token = "0x6000114")]
	public static IntPtr NewDirectByteBuffer(NativeArray<SByte> buffer) { }

	[Address(RVA = "0x19D84B4", Offset = "0x19D84B4", Length = "0x58")]
	[Token(Token = "0x6000113")]
	public static IntPtr NewDirectByteBuffer(NativeArray<Byte> buffer) { }

	[Address(RVA = "0x19D8470", Offset = "0x19D8470", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x6000112")]
	public static IntPtr NewDirectByteBuffer(Byte* buffer, long capacity) { }

	[Address(RVA = "0xEF19BC", Offset = "0xEF19BC", Length = "0x70")]
	[Token(Token = "0x6000115")]
	private static IntPtr NewDirectByteBufferFromNativeArray(NativeArray<T> buffer) { }

	[Address(RVA = "0x19D7D98", Offset = "0x19D7D98", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x60000FB")]
	public static IntPtr NewDoubleArray(int size) { }

	[Address(RVA = "0x19D7D5C", Offset = "0x19D7D5C", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x60000FA")]
	public static IntPtr NewFloatArray(int size) { }

	[Address(RVA = "0x19D2378", Offset = "0x19D2378", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x6000042")]
	public static IntPtr NewGlobalRef(IntPtr obj) { }

	[Address(RVA = "0x19D7CE4", Offset = "0x19D7CE4", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x60000F8")]
	public static IntPtr NewIntArray(int size) { }

	[Address(RVA = "0x19D24F4", Offset = "0x19D24F4", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x6000049")]
	public static IntPtr NewLocalRef(IntPtr obj) { }

	[Address(RVA = "0x19D7D20", Offset = "0x19D7D20", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x60000F9")]
	public static IntPtr NewLongArray(int size) { }

	[Address(RVA = "0x19D2628", Offset = "0x19D2628", Length = "0x7C")]
	[Token(Token = "0x600004E")]
	public static IntPtr NewObject(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D26A4", Offset = "0x19D26A4", Length = "0x98")]
	[Token(Token = "0x600004F")]
	public static IntPtr NewObject(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D273C", Offset = "0x19D273C", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x6000050")]
	public static IntPtr NewObjectA(IntPtr clazz, IntPtr methodID, jvalue* args) { }

	[Address(RVA = "0x19D7DD4", Offset = "0x19D7DD4", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x60000FC")]
	public static IntPtr NewObjectArray(int size, IntPtr clazz, IntPtr obj) { }

	[Address(RVA = "0x19D7C30", Offset = "0x19D7C30", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x60000F5")]
	public static IntPtr NewSByteArray(int size) { }

	[Address(RVA = "0x19D7CA8", Offset = "0x19D7CA8", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x60000F7")]
	public static IntPtr NewShortArray(int size) { }

	[Address(RVA = "0x19D3280", Offset = "0x19D3280", Length = "0x4")]
	[Token(Token = "0x6000057")]
	public static IntPtr NewString(string chars) { }

	[Address(RVA = "0x19D3430", Offset = "0x19D3430", Length = "0xD0")]
	[ThreadSafe]
	[Token(Token = "0x6000059")]
	public static IntPtr NewString(Char[] chars) { }

	[Address(RVA = "0x19D3500", Offset = "0x19D3500", Length = "0x3C")]
	[Token(Token = "0x6000129")]
	private static IntPtr NewString_Injected(ref ManagedSpanWrapper chars) { }

	[Address(RVA = "0x19D3284", Offset = "0x19D3284", Length = "0x170")]
	[ThreadSafe]
	[Token(Token = "0x6000058")]
	private static IntPtr NewStringFromStr(string chars) { }

	[Address(RVA = "0x19D33F4", Offset = "0x19D33F4", Length = "0x3C")]
	[Token(Token = "0x6000128")]
	private static IntPtr NewStringFromStr_Injected(ref ManagedSpanWrapper chars) { }

	[Address(RVA = "0x19D353C", Offset = "0x19D353C", Length = "0x170")]
	[ThreadSafe]
	[Token(Token = "0x600005A")]
	public static IntPtr NewStringUTF(string bytes) { }

	[Address(RVA = "0x19D36AC", Offset = "0x19D36AC", Length = "0x3C")]
	[Token(Token = "0x600012A")]
	private static IntPtr NewStringUTF_Injected(ref ManagedSpanWrapper bytes) { }

	[Address(RVA = "0x19D247C", Offset = "0x19D247C", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x6000047")]
	public static IntPtr NewWeakGlobalRef(IntPtr obj) { }

	[Address(RVA = "0x19D233C", Offset = "0x19D233C", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x6000041")]
	public static IntPtr PopLocalFrame(IntPtr ptr) { }

	[Address(RVA = "0x19D2300", Offset = "0x19D2300", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x6000040")]
	public static int PushLocalFrame(int capacity) { }

	[Address(RVA = "0x19D23F0", Offset = "0x19D23F0", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x6000044")]
	internal static void QueueDeleteGlobalRef(IntPtr obj) { }

	[Address(RVA = "0x19D866C", Offset = "0x19D866C", Length = "0x134")]
	[Token(Token = "0x600011B")]
	public static int RegisterNatives(IntPtr clazz, JNINativeMethod[] methods) { }

	[Address(RVA = "0x19D87A0", Offset = "0x19D87A0", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x600011C")]
	private static IntPtr RegisterNativesAllocate(int length) { }

	[Address(RVA = "0x19D8A34", Offset = "0x19D8A34", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x600011E")]
	private static int RegisterNativesAndFree(IntPtr clazz, IntPtr natives, int n) { }

	[Address(RVA = "0x19D87DC", Offset = "0x19D87DC", Length = "0x258")]
	[ThreadSafe]
	[Token(Token = "0x600011D")]
	private static void RegisterNativesSet(IntPtr natives, int idx, string name, string signature, IntPtr fnPtr) { }

	[Address(RVA = "0x19D8A88", Offset = "0x19D8A88", Length = "0x6C")]
	[Token(Token = "0x6000138")]
	private static void RegisterNativesSet_Injected(IntPtr natives, int idx, ref ManagedSpanWrapper name, ref ManagedSpanWrapper signature, IntPtr fnPtr) { }

	[Address(RVA = "0x19D1A2C", Offset = "0x19D1A2C", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x600002C")]
	private static void ReleaseStringChars(JStringBinding str) { }

	[Address(RVA = "0x19D1A68", Offset = "0x19D1A68", Length = "0x3C")]
	[Token(Token = "0x6000120")]
	private static void ReleaseStringChars_Injected(in JStringBinding str) { }

	[Address(RVA = "0x19D80D0", Offset = "0x19D80D0", Length = "0x58")]
	[Obsolete("AndroidJNI.SetBooleanArrayElement(IntPtr, int, byte) is obsolete. Use AndroidJNI.SetBooleanArrayElement(IntPtr, int, bool) method instead")]
	[Token(Token = "0x6000107")]
	public static void SetBooleanArrayElement(IntPtr array, int index, byte val) { }

	[Address(RVA = "0x19D8128", Offset = "0x19D8128", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x6000108")]
	public static void SetBooleanArrayElement(IntPtr array, int index, bool val) { }

	[Address(RVA = "0x19D518C", Offset = "0x19D518C", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x6000091")]
	public static void SetBooleanField(IntPtr obj, IntPtr fieldID, bool val) { }

	[Address(RVA = "0x19D817C", Offset = "0x19D817C", Length = "0x54")]
	[Obsolete("AndroidJNI.SetByteArrayElement is obsolete. Use AndroidJNI.SetSByteArrayElement method instead")]
	[Token(Token = "0x6000109")]
	public static void SetByteArrayElement(IntPtr array, int index, sbyte val) { }

	[Address(RVA = "0x19D51E0", Offset = "0x19D51E0", Length = "0x54")]
	[Obsolete("AndroidJNI.SetByteField is obsolete. Use AndroidJNI.SetSByteField method instead")]
	[Token(Token = "0x6000092")]
	public static void SetByteField(IntPtr obj, IntPtr fieldID, byte val) { }

	[Address(RVA = "0x19D8224", Offset = "0x19D8224", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x600010B")]
	public static void SetCharArrayElement(IntPtr array, int index, char val) { }

	[Address(RVA = "0x19D5288", Offset = "0x19D5288", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x6000094")]
	public static void SetCharField(IntPtr obj, IntPtr fieldID, char val) { }

	[Address(RVA = "0x19D83C8", Offset = "0x19D83C8", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x6000110")]
	public static void SetDoubleArrayElement(IntPtr array, int index, double val) { }

	[Address(RVA = "0x19D542C", Offset = "0x19D542C", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x6000099")]
	public static void SetDoubleField(IntPtr obj, IntPtr fieldID, double val) { }

	[Address(RVA = "0x19D8374", Offset = "0x19D8374", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x600010F")]
	public static void SetFloatArrayElement(IntPtr array, int index, float val) { }

	[Address(RVA = "0x19D53D8", Offset = "0x19D53D8", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x6000098")]
	public static void SetFloatField(IntPtr obj, IntPtr fieldID, float val) { }

	[Address(RVA = "0x19D82CC", Offset = "0x19D82CC", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x600010D")]
	public static void SetIntArrayElement(IntPtr array, int index, int val) { }

	[Address(RVA = "0x19D5330", Offset = "0x19D5330", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x6000096")]
	public static void SetIntField(IntPtr obj, IntPtr fieldID, int val) { }

	[Address(RVA = "0x19D8320", Offset = "0x19D8320", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x600010E")]
	public static void SetLongArrayElement(IntPtr array, int index, long val) { }

	[Address(RVA = "0x19D5384", Offset = "0x19D5384", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x6000097")]
	public static void SetLongField(IntPtr obj, IntPtr fieldID, long val) { }

	[Address(RVA = "0x19D841C", Offset = "0x19D841C", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x6000111")]
	public static void SetObjectArrayElement(IntPtr array, int index, IntPtr obj) { }

	[Address(RVA = "0x19D5138", Offset = "0x19D5138", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x6000090")]
	public static void SetObjectField(IntPtr obj, IntPtr fieldID, IntPtr val) { }

	[Address(RVA = "0x19D81D0", Offset = "0x19D81D0", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x600010A")]
	public static void SetSByteArrayElement(IntPtr array, int index, sbyte val) { }

	[Address(RVA = "0x19D5234", Offset = "0x19D5234", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x6000093")]
	public static void SetSByteField(IntPtr obj, IntPtr fieldID, sbyte val) { }

	[Address(RVA = "0x19D8278", Offset = "0x19D8278", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x600010C")]
	public static void SetShortArrayElement(IntPtr array, int index, short val) { }

	[Address(RVA = "0x19D52DC", Offset = "0x19D52DC", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x6000095")]
	public static void SetShortField(IntPtr obj, IntPtr fieldID, short val) { }

	[Address(RVA = "0x19D6BC4", Offset = "0x19D6BC4", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x60000CB")]
	public static void SetStaticBooleanField(IntPtr clazz, IntPtr fieldID, bool val) { }

	[Address(RVA = "0x19D6C18", Offset = "0x19D6C18", Length = "0x54")]
	[Obsolete("AndroidJNI.SetStaticByteField is obsolete. Use AndroidJNI.SetStaticSByteField method instead")]
	[Token(Token = "0x60000CC")]
	public static void SetStaticByteField(IntPtr clazz, IntPtr fieldID, byte val) { }

	[Address(RVA = "0x19D6CC0", Offset = "0x19D6CC0", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x60000CE")]
	public static void SetStaticCharField(IntPtr clazz, IntPtr fieldID, char val) { }

	[Address(RVA = "0x19D6E64", Offset = "0x19D6E64", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x60000D3")]
	public static void SetStaticDoubleField(IntPtr clazz, IntPtr fieldID, double val) { }

	[Address(RVA = "0x19D6E10", Offset = "0x19D6E10", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x60000D2")]
	public static void SetStaticFloatField(IntPtr clazz, IntPtr fieldID, float val) { }

	[Address(RVA = "0x19D6D68", Offset = "0x19D6D68", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x60000D0")]
	public static void SetStaticIntField(IntPtr clazz, IntPtr fieldID, int val) { }

	[Address(RVA = "0x19D6DBC", Offset = "0x19D6DBC", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x60000D1")]
	public static void SetStaticLongField(IntPtr clazz, IntPtr fieldID, long val) { }

	[Address(RVA = "0x19D6B70", Offset = "0x19D6B70", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x60000CA")]
	public static void SetStaticObjectField(IntPtr clazz, IntPtr fieldID, IntPtr val) { }

	[Address(RVA = "0x19D6C6C", Offset = "0x19D6C6C", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x60000CD")]
	public static void SetStaticSByteField(IntPtr clazz, IntPtr fieldID, sbyte val) { }

	[Address(RVA = "0x19D6D14", Offset = "0x19D6D14", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x60000CF")]
	public static void SetStaticShortField(IntPtr clazz, IntPtr fieldID, short val) { }

	[Address(RVA = "0x19D699C", Offset = "0x19D699C", Length = "0x180")]
	[ThreadSafe]
	[Token(Token = "0x60000C9")]
	public static void SetStaticStringField(IntPtr clazz, IntPtr fieldID, string val) { }

	[Address(RVA = "0x19D6B1C", Offset = "0x19D6B1C", Length = "0x54")]
	[Token(Token = "0x6000132")]
	private static void SetStaticStringField_Injected(IntPtr clazz, IntPtr fieldID, ref ManagedSpanWrapper val) { }

	[Address(RVA = "0x19D4F64", Offset = "0x19D4F64", Length = "0x180")]
	[ThreadSafe]
	[Token(Token = "0x600008F")]
	public static void SetStringField(IntPtr obj, IntPtr fieldID, string val) { }

	[Address(RVA = "0x19D50E4", Offset = "0x19D50E4", Length = "0x54")]
	[Token(Token = "0x600012F")]
	private static void SetStringField_Injected(IntPtr obj, IntPtr fieldID, ref ManagedSpanWrapper val) { }

	[Address(RVA = "0x19D1EEC", Offset = "0x19D1EEC", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x600003A")]
	public static int Throw(IntPtr obj) { }

	[Address(RVA = "0x19D1F28", Offset = "0x19D1F28", Length = "0x178")]
	[ThreadSafe]
	[Token(Token = "0x600003B")]
	public static int ThrowNew(IntPtr clazz, string message) { }

	[Address(RVA = "0x19D20A0", Offset = "0x19D20A0", Length = "0x44")]
	[Token(Token = "0x6000122")]
	private static int ThrowNew_Injected(IntPtr clazz, ref ManagedSpanWrapper message) { }

	[Address(RVA = "0x19D6FC4", Offset = "0x19D6FC4", Length = "0xC")]
	[Token(Token = "0x60000D5")]
	public static IntPtr ToBooleanArray(Boolean[] array) { }

	[Address(RVA = "0x19D6FD0", Offset = "0x19D6FD0", Length = "0xD0")]
	[Obsolete("AndroidJNI.ToByteArray is obsolete. Use AndroidJNI.ToSByteArray method instead")]
	[ThreadSafe]
	[Token(Token = "0x60000D6")]
	public static IntPtr ToByteArray(Byte[] array) { }

	[Address(RVA = "0x19D70A0", Offset = "0x19D70A0", Length = "0x3C")]
	[Token(Token = "0x6000134")]
	private static IntPtr ToByteArray_Injected(ref ManagedSpanWrapper array) { }

	[Address(RVA = "0x19D71C8", Offset = "0x19D71C8", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x60000DA")]
	public static IntPtr ToCharArray(Char* array, int length) { }

	[Address(RVA = "0x19D7174", Offset = "0x19D7174", Length = "0x54")]
	[Token(Token = "0x60000D9")]
	public static IntPtr ToCharArray(Char[] array) { }

	[Address(RVA = "0x19D74C0", Offset = "0x19D74C0", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x60000E4")]
	public static IntPtr ToDoubleArray(Double* array, int length) { }

	[Address(RVA = "0x19D746C", Offset = "0x19D746C", Length = "0x54")]
	[Token(Token = "0x60000E3")]
	public static IntPtr ToDoubleArray(Double[] array) { }

	[Address(RVA = "0x19D73D4", Offset = "0x19D73D4", Length = "0x54")]
	[Token(Token = "0x60000E1")]
	public static IntPtr ToFloatArray(Single[] array) { }

	[Address(RVA = "0x19D7428", Offset = "0x19D7428", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x60000E2")]
	public static IntPtr ToFloatArray(Single* array, int length) { }

	[Address(RVA = "0x19D72A4", Offset = "0x19D72A4", Length = "0x54")]
	[Token(Token = "0x60000DD")]
	public static IntPtr ToIntArray(Int32[] array) { }

	[Address(RVA = "0x19D72F8", Offset = "0x19D72F8", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x60000DE")]
	public static IntPtr ToIntArray(Int32* array, int length) { }

	[Address(RVA = "0x19D733C", Offset = "0x19D733C", Length = "0x54")]
	[Token(Token = "0x60000DF")]
	public static IntPtr ToLongArray(Int64[] array) { }

	[Address(RVA = "0x19D7390", Offset = "0x19D7390", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x60000E0")]
	public static IntPtr ToLongArray(Int64* array, int length) { }

	[Address(RVA = "0x19D7504", Offset = "0x19D7504", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x60000E5")]
	public static IntPtr ToObjectArray(IntPtr* array, int length, IntPtr arrayClass) { }

	[Address(RVA = "0x19D75BC", Offset = "0x19D75BC", Length = "0x8")]
	[Token(Token = "0x60000E7")]
	public static IntPtr ToObjectArray(IntPtr[] array) { }

	[Address(RVA = "0x19D7558", Offset = "0x19D7558", Length = "0x64")]
	[Token(Token = "0x60000E6")]
	public static IntPtr ToObjectArray(IntPtr[] array, IntPtr arrayClass) { }

	[Address(RVA = "0x19D1E18", Offset = "0x19D1E18", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x6000037")]
	public static IntPtr ToReflectedField(IntPtr clazz, IntPtr fieldID, bool isStatic) { }

	[Address(RVA = "0x19D1DC4", Offset = "0x19D1DC4", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x6000036")]
	public static IntPtr ToReflectedMethod(IntPtr clazz, IntPtr methodID, bool isStatic) { }

	[Address(RVA = "0x19D7130", Offset = "0x19D7130", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x60000D8")]
	public static IntPtr ToSByteArray(SByte* array, int length) { }

	[Address(RVA = "0x19D70DC", Offset = "0x19D70DC", Length = "0x54")]
	[Token(Token = "0x60000D7")]
	public static IntPtr ToSByteArray(SByte[] array) { }

	[Address(RVA = "0x19D7260", Offset = "0x19D7260", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x60000DC")]
	public static IntPtr ToShortArray(Int16* array, int length) { }

	[Address(RVA = "0x19D720C", Offset = "0x19D720C", Length = "0x54")]
	[Token(Token = "0x60000DB")]
	public static IntPtr ToShortArray(Int16[] array) { }

	[Address(RVA = "0x19D8AF4", Offset = "0x19D8AF4", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x600011F")]
	public static int UnregisterNatives(IntPtr clazz) { }

}


namespace UnityEngine;

[Token(Token = "0x2000007")]
internal class AndroidJNISafe
{

	[Address(RVA = "0x19D19BC", Offset = "0x19D19BC", Length = "0x70")]
	[Token(Token = "0x6000189")]
	public static bool CallBooleanMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D18C0", Offset = "0x19D18C0", Length = "0x70")]
	[Token(Token = "0x6000183")]
	public static char CallCharMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D17BC", Offset = "0x19D17BC", Length = "0x7C")]
	[Token(Token = "0x6000184")]
	public static double CallDoubleMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D16B8", Offset = "0x19D16B8", Length = "0x7C")]
	[Token(Token = "0x6000185")]
	public static float CallFloatMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D14C8", Offset = "0x19D14C8", Length = "0x70")]
	[Token(Token = "0x600018A")]
	public static int CallIntMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D15C0", Offset = "0x19D15C0", Length = "0x70")]
	[Token(Token = "0x6000186")]
	public static long CallLongMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19DB3E0", Offset = "0x19DB3E0", Length = "0x70")]
	[Token(Token = "0x6000181")]
	public static IntPtr CallObjectMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19DB364", Offset = "0x19DB364", Length = "0x7C")]
	[Token(Token = "0x6000180")]
	public static IntPtr CallObjectMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D12D8", Offset = "0x19D12D8", Length = "0x70")]
	[Token(Token = "0x6000188")]
	public static sbyte CallSByteMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D13D0", Offset = "0x19D13D0", Length = "0x70")]
	[Token(Token = "0x6000187")]
	public static short CallShortMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19DA474", Offset = "0x19DA474", Length = "0x70")]
	[Token(Token = "0x6000169")]
	public static bool CallStaticBooleanMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19DA1BC", Offset = "0x19DA1BC", Length = "0x70")]
	[Token(Token = "0x6000163")]
	public static char CallStaticCharMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19DA22C", Offset = "0x19DA22C", Length = "0x7C")]
	[Token(Token = "0x6000164")]
	public static double CallStaticDoubleMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19DA2A8", Offset = "0x19DA2A8", Length = "0x7C")]
	[Token(Token = "0x6000165")]
	public static float CallStaticFloatMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19DA4E4", Offset = "0x19DA4E4", Length = "0x70")]
	[Token(Token = "0x600016A")]
	public static int CallStaticIntMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19DA324", Offset = "0x19DA324", Length = "0x70")]
	[Token(Token = "0x6000166")]
	public static long CallStaticLongMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19DA014", Offset = "0x19DA014", Length = "0x7C")]
	[Token(Token = "0x600015F")]
	public static IntPtr CallStaticObjectMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D0CBC", Offset = "0x19D0CBC", Length = "0x70")]
	[Token(Token = "0x6000160")]
	public static IntPtr CallStaticObjectMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19DA404", Offset = "0x19DA404", Length = "0x70")]
	[Token(Token = "0x6000168")]
	public static sbyte CallStaticSByteMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19DA394", Offset = "0x19DA394", Length = "0x70")]
	[Token(Token = "0x6000167")]
	public static short CallStaticShortMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19DA10C", Offset = "0x19DA10C", Length = "0xB0")]
	[Token(Token = "0x6000162")]
	public static string CallStaticStringMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19DA090", Offset = "0x19DA090", Length = "0x7C")]
	[Token(Token = "0x6000161")]
	public static string CallStaticStringMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	[Address(RVA = "0x19D9FA4", Offset = "0x19D9FA4", Length = "0x70")]
	[Token(Token = "0x600015E")]
	public static void CallStaticVoidMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19DB450", Offset = "0x19DB450", Length = "0xB0")]
	[Token(Token = "0x6000182")]
	public static string CallStringMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19DB2F4", Offset = "0x19DB2F4", Length = "0x70")]
	[Token(Token = "0x600017F")]
	public static void CallVoidMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D8B88", Offset = "0x19D8B88", Length = "0x21C")]
	[Token(Token = "0x600013B")]
	public static void CheckException() { }

	[Address(RVA = "0x19D8EA0", Offset = "0x19D8EA0", Length = "0x44")]
	[Token(Token = "0x600013E")]
	public static void DeleteLocalRef(IntPtr localref) { }

	[Address(RVA = "0x19D8E5C", Offset = "0x19D8E5C", Length = "0x44")]
	[Token(Token = "0x600013D")]
	public static void DeleteWeakGlobalRef(IntPtr globalref) { }

	[Address(RVA = "0x19D0BDC", Offset = "0x19D0BDC", Length = "0x70")]
	[Token(Token = "0x6000147")]
	public static IntPtr FindClass(string name) { }

	[Address(RVA = "0x19DB930", Offset = "0x19DB930", Length = "0x70")]
	[Token(Token = "0x6000192")]
	public static Boolean[] FromBooleanArray(IntPtr array) { }

	[Address(RVA = "0x19DB820", Offset = "0x19DB820", Length = "0x70")]
	[Token(Token = "0x6000190")]
	public static Byte[] FromByteArray(IntPtr array) { }

	[Address(RVA = "0x19DB500", Offset = "0x19DB500", Length = "0xA0")]
	[Token(Token = "0x600018B")]
	public static Char[] FromCharArray(IntPtr array) { }

	[Address(RVA = "0x19DB5A0", Offset = "0x19DB5A0", Length = "0xA0")]
	[Token(Token = "0x600018C")]
	public static Double[] FromDoubleArray(IntPtr array) { }

	[Address(RVA = "0x19DB640", Offset = "0x19DB640", Length = "0xA0")]
	[Token(Token = "0x600018D")]
	public static Single[] FromFloatArray(IntPtr array) { }

	[Address(RVA = "0x19DB9A0", Offset = "0x19DB9A0", Length = "0xA0")]
	[Token(Token = "0x6000193")]
	public static Int32[] FromIntArray(IntPtr array) { }

	[Address(RVA = "0x19DB6E0", Offset = "0x19DB6E0", Length = "0xA0")]
	[Token(Token = "0x600018E")]
	public static Int64[] FromLongArray(IntPtr array) { }

	[Address(RVA = "0x19D90A4", Offset = "0x19D90A4", Length = "0xA0")]
	[Token(Token = "0x6000146")]
	public static IntPtr FromReflectedMethod(IntPtr refMethod) { }

	[Address(RVA = "0x19DB890", Offset = "0x19DB890", Length = "0xA0")]
	[Token(Token = "0x6000191")]
	public static SByte[] FromSByteArray(IntPtr array) { }

	[Address(RVA = "0x19DB780", Offset = "0x19DB780", Length = "0xA0")]
	[Token(Token = "0x600018F")]
	public static Int16[] FromShortArray(IntPtr array) { }

	[Address(RVA = "0x19DBF54", Offset = "0x19DBF54", Length = "0xA0")]
	[Token(Token = "0x600019F")]
	public static int GetArrayLength(IntPtr array) { }

	[Address(RVA = "0x19DB1A4", Offset = "0x19DB1A4", Length = "0xA8")]
	[Token(Token = "0x600017D")]
	public static bool GetBooleanField(IntPtr obj, IntPtr fieldID) { }

	[Address(RVA = "0x19DAD9C", Offset = "0x19DAD9C", Length = "0xA8")]
	[Token(Token = "0x6000177")]
	public static char GetCharField(IntPtr obj, IntPtr fieldID) { }

	[Address(RVA = "0x19DAE44", Offset = "0x19DAE44", Length = "0xB4")]
	[Token(Token = "0x6000178")]
	public static double GetDoubleField(IntPtr obj, IntPtr fieldID) { }

	[Address(RVA = "0x19D8FC4", Offset = "0x19D8FC4", Length = "0x70")]
	[Token(Token = "0x6000144")]
	public static IntPtr GetFieldID(IntPtr clazz, string name, string sig) { }

	[Address(RVA = "0x19DAEF8", Offset = "0x19DAEF8", Length = "0xB4")]
	[Token(Token = "0x6000179")]
	public static float GetFloatField(IntPtr obj, IntPtr fieldID) { }

	[Address(RVA = "0x19DB24C", Offset = "0x19DB24C", Length = "0xA8")]
	[Token(Token = "0x600017E")]
	public static int GetIntField(IntPtr obj, IntPtr fieldID) { }

	[Address(RVA = "0x19DAFAC", Offset = "0x19DAFAC", Length = "0xA8")]
	[Token(Token = "0x600017A")]
	public static long GetLongField(IntPtr obj, IntPtr fieldID) { }

	[Address(RVA = "0x19D11E0", Offset = "0x19D11E0", Length = "0x70")]
	[Token(Token = "0x6000143")]
	public static IntPtr GetMethodID(IntPtr obj, string name, string sig) { }

	[Address(RVA = "0x19DBEAC", Offset = "0x19DBEAC", Length = "0xA8")]
	[Token(Token = "0x600019E")]
	public static IntPtr GetObjectArrayElement(IntPtr array, int index) { }

	[Address(RVA = "0x19D1140", Offset = "0x19D1140", Length = "0xA0")]
	[Token(Token = "0x6000141")]
	public static IntPtr GetObjectClass(IntPtr ptr) { }

	[Address(RVA = "0x19DAC84", Offset = "0x19DAC84", Length = "0xA8")]
	[Token(Token = "0x6000175")]
	public static IntPtr GetObjectField(IntPtr obj, IntPtr fieldID) { }

	[Address(RVA = "0x19DB0FC", Offset = "0x19DB0FC", Length = "0xA8")]
	[Token(Token = "0x600017C")]
	public static sbyte GetSByteField(IntPtr obj, IntPtr fieldID) { }

	[Address(RVA = "0x19DB054", Offset = "0x19DB054", Length = "0xA8")]
	[Token(Token = "0x600017B")]
	public static short GetShortField(IntPtr obj, IntPtr fieldID) { }

	[Address(RVA = "0x19D9E54", Offset = "0x19D9E54", Length = "0xA8")]
	[Token(Token = "0x600015C")]
	public static bool GetStaticBooleanField(IntPtr clazz, IntPtr fieldID) { }

	[Address(RVA = "0x19D9A4C", Offset = "0x19D9A4C", Length = "0xA8")]
	[Token(Token = "0x6000156")]
	public static char GetStaticCharField(IntPtr clazz, IntPtr fieldID) { }

	[Address(RVA = "0x19D9AF4", Offset = "0x19D9AF4", Length = "0xB4")]
	[Token(Token = "0x6000157")]
	public static double GetStaticDoubleField(IntPtr clazz, IntPtr fieldID) { }

	[Address(RVA = "0x19D9034", Offset = "0x19D9034", Length = "0x70")]
	[Token(Token = "0x6000145")]
	public static IntPtr GetStaticFieldID(IntPtr clazz, string name, string sig) { }

	[Address(RVA = "0x19D9BA8", Offset = "0x19D9BA8", Length = "0xB4")]
	[Token(Token = "0x6000158")]
	public static float GetStaticFloatField(IntPtr clazz, IntPtr fieldID) { }

	[Address(RVA = "0x19D9EFC", Offset = "0x19D9EFC", Length = "0xA8")]
	[Token(Token = "0x600015D")]
	public static int GetStaticIntField(IntPtr clazz, IntPtr fieldID) { }

	[Address(RVA = "0x19D9C5C", Offset = "0x19D9C5C", Length = "0xA8")]
	[Token(Token = "0x6000159")]
	public static long GetStaticLongField(IntPtr clazz, IntPtr fieldID) { }

	[Address(RVA = "0x19D0C4C", Offset = "0x19D0C4C", Length = "0x70")]
	[Token(Token = "0x6000142")]
	public static IntPtr GetStaticMethodID(IntPtr clazz, string name, string sig) { }

	[Address(RVA = "0x19D9934", Offset = "0x19D9934", Length = "0xA8")]
	[Token(Token = "0x6000154")]
	public static IntPtr GetStaticObjectField(IntPtr clazz, IntPtr fieldID) { }

	[Address(RVA = "0x19D9DAC", Offset = "0x19D9DAC", Length = "0xA8")]
	[Token(Token = "0x600015B")]
	public static sbyte GetStaticSByteField(IntPtr clazz, IntPtr fieldID) { }

	[Address(RVA = "0x19D9D04", Offset = "0x19D9D04", Length = "0xA8")]
	[Token(Token = "0x600015A")]
	public static short GetStaticShortField(IntPtr clazz, IntPtr fieldID) { }

	[Address(RVA = "0x19D99DC", Offset = "0x19D99DC", Length = "0x70")]
	[Token(Token = "0x6000155")]
	public static string GetStaticStringField(IntPtr clazz, IntPtr fieldID) { }

	[Address(RVA = "0x19D8F54", Offset = "0x19D8F54", Length = "0x70")]
	[Token(Token = "0x6000140")]
	public static string GetStringChars(IntPtr str) { }

	[Address(RVA = "0x19DAD2C", Offset = "0x19DAD2C", Length = "0x70")]
	[Token(Token = "0x6000176")]
	public static string GetStringField(IntPtr obj, IntPtr fieldID) { }

	[Address(RVA = "0x19D9194", Offset = "0x19D9194", Length = "0x70")]
	[Token(Token = "0x6000149")]
	public static IntPtr NewObject(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[Address(RVA = "0x19D8EE4", Offset = "0x19D8EE4", Length = "0x70")]
	[Token(Token = "0x600013F")]
	public static IntPtr NewString(string chars) { }

	[Address(RVA = "0x19D9144", Offset = "0x19D9144", Length = "0x50")]
	[Token(Token = "0x6000148")]
	public static void PushLocalFrame(int capacity) { }

	[Address(RVA = "0x19D8E18", Offset = "0x19D8E18", Length = "0x44")]
	[Token(Token = "0x600013C")]
	public static void QueueDeleteGlobalRef(IntPtr globalref) { }

	[Address(RVA = "0x19DAB04", Offset = "0x19DAB04", Length = "0xC0")]
	[Token(Token = "0x6000173")]
	public static void SetBooleanField(IntPtr obj, IntPtr fieldID, bool val) { }

	[Address(RVA = "0x19DA684", Offset = "0x19DA684", Length = "0xC0")]
	[Token(Token = "0x600016D")]
	public static void SetCharField(IntPtr obj, IntPtr fieldID, char val) { }

	[Address(RVA = "0x19DA744", Offset = "0x19DA744", Length = "0xC0")]
	[Token(Token = "0x600016E")]
	public static void SetDoubleField(IntPtr obj, IntPtr fieldID, double val) { }

	[Address(RVA = "0x19DA804", Offset = "0x19DA804", Length = "0xC0")]
	[Token(Token = "0x600016F")]
	public static void SetFloatField(IntPtr obj, IntPtr fieldID, float val) { }

	[Address(RVA = "0x19DABC4", Offset = "0x19DABC4", Length = "0xC0")]
	[Token(Token = "0x6000174")]
	public static void SetIntField(IntPtr obj, IntPtr fieldID, int val) { }

	[Address(RVA = "0x19DA8C4", Offset = "0x19DA8C4", Length = "0xC0")]
	[Token(Token = "0x6000170")]
	public static void SetLongField(IntPtr obj, IntPtr fieldID, long val) { }

	[Address(RVA = "0x19DA554", Offset = "0x19DA554", Length = "0xC0")]
	[Token(Token = "0x600016B")]
	public static void SetObjectField(IntPtr obj, IntPtr fieldID, IntPtr val) { }

	[Address(RVA = "0x19DAA44", Offset = "0x19DAA44", Length = "0xC0")]
	[Token(Token = "0x6000172")]
	public static void SetSByteField(IntPtr obj, IntPtr fieldID, sbyte val) { }

	[Address(RVA = "0x19DA984", Offset = "0x19DA984", Length = "0xC0")]
	[Token(Token = "0x6000171")]
	public static void SetShortField(IntPtr obj, IntPtr fieldID, short val) { }

	[Address(RVA = "0x19D97B4", Offset = "0x19D97B4", Length = "0xC0")]
	[Token(Token = "0x6000152")]
	public static void SetStaticBooleanField(IntPtr clazz, IntPtr fieldID, bool val) { }

	[Address(RVA = "0x19D9334", Offset = "0x19D9334", Length = "0xC0")]
	[Token(Token = "0x600014C")]
	public static void SetStaticCharField(IntPtr clazz, IntPtr fieldID, char val) { }

	[Address(RVA = "0x19D93F4", Offset = "0x19D93F4", Length = "0xC0")]
	[Token(Token = "0x600014D")]
	public static void SetStaticDoubleField(IntPtr clazz, IntPtr fieldID, double val) { }

	[Address(RVA = "0x19D94B4", Offset = "0x19D94B4", Length = "0xC0")]
	[Token(Token = "0x600014E")]
	public static void SetStaticFloatField(IntPtr clazz, IntPtr fieldID, float val) { }

	[Address(RVA = "0x19D9874", Offset = "0x19D9874", Length = "0xC0")]
	[Token(Token = "0x6000153")]
	public static void SetStaticIntField(IntPtr clazz, IntPtr fieldID, int val) { }

	[Address(RVA = "0x19D9574", Offset = "0x19D9574", Length = "0xC0")]
	[Token(Token = "0x600014F")]
	public static void SetStaticLongField(IntPtr clazz, IntPtr fieldID, long val) { }

	[Address(RVA = "0x19D9204", Offset = "0x19D9204", Length = "0xC0")]
	[Token(Token = "0x600014A")]
	public static void SetStaticObjectField(IntPtr clazz, IntPtr fieldID, IntPtr val) { }

	[Address(RVA = "0x19D96F4", Offset = "0x19D96F4", Length = "0xC0")]
	[Token(Token = "0x6000151")]
	public static void SetStaticSByteField(IntPtr clazz, IntPtr fieldID, sbyte val) { }

	[Address(RVA = "0x19D9634", Offset = "0x19D9634", Length = "0xC0")]
	[Token(Token = "0x6000150")]
	public static void SetStaticShortField(IntPtr clazz, IntPtr fieldID, short val) { }

	[Address(RVA = "0x19D92C4", Offset = "0x19D92C4", Length = "0x70")]
	[Token(Token = "0x600014B")]
	public static void SetStaticStringField(IntPtr clazz, IntPtr fieldID, string val) { }

	[Address(RVA = "0x19DA614", Offset = "0x19DA614", Length = "0x70")]
	[Token(Token = "0x600016C")]
	public static void SetStringField(IntPtr obj, IntPtr fieldID, string val) { }

	[Address(RVA = "0x19DBDC0", Offset = "0x19DBDC0", Length = "0x7C")]
	[Token(Token = "0x600019C")]
	public static IntPtr ToBooleanArray(Boolean[] array) { }

	[Address(RVA = "0x19DBCE0", Offset = "0x19DBCE0", Length = "0x70")]
	[Token(Token = "0x600019A")]
	public static IntPtr ToByteArray(Byte[] array) { }

	[Address(RVA = "0x19DBAB0", Offset = "0x19DBAB0", Length = "0x70")]
	[Token(Token = "0x6000195")]
	public static IntPtr ToCharArray(Char[] array) { }

	[Address(RVA = "0x19DBB20", Offset = "0x19DBB20", Length = "0x70")]
	[Token(Token = "0x6000196")]
	public static IntPtr ToDoubleArray(Double[] array) { }

	[Address(RVA = "0x19DBB90", Offset = "0x19DBB90", Length = "0x70")]
	[Token(Token = "0x6000197")]
	public static IntPtr ToFloatArray(Single[] array) { }

	[Address(RVA = "0x19DBE3C", Offset = "0x19DBE3C", Length = "0x70")]
	[Token(Token = "0x600019D")]
	public static IntPtr ToIntArray(Int32[] array) { }

	[Address(RVA = "0x19DBC00", Offset = "0x19DBC00", Length = "0x70")]
	[Token(Token = "0x6000198")]
	public static IntPtr ToLongArray(Int64[] array) { }

	[Address(RVA = "0x19DBA40", Offset = "0x19DBA40", Length = "0x70")]
	[Token(Token = "0x6000194")]
	public static IntPtr ToObjectArray(IntPtr[] array, IntPtr type) { }

	[Address(RVA = "0x19DBD50", Offset = "0x19DBD50", Length = "0x70")]
	[Token(Token = "0x600019B")]
	public static IntPtr ToSByteArray(SByte[] array) { }

	[Address(RVA = "0x19DBC70", Offset = "0x19DBC70", Length = "0x70")]
	[Token(Token = "0x6000199")]
	public static IntPtr ToShortArray(Int16[] array) { }

}


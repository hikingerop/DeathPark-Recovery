namespace System.Runtime.InteropServices;

[Token(Token = "0x2000432")]
public static class Marshal
{
	[CompilerGenerated]
	[Token(Token = "0x2000435")]
	private sealed class <>c
	{
		[Token(Token = "0x400118B")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400118C")]
		public static Func<Dictionary`2<ValueTuple`2<Type, String>, ICustomMarshaler>> <>9__201_0; //Field offset: 0x8

		[Address(RVA = "0x11D9FD0", Offset = "0x11D9FD0", Length = "0x5C")]
		[Token(Token = "0x6001FE7")]
		private static <>c() { }

		[Address(RVA = "0x11DA02C", Offset = "0x11DA02C", Length = "0x8")]
		[Token(Token = "0x6001FE8")]
		public <>c() { }

		[Address(RVA = "0x11DA034", Offset = "0x11DA034", Length = "0x9C")]
		[Token(Token = "0x6001FE9")]
		internal Dictionary<ValueTuple`2<Type, String>, ICustomMarshaler> <GetCustomMarshalerInstance>b__201_0() { }

	}

	[Token(Token = "0x2000434")]
	public class MarshalerInstanceKeyComparer : IEqualityComparer<ValueTuple`2<Type, String>>
	{

		[Address(RVA = "0x11D9FC8", Offset = "0x11D9FC8", Length = "0x8")]
		[Token(Token = "0x6001FE6")]
		public MarshalerInstanceKeyComparer() { }

		[Address(RVA = "0x11D9F00", Offset = "0x11D9F00", Length = "0x74")]
		[Token(Token = "0x6001FE4")]
		public override bool Equals(ValueTuple<Type, String> lhs, ValueTuple<Type, String> rhs) { }

		[Address(RVA = "0x11D9F74", Offset = "0x11D9F74", Length = "0x54")]
		[Token(Token = "0x6001FE5")]
		public override int GetHashCode(ValueTuple<Type, String> key) { }

	}

	[Token(Token = "0x2000433")]
	public sealed class SecureStringAllocator : MulticastDelegate
	{

		[Address(RVA = "0x11D9214", Offset = "0x11D9214", Length = "0x8C")]
		[Token(Token = "0x6001FE2")]
		public SecureStringAllocator(object object, IntPtr method) { }

		[Address(RVA = "0x11D9EEC", Offset = "0x11D9EEC", Length = "0x14")]
		[Token(Token = "0x6001FE3")]
		public override IntPtr Invoke(int len) { }

	}

	[Token(Token = "0x4001187")]
	public static readonly int SystemMaxDBCSCharSize; //Field offset: 0x0
	[Token(Token = "0x4001188")]
	public static readonly int SystemDefaultCharSize; //Field offset: 0x4
	[Token(Token = "0x4001189")]
	internal static Dictionary<ValueTuple`2<Type, String>, ICustomMarshaler> MarshalerInstanceCache; //Field offset: 0x8
	[Token(Token = "0x400118A")]
	internal static readonly object MarshalerInstanceCacheLock; //Field offset: 0x10

	[Address(RVA = "0x11D9E4C", Offset = "0x11D9E4C", Length = "0xA0")]
	[Token(Token = "0x6001FE1")]
	private static Marshal() { }

	[Address(RVA = "0x11D8598", Offset = "0x11D8598", Length = "0x4")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	[Token(Token = "0x6001FB4")]
	public static IntPtr AllocHGlobal(IntPtr cb) { }

	[Address(RVA = "0x11D859C", Offset = "0x11D859C", Length = "0x68")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	[Token(Token = "0x6001FB5")]
	public static IntPtr AllocHGlobal(int cb) { }

	[Address(RVA = "0x11D8A7C", Offset = "0x11D8A7C", Length = "0x9C")]
	[Token(Token = "0x6001FC0")]
	private static void ClearAnsi(IntPtr ptr) { }

	[Address(RVA = "0x11D8B58", Offset = "0x11D8B58", Length = "0x90")]
	[Token(Token = "0x6001FC1")]
	private static void ClearUnicode(IntPtr ptr) { }

	[Address(RVA = "0x11D8720", Offset = "0x11D8720", Length = "0xF0")]
	[Token(Token = "0x6001FB9")]
	public static void Copy(Byte[] source, int startIndex, IntPtr destination, int length) { }

	[Address(RVA = "0x11D8894", Offset = "0x11D8894", Length = "0xF0")]
	[Token(Token = "0x6001FBC")]
	public static void Copy(IntPtr source, Byte[] destination, int startIndex, int length) { }

	[Address(RVA = "0x11D8984", Offset = "0x11D8984", Length = "0xF0")]
	[Token(Token = "0x6001FBD")]
	public static void Copy(IntPtr source, Char[] destination, int startIndex, int length) { }

	[Address(RVA = "0x11D8810", Offset = "0x11D8810", Length = "0x80")]
	[Token(Token = "0x6001FBA")]
	internal static void copy_from_unmanaged(IntPtr source, int startIndex, Array destination, int length) { }

	[Address(RVA = "0x11D8890", Offset = "0x11D8890", Length = "0x4")]
	[Token(Token = "0x6001FBB")]
	private static void copy_from_unmanaged_fixed(IntPtr source, int startIndex, Array destination, int length, Void* fixed_destination_element) { }

	[Address(RVA = "0x11D863C", Offset = "0x11D863C", Length = "0xE4")]
	[Token(Token = "0x6001FB8")]
	internal static void copy_to_unmanaged(Byte[] source, int startIndex, IntPtr destination, int length) { }

	[Address(RVA = "0x11D8604", Offset = "0x11D8604", Length = "0x4")]
	[Token(Token = "0x6001FB6")]
	private static void copy_to_unmanaged_fixed(Array source, int startIndex, IntPtr destination, int length, Void* fixed_source_element) { }

	[Address(RVA = "0x11D8A74", Offset = "0x11D8A74", Length = "0x4")]
	[Token(Token = "0x6001FBE")]
	public static void FreeBSTR(IntPtr ptr) { }

	[Address(RVA = "0x11D8A78", Offset = "0x11D8A78", Length = "0x4")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6001FBF")]
	public static void FreeHGlobal(IntPtr hglobal) { }

	[Address(RVA = "0x11D94CC", Offset = "0x11D94CC", Length = "0x850")]
	[Token(Token = "0x6001FE0")]
	internal static ICustomMarshaler GetCustomMarshalerInstance(Type type, string cookie) { }

	[Address(RVA = "0x11D92AC", Offset = "0x11D92AC", Length = "0x21C")]
	[Token(Token = "0x6001FDC")]
	public static Delegate GetDelegateForFunctionPointer(IntPtr ptr, Type t) { }

	[Address(RVA = "0xF3C8C0", Offset = "0xF3C8C0", Length = "0x13C")]
	[Token(Token = "0x6001FDD")]
	public static TDelegate GetDelegateForFunctionPointer(IntPtr ptr) { }

	[Address(RVA = "0x11D92A8", Offset = "0x11D92A8", Length = "0x4")]
	[Token(Token = "0x6001FDB")]
	private static Delegate GetDelegateForFunctionPointerInternal(IntPtr ptr, Type t) { }

	[Address(RVA = "0xF3C9FC", Offset = "0xF3C9FC", Length = "0x1DC")]
	[Token(Token = "0x6001FDF")]
	public static IntPtr GetFunctionPointerForDelegate(TDelegate d) { }

	[Address(RVA = "0x11D94C8", Offset = "0x11D94C8", Length = "0x4")]
	[Token(Token = "0x6001FDE")]
	private static IntPtr GetFunctionPointerForDelegateInternal(Delegate d) { }

	[Address(RVA = "0x11D8D2C", Offset = "0x11D8D2C", Length = "0xC")]
	[Token(Token = "0x6001FC4")]
	public static int GetHRForException(Exception e) { }

	[Address(RVA = "0x11D8D40", Offset = "0x11D8D40", Length = "0x4")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6001FC6")]
	public static int GetLastWin32Error() { }

	[Address(RVA = "0x11D8D38", Offset = "0x11D8D38", Length = "0x8")]
	[Token(Token = "0x6001FC5")]
	public static bool IsComObject(object o) { }

	[Address(RVA = "0x11D8D44", Offset = "0x11D8D44", Length = "0x4")]
	[Token(Token = "0x6001FC7")]
	public static string PtrToStringAnsi(IntPtr ptr) { }

	[Address(RVA = "0x11D8D48", Offset = "0x11D8D48", Length = "0x8C")]
	[Token(Token = "0x6001FC8")]
	public static string PtrToStringAuto(IntPtr ptr) { }

	[Address(RVA = "0x11D8DD4", Offset = "0x11D8DD4", Length = "0x4")]
	[Token(Token = "0x6001FC9")]
	public static string PtrToStringUni(IntPtr ptr) { }

	[Address(RVA = "0xF3CBD8", Offset = "0xF3CBD8", Length = "0x13C")]
	[Token(Token = "0x6001FCB")]
	public static T PtrToStructure(IntPtr ptr) { }

	[Address(RVA = "0x11D8DD8", Offset = "0x11D8DD8", Length = "0x4")]
	[ComVisible(True)]
	[Token(Token = "0x6001FCA")]
	public static object PtrToStructure(IntPtr ptr, Type structureType) { }

	[Address(RVA = "0x11D8B3C", Offset = "0x11D8B3C", Length = "0x1C")]
	[Token(Token = "0x6001FCC")]
	public static byte ReadByte(IntPtr ptr, int ofs) { }

	[Address(RVA = "0x11D8C30", Offset = "0x11D8C30", Length = "0x44")]
	[Token(Token = "0x6001FCD")]
	public static short ReadInt16(IntPtr ptr, int ofs) { }

	[Address(RVA = "0x11D8E58", Offset = "0x11D8E58", Length = "0x54")]
	[Token(Token = "0x6001FD2")]
	internal static IntPtr SecureStringGlobalAllocator(int len) { }

	[Address(RVA = "0x11D9130", Offset = "0x11D9130", Length = "0xE4")]
	[Token(Token = "0x6001FD4")]
	public static IntPtr SecureStringToGlobalAllocUnicode(SecureString s) { }

	[Address(RVA = "0x11D8EAC", Offset = "0x11D8EAC", Length = "0x284")]
	[Token(Token = "0x6001FD3")]
	internal static IntPtr SecureStringToUnicode(SecureString s, SecureStringAllocator allocator) { }

	[Address(RVA = "0x11D8DDC", Offset = "0x11D8DDC", Length = "0x4")]
	[Token(Token = "0x6001FCE")]
	public static int SizeOf(Type t) { }

	[Address(RVA = "0xF3CD14", Offset = "0xF3CD14", Length = "0x88")]
	[Token(Token = "0x6001FCF")]
	public static int SizeOf() { }

	[Address(RVA = "0x11D8608", Offset = "0x11D8608", Length = "0x34")]
	[Token(Token = "0x6001FB7")]
	private static bool skip_fixed(Array array, int startIndex) { }

	[Address(RVA = "0x11D8DE4", Offset = "0x11D8DE4", Length = "0x70")]
	[Token(Token = "0x6001FD1")]
	public static IntPtr StringToHGlobalAnsi(string s) { }

	[Address(RVA = "0x11D8DE0", Offset = "0x11D8DE0", Length = "0x4")]
	[Token(Token = "0x6001FD0")]
	private static IntPtr StringToHGlobalAnsi(Char* s, int length) { }

	[Address(RVA = "0x11D92A0", Offset = "0x11D92A0", Length = "0x4")]
	[ComVisible(True)]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	[Token(Token = "0x6001FD5")]
	public static void StructureToPtr(object structure, IntPtr ptr, bool fDeleteOld) { }

	[Address(RVA = "0xF3CD9C", Offset = "0xF3CD9C", Length = "0x100")]
	[Token(Token = "0x6001FD6")]
	public static void StructureToPtr(T structure, IntPtr ptr, bool fDeleteOld) { }

	[Address(RVA = "0x11D92A4", Offset = "0x11D92A4", Length = "0x4")]
	[Token(Token = "0x6001FD7")]
	public static IntPtr UnsafeAddrOfPinnedArrayElement(Array arr, int index) { }

	[Address(RVA = "0xF3CE9C", Offset = "0xF3CE9C", Length = "0x68")]
	[Token(Token = "0x6001FD8")]
	public static IntPtr UnsafeAddrOfPinnedArrayElement(T[] arr, int index) { }

	[Address(RVA = "0x11D8B18", Offset = "0x11D8B18", Length = "0x24")]
	[Token(Token = "0x6001FD9")]
	public static void WriteByte(IntPtr ptr, int ofs, byte val) { }

	[Address(RVA = "0x11D8BE8", Offset = "0x11D8BE8", Length = "0x48")]
	[Token(Token = "0x6001FDA")]
	public static void WriteInt16(IntPtr ptr, int ofs, short val) { }

	[Address(RVA = "0x11D8C74", Offset = "0x11D8C74", Length = "0x5C")]
	[Token(Token = "0x6001FC2")]
	public static void ZeroFreeGlobalAllocAnsi(IntPtr s) { }

	[Address(RVA = "0x11D8CD0", Offset = "0x11D8CD0", Length = "0x5C")]
	[Token(Token = "0x6001FC3")]
	public static void ZeroFreeGlobalAllocUnicode(IntPtr s) { }

}


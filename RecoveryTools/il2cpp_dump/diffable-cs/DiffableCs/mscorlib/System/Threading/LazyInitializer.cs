namespace System.Threading;

[Token(Token = "0x20001C8")]
public static class LazyInitializer
{

	[Address(RVA = "0xF2D1F8", Offset = "0xF2D1F8", Length = "0x54")]
	[Token(Token = "0x60010D5")]
	public static T EnsureInitialized(ref T target) { }

	[Address(RVA = "0xF2D24C", Offset = "0xF2D24C", Length = "0x68")]
	[Token(Token = "0x60010D7")]
	public static T EnsureInitialized(ref T target, Func<T> valueFactory) { }

	[Address(RVA = "0xF2D324", Offset = "0xF2D324", Length = "0x130")]
	[Token(Token = "0x60010D9")]
	public static T EnsureInitialized(ref T target, ref bool initialized, ref object syncLock, Func<T> valueFactory) { }

	[Address(RVA = "0xF2D2B4", Offset = "0xF2D2B4", Length = "0x70")]
	[Token(Token = "0x60010DB")]
	public static T EnsureInitialized(ref T target, ref object syncLock, Func<T> valueFactory) { }

	[Address(RVA = "0xF2D454", Offset = "0xF2D454", Length = "0x124")]
	[Token(Token = "0x60010D6")]
	private static T EnsureInitializedCore(ref T target) { }

	[Address(RVA = "0xF2D578", Offset = "0xF2D578", Length = "0xA8")]
	[Token(Token = "0x60010D8")]
	private static T EnsureInitializedCore(ref T target, Func<T> valueFactory) { }

	[Address(RVA = "0xF2D7A4", Offset = "0xF2D7A4", Length = "0x220")]
	[Token(Token = "0x60010DA")]
	private static T EnsureInitializedCore(ref T target, ref bool initialized, ref object syncLock, Func<T> valueFactory) { }

	[Address(RVA = "0xF2D620", Offset = "0xF2D620", Length = "0x184")]
	[Token(Token = "0x60010DC")]
	private static T EnsureInitializedCore(ref T target, ref object syncLock, Func<T> valueFactory) { }

	[Address(RVA = "0x12F6B10", Offset = "0x12F6B10", Length = "0x78")]
	[Token(Token = "0x60010DD")]
	private static object EnsureLockInitialized(ref object syncLock) { }

}


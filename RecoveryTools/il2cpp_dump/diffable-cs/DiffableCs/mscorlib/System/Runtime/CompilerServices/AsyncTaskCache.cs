namespace System.Runtime.CompilerServices;

[Token(Token = "0x2000471")]
internal static class AsyncTaskCache
{
	[Token(Token = "0x40011CD")]
	internal static readonly Task<Boolean> TrueTask; //Field offset: 0x0
	[Token(Token = "0x40011CE")]
	internal static readonly Task<Boolean> FalseTask; //Field offset: 0x8
	[Token(Token = "0x40011CF")]
	internal static readonly Task<Int32>[] Int32Tasks; //Field offset: 0x10

	[Address(RVA = "0x11DC02C", Offset = "0x11DC02C", Length = "0xA4")]
	[Token(Token = "0x6002071")]
	private static AsyncTaskCache() { }

	[Address(RVA = "0xF0138C", Offset = "0xF0138C", Length = "0x120")]
	[Token(Token = "0x6002070")]
	internal static Task<TResult> CreateCacheableTask(TResult result) { }

	[Address(RVA = "0x11DBF1C", Offset = "0x11DBF1C", Length = "0x110")]
	[Token(Token = "0x600206F")]
	private static Task<Int32>[] CreateInt32Tasks() { }

}


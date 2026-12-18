namespace Unity.IO.LowLevel.Unsafe;

[NativeHeader("Runtime/File/AsyncReadManagerManagedApi.h")]
[Token(Token = "0x200003C")]
public static class AsyncReadManager
{

	[Address(RVA = "0x19EF880", Offset = "0x19EF880", Length = "0x5C")]
	[FreeFunction("AsyncReadManagerManaged::ScheduleCloseRequest", IsThreadSafe = True)]
	[ThreadAndSerializationSafe]
	[Token(Token = "0x60000AD")]
	internal static JobHandle CloseFileAsync(in FileHandle fileHandle, JobHandle dependency) { }

	[Address(RVA = "0x19F04B8", Offset = "0x19F04B8", Length = "0x54")]
	[Token(Token = "0x60000B1")]
	private static void CloseFileAsync_Injected(in FileHandle fileHandle, in JobHandle dependency, out JobHandle ret) { }

	[Address(RVA = "0x19F00F4", Offset = "0x19F00F4", Length = "0x54")]
	[Token(Token = "0x60000A8")]
	public static ReadHandle GetFileInfo(string filename, FileInfoResult* result) { }

	[Address(RVA = "0x19EFF24", Offset = "0x19EFF24", Length = "0x17C")]
	[FreeFunction("AsyncReadManagerManaged::GetFileInfo", IsThreadSafe = True)]
	[ThreadAndSerializationSafe]
	[Token(Token = "0x60000A7")]
	private static ReadHandle GetFileInfoInternal(string filename, Void* cmd) { }

	[Address(RVA = "0x19F00A0", Offset = "0x19F00A0", Length = "0x54")]
	[Token(Token = "0x60000AE")]
	private static void GetFileInfoInternal_Injected(ref ManagedSpanWrapper filename, Void* cmd, out ReadHandle ret) { }

	[Address(RVA = "0x19F0454", Offset = "0x19F0454", Length = "0x64")]
	[Token(Token = "0x60000AC")]
	public static FileHandle OpenFileAsync(string fileName) { }

	[Address(RVA = "0x19F029C", Offset = "0x19F029C", Length = "0x174")]
	[FreeFunction("AsyncReadManagerManaged::ScheduleOpenRequest", IsThreadSafe = True)]
	[ThreadAndSerializationSafe]
	[Token(Token = "0x60000AB")]
	private static FileHandle OpenFileAsync_Internal(string fileName) { }

	[Address(RVA = "0x19F0410", Offset = "0x19F0410", Length = "0x44")]
	[Token(Token = "0x60000B0")]
	private static void OpenFileAsync_Internal_Injected(ref ManagedSpanWrapper fileName, out FileHandle ret) { }

	[Address(RVA = "0x19F01F8", Offset = "0x19F01F8", Length = "0xA4")]
	[Token(Token = "0x60000AA")]
	public static ReadHandle Read(in FileHandle fileHandle, ReadCommandArray readCmdArray) { }

	[Address(RVA = "0x19F0148", Offset = "0x19F0148", Length = "0x5C")]
	[FreeFunction("AsyncReadManagerManaged::ReadWithHandles_NativeCopy", IsThreadSafe = True)]
	[ThreadAndSerializationSafe]
	[Token(Token = "0x60000A9")]
	private static ReadHandle ReadWithHandlesInternal_NativeCopy(in FileHandle fileHandle, Void* readCmdArray) { }

	[Address(RVA = "0x19F01A4", Offset = "0x19F01A4", Length = "0x54")]
	[Token(Token = "0x60000AF")]
	private static void ReadWithHandlesInternal_NativeCopy_Injected(in FileHandle fileHandle, Void* readCmdArray, out ReadHandle ret) { }

}


namespace Unity.IO.LowLevel.Unsafe;

[IsReadOnly]
[Token(Token = "0x200003A")]
public struct FileHandle
{
	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x40000B5")]
	internal readonly IntPtr fileCommandPtr; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40000B6")]
	internal readonly int version; //Field offset: 0x8

	[Token(Token = "0x17000016")]
	public JobHandle JobHandle
	{
		[Address(RVA = "0x19EF67C", Offset = "0x19EF67C", Length = "0x90")]
		[Token(Token = "0x6000092")]
		 get { } //Length: 144
	}

	[Address(RVA = "0x19EF7D8", Offset = "0x19EF7D8", Length = "0xA8")]
	[Token(Token = "0x6000094")]
	public JobHandle Close(JobHandle dependency = null) { }

	[Address(RVA = "0x19EF67C", Offset = "0x19EF67C", Length = "0x90")]
	[Token(Token = "0x6000092")]
	public JobHandle get_JobHandle() { }

	[Address(RVA = "0x19EF748", Offset = "0x19EF748", Length = "0x54")]
	[FreeFunction("AsyncReadManagerManaged::GetJobFenceFromManagedHandle")]
	[Token(Token = "0x6000096")]
	private static JobHandle GetJobHandle_Internal(in FileHandle handle) { }

	[Address(RVA = "0x19EF8DC", Offset = "0x19EF8DC", Length = "0x44")]
	[Token(Token = "0x6000097")]
	private static void GetJobHandle_Internal_Injected(in FileHandle handle, out JobHandle ret) { }

	[Address(RVA = "0x19EF70C", Offset = "0x19EF70C", Length = "0x3C")]
	[FreeFunction("AsyncReadManagerManaged::IsFileHandleValid")]
	[Token(Token = "0x6000095")]
	private static bool IsFileHandleValid(in FileHandle handle) { }

	[Address(RVA = "0x19EF79C", Offset = "0x19EF79C", Length = "0x3C")]
	[Token(Token = "0x6000093")]
	public bool IsValid() { }

}


namespace Unity.IO.LowLevel.Unsafe;

[Token(Token = "0x200003B")]
public struct ReadHandle : IDisposable
{
	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x40000B7")]
	internal IntPtr ptr; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40000B8")]
	internal int version; //Field offset: 0x8

	[Token(Token = "0x17000017")]
	public JobHandle JobHandle
	{
		[Address(RVA = "0x19EFCFC", Offset = "0x19EFCFC", Length = "0xA4")]
		[Token(Token = "0x600009C")]
		 get { } //Length: 164
	}

	[Token(Token = "0x17000018")]
	public ReadStatus Status
	{
		[Address(RVA = "0x19EFAA8", Offset = "0x19EFAA8", Length = "0xCC")]
		[Token(Token = "0x600009D")]
		 get { } //Length: 204
	}

	[Address(RVA = "0x19EFBB4", Offset = "0x19EFBB4", Length = "0xCC")]
	[Token(Token = "0x600009A")]
	public void Cancel() { }

	[Address(RVA = "0x19EFC80", Offset = "0x19EFC80", Length = "0x40")]
	[FreeFunction("AsyncReadManagerManaged::CancelReadRequest")]
	[Token(Token = "0x600009B")]
	private static void CancelInternal(ReadHandle handle) { }

	[Address(RVA = "0x19EFCC0", Offset = "0x19EFCC0", Length = "0x3C")]
	[Token(Token = "0x60000A2")]
	private static void CancelInternal_Injected(in ReadHandle handle) { }

	[Address(RVA = "0x19EF9AC", Offset = "0x19EF9AC", Length = "0xFC")]
	[Token(Token = "0x6000099")]
	public override void Dispose() { }

	[Address(RVA = "0x19EFCFC", Offset = "0x19EFCFC", Length = "0xA4")]
	[Token(Token = "0x600009C")]
	public JobHandle get_JobHandle() { }

	[Address(RVA = "0x19EFAA8", Offset = "0x19EFAA8", Length = "0xCC")]
	[Token(Token = "0x600009D")]
	public ReadStatus get_Status() { }

	[Address(RVA = "0x19EFDA0", Offset = "0x19EFDA0", Length = "0x4C")]
	[FreeFunction("AsyncReadManagerManaged::GetJobHandle", IsThreadSafe = True)]
	[ThreadAndSerializationSafe]
	[Token(Token = "0x60000A1")]
	private static JobHandle GetJobHandle(ReadHandle handle) { }

	[Address(RVA = "0x19EFEE0", Offset = "0x19EFEE0", Length = "0x44")]
	[Token(Token = "0x60000A6")]
	private static void GetJobHandle_Injected(in ReadHandle handle, out JobHandle ret) { }

	[Address(RVA = "0x19EFDEC", Offset = "0x19EFDEC", Length = "0x40")]
	[FreeFunction("AsyncReadManagerManaged::GetReadStatus", IsThreadSafe = True)]
	[ThreadAndSerializationSafe]
	[Token(Token = "0x600009E")]
	private static ReadStatus GetReadStatus(ReadHandle handle) { }

	[Address(RVA = "0x19EFE2C", Offset = "0x19EFE2C", Length = "0x3C")]
	[Token(Token = "0x60000A3")]
	private static ReadStatus GetReadStatus_Injected(in ReadHandle handle) { }

	[Address(RVA = "0x19EF968", Offset = "0x19EF968", Length = "0x44")]
	[FreeFunction("AsyncReadManagerManaged::IsReadHandleValid", IsThreadSafe = True)]
	[ThreadAndSerializationSafe]
	[Token(Token = "0x60000A0")]
	private static bool IsReadHandleValid(ReadHandle handle) { }

	[Address(RVA = "0x19EFEA4", Offset = "0x19EFEA4", Length = "0x3C")]
	[Token(Token = "0x60000A5")]
	private static bool IsReadHandleValid_Injected(in ReadHandle handle) { }

	[Address(RVA = "0x19EF920", Offset = "0x19EF920", Length = "0x48")]
	[Token(Token = "0x6000098")]
	public bool IsValid() { }

	[Address(RVA = "0x19EFB74", Offset = "0x19EFB74", Length = "0x40")]
	[FreeFunction("AsyncReadManagerManaged::ReleaseReadHandle", IsThreadSafe = True)]
	[ThreadAndSerializationSafe]
	[Token(Token = "0x600009F")]
	private static void ReleaseReadHandle(ReadHandle handle) { }

	[Address(RVA = "0x19EFE68", Offset = "0x19EFE68", Length = "0x3C")]
	[Token(Token = "0x60000A4")]
	private static void ReleaseReadHandle_Injected(in ReadHandle handle) { }

}


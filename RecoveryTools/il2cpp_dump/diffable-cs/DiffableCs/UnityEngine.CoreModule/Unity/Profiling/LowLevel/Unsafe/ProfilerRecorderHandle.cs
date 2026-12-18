namespace Unity.Profiling.LowLevel.Unsafe;

[IsReadOnly]
[Token(Token = "0x200002E")]
[UsedByNativeCode]
public struct ProfilerRecorderHandle
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400008B")]
	internal readonly ulong handle; //Field offset: 0x0

	[Token(Token = "0x17000013")]
	public bool Valid
	{
		[Address(RVA = "0x19EEC8C", Offset = "0x19EEC8C", Length = "0x14")]
		[Token(Token = "0x6000078")]
		 get { } //Length: 20
	}

	[Address(RVA = "0x19EEC84", Offset = "0x19EEC84", Length = "0x8")]
	[Token(Token = "0x6000077")]
	internal ProfilerRecorderHandle(ulong handle) { }

	[Address(RVA = "0x19EEC8C", Offset = "0x19EEC8C", Length = "0x14")]
	[Token(Token = "0x6000078")]
	public bool get_Valid() { }

	[Address(RVA = "0x19EEE00", Offset = "0x19EEE00", Length = "0x64")]
	[NativeMethod(IsThreadSafe = True)]
	[Token(Token = "0x600007A")]
	internal static ProfilerRecorderHandle GetByName__Unmanaged(ProfilerCategory category, Byte* name, int nameLen) { }

	[Address(RVA = "0x19EEE64", Offset = "0x19EEE64", Length = "0x5C")]
	[Token(Token = "0x600007C")]
	private static void GetByName__Unmanaged_Injected(in ProfilerCategory category, Byte* name, int nameLen, out ProfilerRecorderHandle ret) { }

	[Address(RVA = "0x19EECA0", Offset = "0x19EECA0", Length = "0xDC")]
	[Token(Token = "0x6000079")]
	public static ProfilerRecorderDescription GetDescription(ProfilerRecorderHandle handle) { }

	[Address(RVA = "0x19EED7C", Offset = "0x19EED7C", Length = "0x84")]
	[NativeMethod(IsThreadSafe = True)]
	[Token(Token = "0x600007B")]
	private static ProfilerRecorderDescription GetDescriptionInternal(ProfilerRecorderHandle handle) { }

	[Address(RVA = "0x19EEEC0", Offset = "0x19EEEC0", Length = "0x44")]
	[Token(Token = "0x600007D")]
	private static void GetDescriptionInternal_Injected(in ProfilerRecorderHandle handle, out ProfilerRecorderDescription ret) { }

}


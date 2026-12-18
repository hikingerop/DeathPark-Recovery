namespace System;

[Token(Token = "0x2000162")]
public static class GC
{
	[Token(Token = "0x4000517")]
	internal static readonly object EPHEMERON_TOMBSTONE; //Field offset: 0x0

	[Address(RVA = "0x12CF5F0", Offset = "0x12CF5F0", Length = "0x4")]
	[Token(Token = "0x6000DBF")]
	private static void _ReRegisterForFinalize(object o) { }

	[Address(RVA = "0x12CF54C", Offset = "0x12CF54C", Length = "0x4")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6000DBD")]
	private static void _SuppressFinalize(object o) { }

	[Address(RVA = "0x12CF694", Offset = "0x12CF694", Length = "0x4C")]
	[Token(Token = "0x6000DC1")]
	private static GC() { }

	[Address(RVA = "0x12CF48C", Offset = "0x12CF48C", Length = "0xBC")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6000DBB")]
	public static int CollectionCount(int generation) { }

	[Address(RVA = "0x12CF46C", Offset = "0x12CF46C", Length = "0x4")]
	[Token(Token = "0x6000DB9")]
	private static object get_ephemeron_tombstone() { }

	[Address(RVA = "0x12CF464", Offset = "0x12CF464", Length = "0x4")]
	[Token(Token = "0x6000DB7")]
	private static int GetCollectionCount(int generation) { }

	[Address(RVA = "0x12CF470", Offset = "0x12CF470", Length = "0x1C")]
	[Token(Token = "0x6000DBA")]
	internal static void GetMemoryInfo(out uint highMemLoadThreshold, out ulong totalPhysicalMem, out uint lastRecordedMemLoad, out UIntPtr lastRecordedHeapSize, out UIntPtr lastRecordedFragmentation) { }

	[Address(RVA = "0x12CF548", Offset = "0x12CF548", Length = "0x4")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6000DBC")]
	public static void KeepAlive(object obj) { }

	[Address(RVA = "0x12CF468", Offset = "0x12CF468", Length = "0x4")]
	[Token(Token = "0x6000DB8")]
	internal static void register_ephemeron_array(Ephemeron[] array) { }

	[Address(RVA = "0x12CF5F4", Offset = "0x12CF5F4", Length = "0xA0")]
	[Token(Token = "0x6000DC0")]
	public static void ReRegisterForFinalize(object obj) { }

	[Address(RVA = "0x12CF550", Offset = "0x12CF550", Length = "0xA0")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6000DBE")]
	public static void SuppressFinalize(object obj) { }

}


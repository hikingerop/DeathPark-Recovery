namespace Unity.Profiling;

[IgnoredByDeepProfiler]
[Token(Token = "0x2000020")]
[UsedByNativeCode]
public struct ProfilerMarker
{
	[IgnoredByDeepProfiler]
	[Token(Token = "0x2000021")]
	[UsedByNativeCode]
	internal struct AutoScope : IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[NativeDisableUnsafePtrRestriction]
		[Token(Token = "0x4000048")]
		internal readonly IntPtr m_Ptr; //Field offset: 0x0

		[Address(RVA = "0x19EE43C", Offset = "0x19EE43C", Length = "0x48")]
		[Token(Token = "0x6000057")]
		internal AutoScope(IntPtr markerPtr) { }

		[Address(RVA = "0x19EE4C0", Offset = "0x19EE4C0", Length = "0x4C")]
		[Token(Token = "0x6000058")]
		public override void Dispose() { }

	}

	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x4000047")]
	internal readonly IntPtr m_Ptr; //Field offset: 0x0

	[Address(RVA = "0x19EE218", Offset = "0x19EE218", Length = "0x28")]
	[Token(Token = "0x6000054")]
	public ProfilerMarker(string name) { }

	[Address(RVA = "0x19EE3D0", Offset = "0x19EE3D0", Length = "0x24")]
	[Token(Token = "0x6000055")]
	public ProfilerMarker(ProfilerCategory category, string name) { }

	[Address(RVA = "0x19EE3F4", Offset = "0x19EE3F4", Length = "0x48")]
	[Pure]
	[Token(Token = "0x6000056")]
	public AutoScope Auto() { }

}


namespace Unity.Profiling;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ProfilerRecorderDebugView))]
[NativeHeader("Runtime/Profiler/ScriptBindings/ProfilerRecorder.bindings.h")]
[Token(Token = "0x2000026")]
[UsedByNativeCode]
public struct ProfilerRecorder : IDisposable
{
	[Token(Token = "0x2000027")]
	public enum ControlOptions
	{
		Start = 0,
		Stop = 1,
		Reset = 2,
		Release = 4,
		SetFilterToCurrentThread = 5,
		SetToCollectFromAllThreads = 6,
	}

	[Token(Token = "0x2000028")]
	public enum CountOptions
	{
		Count = 0,
		MaxCount = 1,
	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000060")]
	internal ulong handle; //Field offset: 0x0

	[Token(Token = "0x1700000C")]
	public int Count
	{
		[Address(RVA = "0x19EE838", Offset = "0x19EE838", Length = "0x50")]
		[Token(Token = "0x600005F")]
		 get { } //Length: 80
	}

	[Token(Token = "0x1700000D")]
	public bool IsRunning
	{
		[Address(RVA = "0x19EE8D0", Offset = "0x19EE8D0", Length = "0x50")]
		[Token(Token = "0x6000060")]
		 get { } //Length: 80
	}

	[Token(Token = "0x1700000B")]
	public long LastValue
	{
		[Address(RVA = "0x19EE7AC", Offset = "0x19EE7AC", Length = "0x4C")]
		[Token(Token = "0x600005E")]
		 get { } //Length: 76
	}

	[Token(Token = "0x1700000A")]
	public bool Valid
	{
		[Address(RVA = "0x19EE5D4", Offset = "0x19EE5D4", Length = "0x54")]
		[Token(Token = "0x600005B")]
		 get { } //Length: 84
	}

	[Address(RVA = "0x19EE550", Offset = "0x19EE550", Length = "0x24")]
	[Token(Token = "0x600005A")]
	public ProfilerRecorder(ProfilerRecorderHandle statHandle, int capacity = 1, ProfilerRecorderOptions options = 24) { }

	[Address(RVA = "0x19EE6BC", Offset = "0x19EE6BC", Length = "0x58")]
	[BurstDiscard]
	[Token(Token = "0x600006A")]
	private void CheckInitializedAndThrow() { }

	[Address(RVA = "0x19EE714", Offset = "0x19EE714", Length = "0x48")]
	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x6000063")]
	private static void Control(ProfilerRecorder handle, ControlOptions options) { }

	[Address(RVA = "0x19EEA78", Offset = "0x19EEA78", Length = "0x44")]
	[Token(Token = "0x600006C")]
	private static void Control_Injected(in ProfilerRecorder handle, ControlOptions options) { }

	[Address(RVA = "0x19EE574", Offset = "0x19EE574", Length = "0x60")]
	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x6000062")]
	private static ProfilerRecorder Create(ProfilerRecorderHandle statHandle, int maxSampleCount, ProfilerRecorderOptions options) { }

	[Address(RVA = "0x19EEA1C", Offset = "0x19EEA1C", Length = "0x5C")]
	[Token(Token = "0x600006B")]
	private static void Create_Injected(in ProfilerRecorderHandle statHandle, int maxSampleCount, ProfilerRecorderOptions options, out ProfilerRecorder ret) { }

	[Address(RVA = "0x19EEC08", Offset = "0x19EEC08", Length = "0x54")]
	[Token(Token = "0x6000069")]
	public override void Dispose() { }

	[Address(RVA = "0x19EE838", Offset = "0x19EE838", Length = "0x50")]
	[Token(Token = "0x600005F")]
	public int get_Count() { }

	[Address(RVA = "0x19EE8D0", Offset = "0x19EE8D0", Length = "0x50")]
	[Token(Token = "0x6000060")]
	public bool get_IsRunning() { }

	[Address(RVA = "0x19EE7AC", Offset = "0x19EE7AC", Length = "0x4C")]
	[Token(Token = "0x600005E")]
	public long get_LastValue() { }

	[Address(RVA = "0x19EE5D4", Offset = "0x19EE5D4", Length = "0x54")]
	[Token(Token = "0x600005B")]
	public bool get_Valid() { }

	[Address(RVA = "0x19EE888", Offset = "0x19EE888", Length = "0x48")]
	[NativeMethod(IsThreadSafe = True)]
	[Token(Token = "0x6000065")]
	private static int GetCount(ProfilerRecorder handle, CountOptions countOptions) { }

	[Address(RVA = "0x19EEAF8", Offset = "0x19EEAF8", Length = "0x44")]
	[Token(Token = "0x600006E")]
	private static int GetCount_Injected(in ProfilerRecorder handle, CountOptions countOptions) { }

	[Address(RVA = "0x19EE7F8", Offset = "0x19EE7F8", Length = "0x40")]
	[NativeMethod(IsThreadSafe = True)]
	[Token(Token = "0x6000064")]
	private static long GetLastValue(ProfilerRecorder handle) { }

	[Address(RVA = "0x19EEABC", Offset = "0x19EEABC", Length = "0x3C")]
	[Token(Token = "0x600006D")]
	private static long GetLastValue_Injected(in ProfilerRecorder handle) { }

	[Address(RVA = "0x19EE920", Offset = "0x19EE920", Length = "0x44")]
	[NativeMethod(IsThreadSafe = True)]
	[Token(Token = "0x6000067")]
	private static bool GetRunning(ProfilerRecorder handle) { }

	[Address(RVA = "0x19EEB78", Offset = "0x19EEB78", Length = "0x3C")]
	[Token(Token = "0x6000070")]
	private static bool GetRunning_Injected(in ProfilerRecorder handle) { }

	[Address(RVA = "0x19EE964", Offset = "0x19EE964", Length = "0x4C")]
	[Token(Token = "0x6000061")]
	public ProfilerRecorderSample GetSample(int index) { }

	[Address(RVA = "0x19EE9B0", Offset = "0x19EE9B0", Length = "0x6C")]
	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x6000068")]
	private static ProfilerRecorderSample GetSampleInternal(ProfilerRecorder handle, int index) { }

	[Address(RVA = "0x19EEBB4", Offset = "0x19EEBB4", Length = "0x54")]
	[Token(Token = "0x6000071")]
	private static void GetSampleInternal_Injected(in ProfilerRecorder handle, int index, out ProfilerRecorderSample ret) { }

	[Address(RVA = "0x19EE628", Offset = "0x19EE628", Length = "0x44")]
	[NativeMethod(IsThreadSafe = True)]
	[Token(Token = "0x6000066")]
	private static bool GetValid(ProfilerRecorder handle) { }

	[Address(RVA = "0x19EEB3C", Offset = "0x19EEB3C", Length = "0x3C")]
	[Token(Token = "0x600006F")]
	private static bool GetValid_Injected(in ProfilerRecorder handle) { }

	[Address(RVA = "0x19EE66C", Offset = "0x19EE66C", Length = "0x50")]
	[Token(Token = "0x600005C")]
	public void Start() { }

	[Address(RVA = "0x19EE75C", Offset = "0x19EE75C", Length = "0x50")]
	[Token(Token = "0x600005D")]
	public void Stop() { }

}


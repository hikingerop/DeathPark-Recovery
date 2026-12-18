namespace Unity.Jobs;

[NativeType(Header = "Runtime/Jobs/ScriptBindings/JobsBindings.h")]
[Token(Token = "0x2000011")]
public struct JobHandle : IEquatable<JobHandle>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400000C")]
	internal ulong jobGroup; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400000D")]
	internal int version; //Field offset: 0x8

	[Token(Token = "0x17000001")]
	public bool IsCompleted
	{
		[Address(RVA = "0x19ECD80", Offset = "0x19ECD80", Length = "0x3C")]
		[Token(Token = "0x6000019")]
		 get { } //Length: 60
	}

	[Address(RVA = "0x19ECE20", Offset = "0x19ECE20", Length = "0x60")]
	[Token(Token = "0x600001D")]
	public static JobHandle CombineDependencies(NativeArray<JobHandle> jobs) { }

	[Address(RVA = "0x19ECEDC", Offset = "0x19ECEDC", Length = "0x98")]
	[Token(Token = "0x600001E")]
	public static JobHandle CombineDependencies(NativeSlice<JobHandle> jobs) { }

	[Address(RVA = "0x19ECE80", Offset = "0x19ECE80", Length = "0x5C")]
	[NativeMethod(IsFreeFunction = True, IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x600001F")]
	internal static JobHandle CombineDependenciesInternalPtr(Void* jobs, int count) { }

	[Address(RVA = "0x19ECF74", Offset = "0x19ECF74", Length = "0x54")]
	[Token(Token = "0x6000021")]
	private static void CombineDependenciesInternalPtr_Injected(Void* jobs, int count, out JobHandle ret) { }

	[Address(RVA = "0x19ECCFC", Offset = "0x19ECCFC", Length = "0x48")]
	[Token(Token = "0x6000018")]
	public void Complete() { }

	[Address(RVA = "0x19ECFC8", Offset = "0x19ECFC8", Length = "0x10")]
	[Token(Token = "0x6000020")]
	public override bool Equals(JobHandle other) { }

	[Address(RVA = "0x19ECD80", Offset = "0x19ECD80", Length = "0x3C")]
	[Token(Token = "0x6000019")]
	public bool get_IsCompleted() { }

	[Address(RVA = "0x19ECDF8", Offset = "0x19ECDF8", Length = "0x28")]
	[NativeMethod("ScheduleBatchedScriptingJobs", IsFreeFunction = True, IsThreadSafe = True)]
	[Token(Token = "0x600001A")]
	public static void ScheduleBatchedJobs() { }

	[Address(RVA = "0x19ECD44", Offset = "0x19ECD44", Length = "0x3C")]
	[NativeMethod("ScheduleBatchedScriptingJobsAndComplete", IsFreeFunction = True, IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x600001B")]
	private static void ScheduleBatchedJobsAndComplete(ref JobHandle job) { }

	[Address(RVA = "0x19ECDBC", Offset = "0x19ECDBC", Length = "0x3C")]
	[NativeMethod("ScheduleBatchedScriptingJobsAndIsCompleted", IsFreeFunction = True, IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x600001C")]
	private static bool ScheduleBatchedJobsAndIsCompleted(ref JobHandle job) { }

}


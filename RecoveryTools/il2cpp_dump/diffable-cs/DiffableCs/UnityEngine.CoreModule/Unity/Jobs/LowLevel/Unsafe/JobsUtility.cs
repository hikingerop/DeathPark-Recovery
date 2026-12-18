namespace Unity.Jobs.LowLevel.Unsafe;

[NativeHeader("Runtime/Jobs/JobSystem.h")]
[NativeType(Header = "Runtime/Jobs/ScriptBindings/JobsBindings.h")]
[Token(Token = "0x2000015")]
public static class JobsUtility
{
	[Token(Token = "0x2000016")]
	internal struct JobScheduleParameters
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000019")]
		public JobHandle Dependency; //Field offset: 0x0
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400001A")]
		public int ScheduleMode; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400001B")]
		public IntPtr ReflectionData; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400001C")]
		public IntPtr JobDataPtr; //Field offset: 0x20

		[Address(RVA = "0x19ED308", Offset = "0x19ED308", Length = "0x38")]
		[Token(Token = "0x600002D")]
		public JobScheduleParameters(Void* i_jobData, IntPtr i_reflectionData, JobHandle i_dependency, ScheduleMode i_scheduleMode) { }

	}

	[Token(Token = "0x2000017")]
	public sealed class PanicFunction_ : MulticastDelegate
	{

		[Address(RVA = "0x19ED340", Offset = "0x19ED340", Length = "0x88")]
		[Token(Token = "0x600002E")]
		public PanicFunction_(object object, IntPtr method) { }

		[Address(RVA = "0x19ED3C8", Offset = "0x19ED3C8", Length = "0x14")]
		[Token(Token = "0x600002F")]
		public override void Invoke() { }

	}

	[Token(Token = "0x4000018")]
	internal static PanicFunction_ PanicFunction; //Field offset: 0x0

	[Token(Token = "0x17000002")]
	public static bool IsExecutingJob
	{
		[Address(RVA = "0x19ED1F0", Offset = "0x19ED1F0", Length = "0x28")]
		[NativeMethod(IsFreeFunction = True, IsThreadSafe = True)]
		[Token(Token = "0x6000027")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000003")]
	public static bool JobCompilerEnabled
	{
		[Address(RVA = "0x19ED218", Offset = "0x19ED218", Length = "0x3C")]
		[FreeFunction]
		[Token(Token = "0x6000028")]
		 set { } //Length: 60
	}

	[Token(Token = "0x17000004")]
	public static int ThreadIndex
	{
		[Address(RVA = "0x19ED254", Offset = "0x19ED254", Length = "0x28")]
		[BurstAuthorizedExternalMethod]
		[FreeFunction("GetJobWorkerIndex", IsThreadSafe = True)]
		[Token(Token = "0x6000029")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000005")]
	public static int ThreadIndexCount
	{
		[Address(RVA = "0x19ED27C", Offset = "0x19ED27C", Length = "0x28")]
		[BurstAuthorizedExternalMethod]
		[FreeFunction("GetJobWorkerIndexCount", IsThreadSafe = True)]
		[Token(Token = "0x600002A")]
		 get { } //Length: 40
	}

	[Address(RVA = "0x19ED124", Offset = "0x19ED124", Length = "0x6C")]
	[FreeFunction(ThrowsException = True, IsThreadSafe = True)]
	[Token(Token = "0x6000025")]
	private static IntPtr CreateJobReflectionData(Type wrapperJobType, Type userJobType, object managedJobFunction0, object managedJobFunction1, object managedJobFunction2) { }

	[Address(RVA = "0x19ED190", Offset = "0x19ED190", Length = "0x60")]
	[Token(Token = "0x6000026")]
	public static IntPtr CreateJobReflectionData(Type type, object managedJobFunction0, object managedJobFunction1 = null, object managedJobFunction2 = null) { }

	[Address(RVA = "0x19ED1F0", Offset = "0x19ED1F0", Length = "0x28")]
	[NativeMethod(IsFreeFunction = True, IsThreadSafe = True)]
	[Token(Token = "0x6000027")]
	public static bool get_IsExecutingJob() { }

	[Address(RVA = "0x19ED254", Offset = "0x19ED254", Length = "0x28")]
	[BurstAuthorizedExternalMethod]
	[FreeFunction("GetJobWorkerIndex", IsThreadSafe = True)]
	[Token(Token = "0x6000029")]
	public static int get_ThreadIndex() { }

	[Address(RVA = "0x19ED27C", Offset = "0x19ED27C", Length = "0x28")]
	[BurstAuthorizedExternalMethod]
	[FreeFunction("GetJobWorkerIndexCount", IsThreadSafe = True)]
	[Token(Token = "0x600002A")]
	public static int get_ThreadIndexCount() { }

	[Address(RVA = "0x19ED000", Offset = "0x19ED000", Length = "0x5C")]
	[NativeMethod(IsFreeFunction = True, IsThreadSafe = True)]
	[Token(Token = "0x6000023")]
	public static bool GetWorkStealingRange(ref JobRanges ranges, int jobIndex, out int beginIndex, out int endIndex) { }

	[Address(RVA = "0x19ED2A4", Offset = "0x19ED2A4", Length = "0x64")]
	[RequiredByNativeCode]
	[Token(Token = "0x600002B")]
	private static void InvokePanicFunction() { }

	[Address(RVA = "0x19ED05C", Offset = "0x19ED05C", Length = "0x6C")]
	[FreeFunction("ScheduleManagedJobParallelFor", ThrowsException = True, IsThreadSafe = True)]
	[Token(Token = "0x6000024")]
	public static JobHandle ScheduleParallelFor(ref JobScheduleParameters parameters, int arrayLength, int innerloopBatchCount) { }

	[Address(RVA = "0x19ED0C8", Offset = "0x19ED0C8", Length = "0x5C")]
	[Token(Token = "0x600002C")]
	private static void ScheduleParallelFor_Injected(ref JobScheduleParameters parameters, int arrayLength, int innerloopBatchCount, out JobHandle ret) { }

	[Address(RVA = "0x19ED218", Offset = "0x19ED218", Length = "0x3C")]
	[FreeFunction]
	[Token(Token = "0x6000028")]
	public static void set_JobCompilerEnabled(bool value) { }

}


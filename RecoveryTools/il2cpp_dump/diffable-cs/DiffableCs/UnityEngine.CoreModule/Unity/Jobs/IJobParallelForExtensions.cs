namespace Unity.Jobs;

[Extension]
[Token(Token = "0x200000E")]
public static class IJobParallelForExtensions
{
	[Token(Token = "0x200000F")]
	public struct ParallelForJobStruct
	{
		[Token(Token = "0x2000010")]
		internal sealed class ExecuteJobFunction : MulticastDelegate
		{

			[Address(RVA = "0xFE7458", Offset = "0xFE7458", Length = "0xA0")]
			[Token(Token = "0x6000016")]
			public ExecuteJobFunction(object object, IntPtr method) { }

			[Address(RVA = "0xFE74F8", Offset = "0xFE74F8", Length = "0x14")]
			[Token(Token = "0x6000017")]
			public override void Invoke(ref T data, IntPtr additionalPtr, IntPtr bufferRangePatchData, ref JobRanges ranges, int jobIndex) { }

		}

		[Token(Token = "0x400000B")]
		internal static readonly SharedStatic<IntPtr> jobReflectionData; //Field offset: 0x0

		[Address(RVA = "0x102C268", Offset = "0x102C268", Length = "0x74")]
		[Token(Token = "0x6000015")]
		private static ParallelForJobStruct`1() { }

		[Address(RVA = "0x102C0E0", Offset = "0x102C0E0", Length = "0x188")]
		[Token(Token = "0x6000014")]
		public static void Execute(ref T jobData, IntPtr additionalPtr, IntPtr bufferRangePatchData, ref JobRanges ranges, int jobIndex) { }

		[Address(RVA = "0x102BEAC", Offset = "0x102BEAC", Length = "0x234")]
		[BurstDiscard]
		[Token(Token = "0x6000013")]
		internal static void Initialize() { }

	}


	[Address(RVA = "0xF2A704", Offset = "0xF2A704", Length = "0x94")]
	[Token(Token = "0x6000011")]
	private static IntPtr GetReflectionData() { }

	[Address(RVA = "0xF2A798", Offset = "0xF2A798", Length = "0xA0")]
	[Extension]
	[Token(Token = "0x6000012")]
	public static JobHandle Schedule(T jobData, int arrayLength, int innerloopBatchCount, JobHandle dependsOn = null) { }

}


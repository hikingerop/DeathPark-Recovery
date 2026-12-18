namespace Unity.Jobs;

[Extension]
[Token(Token = "0x200000A")]
public static class IJobExtensions
{
	[Token(Token = "0x200000B")]
	public struct JobStruct
	{
		[Token(Token = "0x200000C")]
		public sealed class ExecuteJobFunction : MulticastDelegate
		{

			[Address(RVA = "0xFE73A4", Offset = "0xFE73A4", Length = "0xA0")]
			[Token(Token = "0x600000E")]
			public ExecuteJobFunction(object object, IntPtr method) { }

			[Address(RVA = "0xFE7444", Offset = "0xFE7444", Length = "0x14")]
			[Token(Token = "0x600000F")]
			public override void Invoke(ref T data, IntPtr additionalPtr, IntPtr bufferRangePatchData, ref JobRanges ranges, int jobIndex) { }

		}

		[Token(Token = "0x400000A")]
		internal static readonly SharedStatic<IntPtr> jobReflectionData; //Field offset: 0x0

		[Address(RVA = "0x1002B44", Offset = "0x1002B44", Length = "0x74")]
		[Token(Token = "0x600000D")]
		private static JobStruct`1() { }

		[Address(RVA = "0x1002A34", Offset = "0x1002A34", Length = "0x110")]
		[Token(Token = "0x600000C")]
		public static void Execute(ref T data, IntPtr additionalPtr, IntPtr bufferRangePatchData, ref JobRanges ranges, int jobIndex) { }

		[Address(RVA = "0x100280C", Offset = "0x100280C", Length = "0x228")]
		[BurstDiscard]
		[Token(Token = "0x600000B")]
		internal static void Initialize() { }

	}


	[Address(RVA = "0xF2A6B8", Offset = "0xF2A6B8", Length = "0x4C")]
	[Token(Token = "0x600000A")]
	public static void EarlyJobInit() { }

}


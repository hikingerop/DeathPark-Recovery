namespace UnityEngine.UIElements;

[Extension]
[Token(Token = "0x2000275")]
internal static class ManagedJobExtension
{

	[Address(RVA = "0xF3C7F8", Offset = "0xF3C7F8", Length = "0xC8")]
	[Extension]
	[Token(Token = "0x600112B")]
	public static JobHandle ScheduleOrRunJob(T jobData, int arrayLength, int innerloopBatchCount, JobHandle dependsOn = null) { }

}


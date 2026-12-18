namespace Unity.Profiling;

[Flags]
[Token(Token = "0x2000024")]
public enum ProfilerRecorderOptions
{
	None = 0,
	StartImmediately = 1,
	KeepAliveDuringDomainReload = 2,
	CollectOnlyOnCurrentThread = 4,
	WrapAroundWhenCapacityReached = 8,
	SumAllSamplesInFrame = 16,
	GpuRecorder = 64,
	Default = 24,
}


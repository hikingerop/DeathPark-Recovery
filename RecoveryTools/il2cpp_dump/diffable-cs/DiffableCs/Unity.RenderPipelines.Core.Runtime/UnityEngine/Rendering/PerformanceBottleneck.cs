namespace UnityEngine.Rendering;

[Token(Token = "0x20000C5")]
internal enum PerformanceBottleneck
{
	Indeterminate = 0,
	PresentLimited = 1,
	CPU = 2,
	GPU = 3,
	Balanced = 4,
}


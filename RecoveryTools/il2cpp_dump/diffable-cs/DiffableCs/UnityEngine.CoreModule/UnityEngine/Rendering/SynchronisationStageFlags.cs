namespace UnityEngine.Rendering;

[Token(Token = "0x20002EE")]
public enum SynchronisationStageFlags
{
	VertexProcessing = 1,
	PixelProcessing = 2,
	ComputeProcessing = 4,
	AllGPUOperations = 7,
}


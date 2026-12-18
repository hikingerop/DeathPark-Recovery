namespace UnityEngine.Rendering;

[Flags]
[Token(Token = "0x20002C8")]
public enum RayTracingAccelerationStructureBuildFlags
{
	None = 0,
	PreferFastTrace = 1,
	PreferFastBuild = 2,
	MinimizeMemory = 4,
}


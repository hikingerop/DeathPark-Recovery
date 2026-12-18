namespace UnityEngine;

[Flags]
[Token(Token = "0x20000EA")]
public enum DepthTextureMode
{
	None = 0,
	Depth = 1,
	DepthNormals = 2,
	MotionVectors = 4,
}


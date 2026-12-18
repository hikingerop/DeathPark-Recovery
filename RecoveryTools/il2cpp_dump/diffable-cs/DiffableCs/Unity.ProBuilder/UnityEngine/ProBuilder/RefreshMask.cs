namespace UnityEngine.ProBuilder;

[Flags]
[Token(Token = "0x2000050")]
public enum RefreshMask
{
	UV = 1,
	Colors = 2,
	Normals = 4,
	Tangents = 8,
	Collisions = 16,
	Bounds = 22,
	All = 31,
}


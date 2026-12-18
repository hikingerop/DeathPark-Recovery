namespace UnityEngine.Rendering;

[Flags]
[Token(Token = "0x200033E")]
internal enum VisibleLightFlags
{
	IntersectsNearPlane = 1,
	IntersectsFarPlane = 2,
	ForcedVisible = 4,
}


namespace UnityEngine.Rendering;

[Flags]
[Token(Token = "0x20002CA")]
public enum MeshUpdateFlags
{
	Default = 0,
	DontValidateIndices = 1,
	DontResetBoneBounds = 2,
	DontNotifyMeshUsers = 4,
	DontRecalculateBounds = 8,
}


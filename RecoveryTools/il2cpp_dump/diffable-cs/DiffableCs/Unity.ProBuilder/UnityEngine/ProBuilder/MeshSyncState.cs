namespace UnityEngine.ProBuilder;

[Token(Token = "0x200004D")]
public enum MeshSyncState
{
	Null = 0,
	InstanceIDMismatch = 1,
	Lightmap = 2,
	InSync = 3,
	NeedsRebuild = 4,
}


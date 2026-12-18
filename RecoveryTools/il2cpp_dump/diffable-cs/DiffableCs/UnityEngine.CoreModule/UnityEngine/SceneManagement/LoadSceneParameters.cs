namespace UnityEngine.SceneManagement;

[Token(Token = "0x20001F8")]
public struct LoadSceneParameters
{
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x40006CD")]
	private LoadSceneMode m_LoadSceneMode; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[SerializeField]
	[Token(Token = "0x40006CE")]
	private LocalPhysicsMode m_LocalPhysicsMode; //Field offset: 0x4

	[Address(RVA = "0x1A46694", Offset = "0x1A46694", Length = "0x8")]
	[Token(Token = "0x6000D76")]
	public LoadSceneParameters(LoadSceneMode mode) { }

}


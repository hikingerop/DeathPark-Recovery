namespace UnityEngine.ProBuilder;

[DisallowMultipleComponent]
[Token(Token = "0x2000017")]
internal sealed class ColliderBehaviour : EntityBehaviour
{

	[Address(RVA = "0x17F5C5C", Offset = "0x17F5C5C", Length = "0x10")]
	[Token(Token = "0x6000085")]
	public ColliderBehaviour() { }

	[Address(RVA = "0x17F58F4", Offset = "0x17F58F4", Length = "0x118")]
	[Token(Token = "0x6000082")]
	public virtual void Initialize() { }

	[Address(RVA = "0x17F5B04", Offset = "0x17F5B04", Length = "0xAC")]
	[Token(Token = "0x6000083")]
	public virtual void OnEnterPlayMode() { }

	[Address(RVA = "0x17F5BB0", Offset = "0x17F5BB0", Length = "0xAC")]
	[Token(Token = "0x6000084")]
	public virtual void OnSceneLoaded(Scene scene, LoadSceneMode mode) { }

}


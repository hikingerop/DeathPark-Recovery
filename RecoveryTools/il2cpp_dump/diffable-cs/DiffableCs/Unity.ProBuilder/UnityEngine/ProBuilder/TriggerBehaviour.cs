namespace UnityEngine.ProBuilder;

[DisallowMultipleComponent]
[Token(Token = "0x200007A")]
internal sealed class TriggerBehaviour : EntityBehaviour
{

	[Address(RVA = "0x1833E28", Offset = "0x1833E28", Length = "0x8")]
	[Token(Token = "0x60003BD")]
	public TriggerBehaviour() { }

	[Address(RVA = "0x1833B98", Offset = "0x1833B98", Length = "0x1A0")]
	[Token(Token = "0x60003BA")]
	public virtual void Initialize() { }

	[Address(RVA = "0x1833D38", Offset = "0x1833D38", Length = "0x78")]
	[Token(Token = "0x60003BB")]
	public virtual void OnEnterPlayMode() { }

	[Address(RVA = "0x1833DB0", Offset = "0x1833DB0", Length = "0x78")]
	[Token(Token = "0x60003BC")]
	public virtual void OnSceneLoaded(Scene scene, LoadSceneMode mode) { }

}


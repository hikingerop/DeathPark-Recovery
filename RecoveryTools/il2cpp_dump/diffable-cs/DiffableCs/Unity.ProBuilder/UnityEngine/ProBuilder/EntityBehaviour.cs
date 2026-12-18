namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000023")]
internal abstract class EntityBehaviour : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000079")]
	[Tooltip("Allow ProBuilder to automatically hide and show this object when entering or exiting play mode.")]
	public bool manageVisibility; //Field offset: 0x20

	[Address(RVA = "0x17F5C6C", Offset = "0x17F5C6C", Length = "0x10")]
	[Token(Token = "0x60000DF")]
	protected EntityBehaviour() { }

	[Token(Token = "0x60000DB")]
	public abstract void Initialize() { }

	[Token(Token = "0x60000DC")]
	public abstract void OnEnterPlayMode() { }

	[Token(Token = "0x60000DD")]
	public abstract void OnSceneLoaded(Scene scene, LoadSceneMode mode) { }

	[Address(RVA = "0x17F5A0C", Offset = "0x17F5A0C", Length = "0xF8")]
	[Token(Token = "0x60000DE")]
	protected void SetMaterial(Material material) { }

}


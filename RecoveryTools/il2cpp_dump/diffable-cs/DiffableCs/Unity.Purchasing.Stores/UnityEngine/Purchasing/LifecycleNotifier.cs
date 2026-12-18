namespace UnityEngine.Purchasing;

[Token(Token = "0x2000073")]
internal class LifecycleNotifier : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000161")]
	public Action OnDestroyCallback; //Field offset: 0x20

	[Address(RVA = "0x18C7F00", Offset = "0x18C7F00", Length = "0x8")]
	[Token(Token = "0x60001F1")]
	public LifecycleNotifier() { }

	[Address(RVA = "0x18C7EE4", Offset = "0x18C7EE4", Length = "0x1C")]
	[Token(Token = "0x60001F0")]
	private void OnDestroy() { }

}


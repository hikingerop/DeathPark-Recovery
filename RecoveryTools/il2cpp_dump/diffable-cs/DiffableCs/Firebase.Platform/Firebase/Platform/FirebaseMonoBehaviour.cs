namespace Firebase.Platform;

[Preserve]
[Token(Token = "0x2000021")]
internal sealed class FirebaseMonoBehaviour : MonoBehaviour
{

	[Address(RVA = "0xEE5DC4", Offset = "0xEE5DC4", Length = "0x8")]
	[Token(Token = "0x6000071")]
	public FirebaseMonoBehaviour() { }

	[Address(RVA = "0xEE5C28", Offset = "0xEE5C28", Length = "0xA4")]
	[Token(Token = "0x600006C")]
	private FirebaseHandler GetFirebaseHandlerOrDestroyGameObject() { }

	[Address(RVA = "0xEE5D4C", Offset = "0xEE5D4C", Length = "0x24")]
	[Preserve]
	[Token(Token = "0x600006F")]
	private void OnApplicationFocus(bool hasFocus) { }

	[Address(RVA = "0xEE5D70", Offset = "0xEE5D70", Length = "0x54")]
	[Token(Token = "0x6000070")]
	private void OnDestroy() { }

	[Address(RVA = "0xEE5CCC", Offset = "0xEE5CCC", Length = "0x4")]
	[Preserve]
	[Token(Token = "0x600006D")]
	private void OnEnable() { }

	[Address(RVA = "0xEE5CD0", Offset = "0xEE5CD0", Length = "0x7C")]
	[Preserve]
	[Token(Token = "0x600006E")]
	private void Update() { }

}


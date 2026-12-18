namespace UnityEngine.Purchasing;

[Token(Token = "0x2000064")]
internal class NativeStoreProvider : INativeStoreProvider
{

	[Address(RVA = "0x18C0418", Offset = "0x18C0418", Length = "0x8")]
	[Token(Token = "0x60001A8")]
	public NativeStoreProvider() { }

	[Address(RVA = "0x18C0344", Offset = "0x18C0344", Length = "0xD4")]
	[NullableContext(1)]
	[Token(Token = "0x60001A7")]
	public override INativeAppleStore GetStorekit(IUnityCallback callback) { }

}


namespace UnityEngine.Purchasing;

[NullableContext(1)]
[Token(Token = "0x2000062")]
internal interface INativeStoreProvider
{

	[Token(Token = "0x6000191")]
	public INativeAppleStore GetStorekit(IUnityCallback callback) { }

}


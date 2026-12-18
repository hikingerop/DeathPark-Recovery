namespace UnityEngine.Purchasing;

[Token(Token = "0x20000D8")]
internal interface IGooglePlayStore : IStore
{

	[Token(Token = "0x60002C7")]
	public void SetChangeSubscriptionCallback(IGooglePlayChangeSubscriptionCallback changeSubscriptionCallback) { }

}


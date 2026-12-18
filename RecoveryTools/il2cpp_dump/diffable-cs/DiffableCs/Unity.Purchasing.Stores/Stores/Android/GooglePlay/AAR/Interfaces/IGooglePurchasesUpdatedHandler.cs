namespace Stores.Android.GooglePlay.AAR.Interfaces;

[Token(Token = "0x2000005")]
internal interface IGooglePurchasesUpdatedHandler
{

	[Token(Token = "0x6000005")]
	public void SetProductCache(IProductCache productCache) { }

}


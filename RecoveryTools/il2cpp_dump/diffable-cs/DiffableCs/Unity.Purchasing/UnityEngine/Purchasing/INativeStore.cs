namespace UnityEngine.Purchasing;

[Token(Token = "0x20000F1")]
public interface INativeStore
{

	[Token(Token = "0x60002F4")]
	public void Connect() { }

	[Token(Token = "0x60002F6")]
	public void FetchExistingPurchases() { }

	[Token(Token = "0x60002F5")]
	public void FetchProducts(string json) { }

	[Token(Token = "0x60002F8")]
	public void FinishTransaction(string productJSON, string transactionID) { }

	[Token(Token = "0x60002F7")]
	public void Purchase(string productJson, string optionsJson) { }

}


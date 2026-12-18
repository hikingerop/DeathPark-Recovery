namespace RuStore.PayClient;

[Token(Token = "0x200001E")]
public interface IPurchaseStatus : IPurchase
{

	[Token(Token = "0x17000013")]
	public T status
	{
		[Token(Token = "0x600004F")]
		 get { } //Length: 0
	}

	[Token(Token = "0x600004F")]
	public T get_status() { }

}


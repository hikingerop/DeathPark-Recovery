namespace RuStore.PayClient.Internal;

[Token(Token = "0x200004F")]
public class ProductsResponseListener : ResponseListener<List`1<Product>>
{
	[Token(Token = "0x40000C4")]
	private const string javaClassName = "ru.rustore.unitysdk.payclient.callbacks.ProductsResponseListener"; //Field offset: 0x0

	[Address(RVA = "0x13A17F8", Offset = "0x13A17F8", Length = "0x80")]
	[Token(Token = "0x60000E3")]
	public ProductsResponseListener(Action<RuStoreError> onFailure, Action<List`1<Product>> onSuccess) { }

	[Address(RVA = "0x13A432C", Offset = "0x13A432C", Length = "0x8")]
	[Token(Token = "0x60000E5")]
	protected virtual RuStoreError ConvertError(AndroidJavaObject errorObject) { }

	[Address(RVA = "0x13A39D4", Offset = "0x13A39D4", Length = "0x350")]
	[Token(Token = "0x60000E4")]
	protected virtual List<Product> ConvertResponse(AndroidJavaObject responseObject) { }

}


namespace UnityEngine.Purchasing.Interfaces;

[Token(Token = "0x2000093")]
internal interface IProductDetailsConverter
{

	[Token(Token = "0x6000284")]
	public List<ProductDescription> ConvertOnQueryProductDetailsResponse(IEnumerable<AndroidJavaObject> productDetails, IReadOnlyCollection<ProductDefinition> productDefinitions) { }

}


namespace RuStore.Response.Internal;

[Token(Token = "0x200000C")]
public class ReviewResponseListener : SimpleResponseListener
{
	[Token(Token = "0x400001A")]
	private const string javaClassName = "ru.rustore.unitysdk.review.ReviewResponseListener"; //Field offset: 0x0

	[Address(RVA = "0x139EF94", Offset = "0x139EF94", Length = "0x64")]
	[Token(Token = "0x600001E")]
	public ReviewResponseListener(Action<RuStoreError> onFailure, Action onSuccess) { }

}


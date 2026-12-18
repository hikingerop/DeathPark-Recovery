namespace RuStore.Internal;

[Token(Token = "0x200005A")]
public class FeatureAvailabilityListener : ResponseListener<FeatureAvailabilityResult>
{
	[Token(Token = "0x40000D4")]
	private const string javaClassName = "ru.rustore.unitysdk.core.callbacks.FeatureAvailabilityListener"; //Field offset: 0x0

	[Address(RVA = "0x13A872C", Offset = "0x13A872C", Length = "0x80")]
	[Token(Token = "0x600011D")]
	public FeatureAvailabilityListener(Action<RuStoreError> onFailure, Action<FeatureAvailabilityResult> onSuccess) { }

	[Address(RVA = "0x13A87AC", Offset = "0x13A87AC", Length = "0x4D8")]
	[Token(Token = "0x600011E")]
	protected virtual FeatureAvailabilityResult ConvertResponse(AndroidJavaObject responseObject) { }

}


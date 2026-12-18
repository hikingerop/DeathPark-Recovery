namespace RuStore.Internal;

[Token(Token = "0x2000057")]
public sealed class ActivityProviderListener : AndroidJavaProxy
{
	[Token(Token = "0x40000CF")]
	private const string javaClassName = "ru.rustore.unitysdk.core.IActivityProvider"; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000D0")]
	private readonly Func<AndroidJavaObject> onGetActivityAction; //Field offset: 0x20

	[Address(RVA = "0x139DF60", Offset = "0x139DF60", Length = "0xD8")]
	[Token(Token = "0x6000116")]
	public ActivityProviderListener(Func<AndroidJavaObject> onGetActivity) { }

	[Address(RVA = "0x13A8668", Offset = "0x13A8668", Length = "0x84")]
	[Token(Token = "0x6000117")]
	public AndroidJavaObject getCurrentActivity() { }

}


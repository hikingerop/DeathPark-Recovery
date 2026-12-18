namespace RuStore.PayClient.Internal;

[Token(Token = "0x2000053")]
public class UserAuthorizationStatusListener : ErrorListener
{
	[CompilerGenerated]
	[Token(Token = "0x2000054")]
	private sealed class <>c__DisplayClass3_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000CA")]
		public UserAuthorizationStatusListener <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000CB")]
		public UserAuthorizationStatus response; //Field offset: 0x18

		[Address(RVA = "0x13A5484", Offset = "0x13A5484", Length = "0x8")]
		[Token(Token = "0x60000F2")]
		public <>c__DisplayClass3_0() { }

		[Address(RVA = "0x13A5564", Offset = "0x13A5564", Length = "0x3C")]
		[Token(Token = "0x60000F3")]
		internal void <OnSuccess>b__0() { }

	}

	[Token(Token = "0x40000C8")]
	private const string javaClassName = "ru.rustore.unitysdk.payclient.callbacks.UserAuthorizationStatusListener"; //Field offset: 0x0
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000C9")]
	private Action<UserAuthorizationStatus> onSuccessAction; //Field offset: 0x28

	[Address(RVA = "0x13A11E8", Offset = "0x13A11E8", Length = "0x64")]
	[Token(Token = "0x60000EF")]
	public UserAuthorizationStatusListener(Action<RuStoreError> onFailure, Action<UserAuthorizationStatus> onSuccess) { }

	[Address(RVA = "0x13A555C", Offset = "0x13A555C", Length = "0x8")]
	[Token(Token = "0x60000F1")]
	protected virtual RuStoreError ConvertError(AndroidJavaObject errorObject) { }

	[Address(RVA = "0x13A5274", Offset = "0x13A5274", Length = "0x210")]
	[Token(Token = "0x60000F0")]
	public void OnSuccess(AndroidJavaObject responseObject) { }

}


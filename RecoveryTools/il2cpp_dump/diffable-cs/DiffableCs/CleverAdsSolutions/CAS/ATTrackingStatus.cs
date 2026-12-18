namespace CAS;

[Token(Token = "0x2000005")]
[WikiPage("https://docs.page/cleveradssolutions/docs/Unity/App-Tracking-Transparency")]
public static class ATTrackingStatus
{
	[Token(Token = "0x2000006")]
	[WikiPage("https://developer.apple.com/documentation/apptrackingtransparency/attrackingmanager/authorizationstatus")]
	internal enum AuthorizationStatus
	{
		NotDetermined = 0,
		Restricted = 1,
		Denied = 2,
		Authorized = 3,
	}

	[Token(Token = "0x2000007")]
	internal sealed class CompleteHandler : MulticastDelegate
	{

		[Address(RVA = "0xEBFC60", Offset = "0xEBFC60", Length = "0x8C")]
		[Token(Token = "0x6000008")]
		public CompleteHandler(object object, IntPtr method) { }

		[Address(RVA = "0xEBFD00", Offset = "0xEBFD00", Length = "0x84")]
		[Token(Token = "0x600000A")]
		public override IAsyncResult BeginInvoke(AuthorizationStatus status, AsyncCallback callback, object object) { }

		[Address(RVA = "0xEBFD84", Offset = "0xEBFD84", Length = "0xC")]
		[Token(Token = "0x600000B")]
		public override void EndInvoke(IAsyncResult result) { }

		[Address(RVA = "0xEBFCEC", Offset = "0xEBFCEC", Length = "0x14")]
		[Token(Token = "0x6000009")]
		public override void Invoke(AuthorizationStatus status) { }

	}


	[Address(RVA = "0xEBFC58", Offset = "0xEBFC58", Length = "0x8")]
	[Token(Token = "0x6000007")]
	[WikiPage("https://developer.apple.com/documentation/apptrackingtransparency/attrackingmanager/3547038-trackingauthorizationstatus")]
	public static AuthorizationStatus GetStatus() { }

	[Address(RVA = "0xEBFC38", Offset = "0xEBFC38", Length = "0x20")]
	[Token(Token = "0x6000006")]
	[WikiPage("https://developer.apple.com/documentation/apptrackingtransparency/attrackingmanager/3547037-requesttrackingauthorization")]
	public static void Request(CompleteHandler callback) { }

	[Address(RVA = "0xEBFC34", Offset = "0xEBFC34", Length = "0x4")]
	[Token(Token = "0x6000005")]
	[WikiPage("https://developer.apple.com/documentation/apptrackingtransparency/attrackingmanager/3547037-requesttrackingauthorization")]
	public static void Request() { }

}


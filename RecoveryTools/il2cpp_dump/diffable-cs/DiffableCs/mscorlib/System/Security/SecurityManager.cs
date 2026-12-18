namespace System.Security;

[ComVisible(True)]
[Token(Token = "0x20002AC")]
public static class SecurityManager
{

	[Obsolete("The security manager cannot be turned off on MS runtime")]
	[Token(Token = "0x17000256")]
	public static bool SecurityEnabled
	{
		[Address(RVA = "0x11641E0", Offset = "0x11641E0", Length = "0x8")]
		[Token(Token = "0x6001737")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11675B4", Offset = "0x11675B4", Length = "0x4")]
	[Token(Token = "0x6001738")]
	internal static void EnsureElevatedPermissions() { }

	[Address(RVA = "0x11641E0", Offset = "0x11641E0", Length = "0x8")]
	[Token(Token = "0x6001737")]
	public static bool get_SecurityEnabled() { }

}


namespace System.Net;

[Token(Token = "0x2000233")]
internal static class UnsafeNclNativeMethods
{
	[Token(Token = "0x2000234")]
	public static class HttpApi
	{
		[Token(Token = "0x2000235")]
		public static class HTTP_REQUEST_HEADER_ID
		{
			[Token(Token = "0x40008E2")]
			private static String[] m_Strings; //Field offset: 0x0

			[Address(RVA = "0x1775BC4", Offset = "0x1775BC4", Length = "0x638")]
			[Token(Token = "0x6000E9E")]
			private static HTTP_REQUEST_HEADER_ID() { }

			[Address(RVA = "0x1775B48", Offset = "0x1775B48", Length = "0x7C")]
			[Token(Token = "0x6000E9D")]
			internal static string ToString(int position) { }

		}

		[Token(Token = "0x40008E1")]
		private static String[] m_Strings; //Field offset: 0x0

		[Address(RVA = "0x177569C", Offset = "0x177569C", Length = "0x4AC")]
		[Token(Token = "0x6000E9C")]
		private static HttpApi() { }

	}

	[Token(Token = "0x2000236")]
	public static class SecureStringHelper
	{

		[Address(RVA = "0x1776334", Offset = "0x1776334", Length = "0x9C")]
		[Token(Token = "0x6000EA0")]
		internal static SecureString CreateSecureString(string plainString) { }

		[Address(RVA = "0x17761FC", Offset = "0x17761FC", Length = "0x138")]
		[Token(Token = "0x6000E9F")]
		internal static string CreateString(SecureString secureString) { }

	}


}


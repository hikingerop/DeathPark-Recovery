namespace System.Net;

[Token(Token = "0x2000203")]
internal enum WebHeaderCollectionType
{
	Unknown = 0,
	WebRequest = 1,
	WebResponse = 2,
	HttpWebRequest = 3,
	HttpWebResponse = 4,
	HttpListenerRequest = 5,
	HttpListenerResponse = 6,
	FtpWebRequest = 7,
	FtpWebResponse = 8,
	FileWebRequest = 9,
	FileWebResponse = 10,
}


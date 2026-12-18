namespace System.Runtime.ConstrainedExecution;

[Token(Token = "0x2000440")]
public enum Consistency
{
	MayCorruptProcess = 0,
	MayCorruptAppDomain = 1,
	MayCorruptInstance = 2,
	WillNotCorruptState = 3,
}


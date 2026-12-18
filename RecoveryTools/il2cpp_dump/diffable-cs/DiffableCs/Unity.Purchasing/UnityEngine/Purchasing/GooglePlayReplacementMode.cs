namespace UnityEngine.Purchasing;

[Token(Token = "0x20000D7")]
public enum GooglePlayReplacementMode
{
	UnknownReplacementMode = 0,
	WithTimeProration = 1,
	ChargeProratedPrice = 2,
	WithoutProration = 3,
	ChargeFullPrice = 5,
	Deferred = 6,
}


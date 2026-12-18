namespace UnityEngine.Android;

[Token(Token = "0x2000012")]
public enum AndroidAssetPackStatus
{
	Unknown = 0,
	Pending = 1,
	Downloading = 2,
	Transferring = 3,
	Completed = 4,
	Failed = 5,
	Canceled = 6,
	WaitingForWifi = 7,
	NotInstalled = 8,
}


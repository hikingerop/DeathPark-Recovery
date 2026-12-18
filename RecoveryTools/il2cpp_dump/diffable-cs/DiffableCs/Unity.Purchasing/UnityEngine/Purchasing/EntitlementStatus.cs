namespace UnityEngine.Purchasing;

[Token(Token = "0x2000052")]
public enum EntitlementStatus
{
	Unknown = 0,
	NotEntitled = 1,
	EntitledUntilConsumed = 2,
	EntitledButNotFinished = 3,
	FullyEntitled = 4,
}


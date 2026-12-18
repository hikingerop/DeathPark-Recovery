namespace CAS;

[Flags]
[Token(Token = "0x2000008")]
public enum AdFlags
{
	None = 0,
	Banner = 1,
	Interstitial = 2,
	Rewarded = 4,
	AppOpen = 8,
	Everything = 15,
}


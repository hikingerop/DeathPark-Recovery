namespace UnityEngine.Purchasing;

[Token(Token = "0x20000B4")]
internal interface ICoreServicesEnvironmentObserver
{

	[Token(Token = "0x6000248")]
	public void OnUpdatedCoreServicesEnvironment(string currentEnvironment) { }

}


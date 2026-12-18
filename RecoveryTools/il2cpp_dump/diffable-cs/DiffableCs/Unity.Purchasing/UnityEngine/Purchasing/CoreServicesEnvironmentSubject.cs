namespace UnityEngine.Purchasing;

[Token(Token = "0x20000B3")]
internal class CoreServicesEnvironmentSubject
{
	[Token(Token = "0x4000122")]
	private static CoreServicesEnvironmentSubject s_Instance; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000123")]
	private string m_LastKnownEnvironment; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000124")]
	private readonly List<ICoreServicesEnvironmentObserver> m_Observers; //Field offset: 0x18

	[Address(RVA = "0x1892D80", Offset = "0x1892D80", Length = "0x7C")]
	[Token(Token = "0x6000247")]
	public CoreServicesEnvironmentSubject() { }

	[Address(RVA = "0x1892D0C", Offset = "0x1892D0C", Length = "0x74")]
	[Token(Token = "0x6000243")]
	internal static CoreServicesEnvironmentSubject Instance() { }

	[Address(RVA = "0x1892E4C", Offset = "0x1892E4C", Length = "0x234")]
	[Token(Token = "0x6000246")]
	private void NotifyObservers() { }

	[Address(RVA = "0x1892DFC", Offset = "0x1892DFC", Length = "0x48")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x6000244")]
	private static void ResetStaticsOnLoad() { }

	[Address(RVA = "0x1892E44", Offset = "0x1892E44", Length = "0x8")]
	[Token(Token = "0x6000245")]
	internal void UpdateCurrentEnvironment(string currentEnvironment) { }

}


namespace UnityEngine.Analytics;

[NativeHeader("UnityAnalyticsScriptingClasses.h")]
[NativeHeader("Modules/UnityAnalytics/Public/UnityAnalytics.h")]
[RequiredByNativeCode]
[Token(Token = "0x2000009")]
public static class AnalyticsSessionInfo
{
	[Token(Token = "0x200000B")]
	internal sealed class IdentityTokenChanged : MulticastDelegate
	{

		[Address(RVA = "0x1D11118", Offset = "0x1D11118", Length = "0x9C")]
		[Token(Token = "0x600000B")]
		public IdentityTokenChanged(object object, IntPtr method) { }

		[Address(RVA = "0x1D111B4", Offset = "0x1D111B4", Length = "0x14")]
		[Token(Token = "0x600000C")]
		public override void Invoke(string token) { }

	}

	[Token(Token = "0x200000A")]
	internal sealed class SessionStateChanged : MulticastDelegate
	{

		[Address(RVA = "0x1D11078", Offset = "0x1D11078", Length = "0x8C")]
		[Token(Token = "0x6000009")]
		public SessionStateChanged(object object, IntPtr method) { }

		[Address(RVA = "0x1D11104", Offset = "0x1D11104", Length = "0x14")]
		[Token(Token = "0x600000A")]
		public override void Invoke(AnalyticsSessionState sessionState, long sessionId, long sessionElapsedTime, bool sessionChanged) { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000017")]
	private static SessionStateChanged sessionStateChanged; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000018")]
	private static IdentityTokenChanged identityTokenChanged; //Field offset: 0x8

	[Address(RVA = "0x1D1100C", Offset = "0x1D1100C", Length = "0x6C")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000008")]
	internal static void CallIdentityTokenChanged(string token) { }

	[Address(RVA = "0x1D10F70", Offset = "0x1D10F70", Length = "0x9C")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000007")]
	internal static void CallSessionStateChanged(AnalyticsSessionState sessionState, long sessionId, long sessionElapsedTime, bool sessionChanged) { }

}


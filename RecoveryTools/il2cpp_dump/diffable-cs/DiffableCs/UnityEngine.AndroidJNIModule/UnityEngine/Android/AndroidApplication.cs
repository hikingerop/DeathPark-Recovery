namespace UnityEngine.Android;

[NativeHeader("Modules/AndroidJNI/Public/AndroidApplication.bindings.h")]
[StaticAccessor("AndroidApplication", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x2000011")]
public static class AndroidApplication
{
	[Token(Token = "0x4000025")]
	private static SynchronizationContext m_MainThreadSynchronizationContext; //Field offset: 0x0
	[Token(Token = "0x4000026")]
	private static AndroidConfiguration m_CurrentConfiguration; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000027")]
	private static Action<AndroidConfiguration> onConfigurationChanged; //Field offset: 0x10

	[Token(Token = "0x17000003")]
	internal static IntPtr UnityPlayerRaw
	{
		[Address(RVA = "0x19CE228", Offset = "0x19CE228", Length = "0x28")]
		[ThreadSafe]
		[Token(Token = "0x600021E")]
		internal get { } //Length: 40
	}

	[Address(RVA = "0x19E1928", Offset = "0x19E1928", Length = "0xA8")]
	[RequiredByNativeCode(GenerateProxy = True)]
	[Token(Token = "0x600021F")]
	private static void AcquireMainThreadSynchronizationContext() { }

	[Address(RVA = "0x19E1A64", Offset = "0x19E1A64", Length = "0x70")]
	[RequiredByNativeCode(GenerateProxy = True)]
	[Token(Token = "0x6000222")]
	private static void DispatchConfigurationChanged(bool notifySubscribers) { }

	[Address(RVA = "0x19CE228", Offset = "0x19CE228", Length = "0x28")]
	[ThreadSafe]
	[Token(Token = "0x600021E")]
	internal static IntPtr get_UnityPlayerRaw() { }

	[Address(RVA = "0x19E1A1C", Offset = "0x19E1A1C", Length = "0x48")]
	[RequiredByNativeCode(GenerateProxy = True)]
	[Token(Token = "0x6000221")]
	private static AndroidConfiguration GetCurrentConfiguration() { }

	[Address(RVA = "0x19E19D0", Offset = "0x19E19D0", Length = "0x4C")]
	[RequiredByNativeCode(GenerateProxy = True)]
	[Token(Token = "0x6000220")]
	private static void SetCurrentConfiguration(AndroidConfiguration config) { }

}


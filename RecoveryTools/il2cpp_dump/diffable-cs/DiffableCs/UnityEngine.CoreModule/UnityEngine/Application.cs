namespace UnityEngine;

[NativeHeader("Runtime/PreloadManager/LoadSceneOperation.h")]
[NativeHeader("Runtime/Input/GetInput.h")]
[NativeHeader("Runtime/File/ApplicationSpecificPersistentDataPath.h")]
[NativeHeader("Runtime/Application/AdsIdHandler.h")]
[NativeHeader("Runtime/Misc/SystemInfo.h")]
[NativeHeader("Runtime/Input/TargetFrameRate.h")]
[NativeHeader("Runtime/PreloadManager/PreloadManager.h")]
[NativeHeader("Runtime/Application/ApplicationInfo.h")]
[NativeHeader("Runtime/Input/InputManager.h")]
[NativeHeader("Runtime/Logging/LogSystem.h")]
[NativeHeader("Runtime/Utilities/Argv.h")]
[NativeHeader("Runtime/Utilities/URLUtility.h")]
[NativeHeader("Runtime/Export/Application/Application.bindings.h")]
[NativeHeader("Runtime/Network/NetworkUtility.h")]
[NativeHeader("Runtime/Misc/PlayerSettings.h")]
[NativeHeader("Runtime/Misc/Player.h")]
[NativeHeader("Runtime/Misc/BuildSettings.h")]
[NativeHeader("Runtime/BaseClasses/IsPlaying.h")]
[Token(Token = "0x2000085")]
public class Application
{
	[Token(Token = "0x2000088")]
	internal sealed class LogCallback : MulticastDelegate
	{

		[Address(RVA = "0x19F5540", Offset = "0x19F5540", Length = "0xA0")]
		[Token(Token = "0x60001DC")]
		public LogCallback(object object, IntPtr method) { }

		[Address(RVA = "0x19F55E0", Offset = "0x19F55E0", Length = "0x14")]
		[Token(Token = "0x60001DD")]
		public override void Invoke(string condition, string stackTrace, LogType type) { }

	}

	[Token(Token = "0x2000086")]
	internal sealed class LowMemoryCallback : MulticastDelegate
	{

		[Address(RVA = "0x19F53F4", Offset = "0x19F53F4", Length = "0x88")]
		[Token(Token = "0x60001D8")]
		public LowMemoryCallback(object object, IntPtr method) { }

		[Address(RVA = "0x19F547C", Offset = "0x19F547C", Length = "0x14")]
		[Token(Token = "0x60001D9")]
		public override void Invoke() { }

	}

	[Token(Token = "0x2000087")]
	internal sealed class MemoryUsageChangedCallback : MulticastDelegate
	{

		[Address(RVA = "0x19F5490", Offset = "0x19F5490", Length = "0x9C")]
		[Token(Token = "0x60001DA")]
		public MemoryUsageChangedCallback(object object, IntPtr method) { }

		[Address(RVA = "0x19F552C", Offset = "0x19F552C", Length = "0x14")]
		[Token(Token = "0x60001DB")]
		public override void Invoke(in ApplicationMemoryUsageChange usage) { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000131")]
	private static LowMemoryCallback lowMemory; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000132")]
	private static MemoryUsageChangedCallback memoryUsageChanged; //Field offset: 0x8
	[Token(Token = "0x4000133")]
	private static LogCallback s_LogCallbackHandler; //Field offset: 0x10
	[Token(Token = "0x4000134")]
	private static LogCallback s_LogCallbackHandlerThreaded; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000135")]
	private static Action<Boolean> focusChanged; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000136")]
	private static Action<String> deepLinkActivated; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000137")]
	private static Func<Boolean> wantsToQuit; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000138")]
	private static Action quitting; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000139")]
	private static Action unloading; //Field offset: 0x40
	[Token(Token = "0x400013A")]
	private static CancellationTokenSource s_currentCancellationTokenSource; //Field offset: 0x48

	[Token(Token = "0x14000001")]
	public static event Action<Boolean> focusChanged
	{
		[Address(RVA = "0x19F4710", Offset = "0x19F4710", Length = "0xF4")]
		[CompilerGenerated]
		[Token(Token = "0x60001C2")]
		 add { } //Length: 244
		[Address(RVA = "0x19F4804", Offset = "0x19F4804", Length = "0xF4")]
		[CompilerGenerated]
		[Token(Token = "0x60001C3")]
		 remove { } //Length: 244
	}

	[Token(Token = "0x14000002")]
	public static event Action quitting
	{
		[Address(RVA = "0x19F48F8", Offset = "0x19F48F8", Length = "0xDC")]
		[CompilerGenerated]
		[Token(Token = "0x60001C4")]
		 add { } //Length: 220
		[Address(RVA = "0x19F49D4", Offset = "0x19F49D4", Length = "0xDC")]
		[CompilerGenerated]
		[Token(Token = "0x60001C5")]
		 remove { } //Length: 220
	}

	[Token(Token = "0x1700004A")]
	public static string cloudProjectId
	{
		[Address(RVA = "0x19F407C", Offset = "0x19F407C", Length = "0xFC")]
		[FreeFunction("GetPlayerSettings().GetCloudProjectId")]
		[Token(Token = "0x60001B8")]
		 get { } //Length: 252
	}

	[Token(Token = "0x17000049")]
	public static string identifier
	{
		[Address(RVA = "0x19F3F44", Offset = "0x19F3F44", Length = "0xFC")]
		[FreeFunction("GetApplicationInfo().GetApplicationIdentifier")]
		[Token(Token = "0x60001B7")]
		 get { } //Length: 252
	}

	[Token(Token = "0x17000048")]
	public static string installerName
	{
		[Address(RVA = "0x19F3E0C", Offset = "0x19F3E0C", Length = "0xFC")]
		[FreeFunction("GetApplicationInfo().GetInstallerName")]
		[Token(Token = "0x60001B6")]
		 get { } //Length: 252
	}

	[Token(Token = "0x1700004E")]
	public static NetworkReachability internetReachability
	{
		[Address(RVA = "0x19F4444", Offset = "0x19F4444", Length = "0x28")]
		[FreeFunction("GetInternetReachability")]
		[Token(Token = "0x60001BE")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000041")]
	public static bool isBatchMode
	{
		[Address(RVA = "0x19F38B4", Offset = "0x19F38B4", Length = "0x28")]
		[FreeFunction("::IsBatchmode")]
		[Token(Token = "0x60001AF")]
		 get { } //Length: 40
	}

	[Token(Token = "0x1700004F")]
	public static bool isEditor
	{
		[Address(RVA = "0x19F537C", Offset = "0x19F537C", Length = "0x8")]
		[Token(Token = "0x60001CE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000040")]
	public static bool isFocused
	{
		[Address(RVA = "0x19F388C", Offset = "0x19F388C", Length = "0x28")]
		[FreeFunction("IsPlayerFocused")]
		[Token(Token = "0x60001AE")]
		 get { } //Length: 40
	}

	[Token(Token = "0x1700003F")]
	public static bool isPlaying
	{
		[Address(RVA = "0x19F3864", Offset = "0x19F3864", Length = "0x28")]
		[FreeFunction("IsWorldPlaying")]
		[Token(Token = "0x60001AD")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000043")]
	public static string persistentDataPath
	{
		[Address(RVA = "0x19F3A14", Offset = "0x19F3A14", Length = "0xFC")]
		[FreeFunction("GetPersistentDataPathApplicationSpecific")]
		[Token(Token = "0x60001B1")]
		 get { } //Length: 252
	}

	[Token(Token = "0x1700004C")]
	public static RuntimePlatform platform
	{
		[Address(RVA = "0x19F43F4", Offset = "0x19F43F4", Length = "0x28")]
		[FreeFunction("systeminfo::GetRuntimePlatform", IsThreadSafe = True)]
		[Token(Token = "0x60001BC")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000042")]
	public static string streamingAssetsPath
	{
		[Address(RVA = "0x19F38DC", Offset = "0x19F38DC", Length = "0xFC")]
		[FreeFunction("GetStreamingAssetsPath", IsThreadSafe = True)]
		[Token(Token = "0x60001B0")]
		 get { } //Length: 252
	}

	[Token(Token = "0x1700004D")]
	public static SystemLanguage systemLanguage
	{
		[Address(RVA = "0x19F441C", Offset = "0x19F441C", Length = "0x28")]
		[FreeFunction("(SystemLanguage)systeminfo::GetSystemLanguage")]
		[Token(Token = "0x60001BD")]
		 get { } //Length: 40
	}

	[Token(Token = "0x1700004B")]
	public static int targetFrameRate
	{
		[Address(RVA = "0x19F437C", Offset = "0x19F437C", Length = "0x3C")]
		[FreeFunction("SetTargetFrameRate")]
		[Token(Token = "0x60001BA")]
		 set { } //Length: 60
	}

	[Token(Token = "0x17000044")]
	public static string unityVersion
	{
		[Address(RVA = "0x19F3B4C", Offset = "0x19F3B4C", Length = "0xFC")]
		[FreeFunction("Application_Bindings::GetUnityVersion", IsThreadSafe = True)]
		[Token(Token = "0x60001B2")]
		 get { } //Length: 252
	}

	[Token(Token = "0x17000046")]
	internal static int unityVersionMaj
	{
		[Address(RVA = "0x19F3CAC", Offset = "0x19F3CAC", Length = "0x28")]
		[FreeFunction("Application_Bindings::GetUnityVersionMaj", IsThreadSafe = True)]
		[Token(Token = "0x60001B4")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 40
	}

	[Token(Token = "0x17000045")]
	internal static int unityVersionVer
	{
		[Address(RVA = "0x19F3C84", Offset = "0x19F3C84", Length = "0x28")]
		[FreeFunction("Application_Bindings::GetUnityVersionVer", IsThreadSafe = True)]
		[Token(Token = "0x60001B3")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 40
	}

	[Token(Token = "0x17000047")]
	public static string version
	{
		[Address(RVA = "0x19F3CD4", Offset = "0x19F3CD4", Length = "0xFC")]
		[FreeFunction("GetApplicationInfo().GetVersion")]
		[Token(Token = "0x60001B5")]
		 get { } //Length: 252
	}

	[Address(RVA = "0x19F5384", Offset = "0x19F5384", Length = "0x70")]
	[Token(Token = "0x60001CF")]
	private static Application() { }

	[Address(RVA = "0x19F4710", Offset = "0x19F4710", Length = "0xF4")]
	[CompilerGenerated]
	[Token(Token = "0x60001C2")]
	public static void add_focusChanged(Action<Boolean> value) { }

	[Address(RVA = "0x19F48F8", Offset = "0x19F48F8", Length = "0xDC")]
	[CompilerGenerated]
	[Token(Token = "0x60001C4")]
	public static void add_quitting(Action value) { }

	[Address(RVA = "0x19F4628", Offset = "0x19F4628", Length = "0xE8")]
	[RequiredByNativeCode]
	[Token(Token = "0x60001C1")]
	private static void CallLogCallback(string logString, string stackTrace, LogType type, bool invokedOnMainThread) { }

	[Address(RVA = "0x19F446C", Offset = "0x19F446C", Length = "0x130")]
	[RequiredByNativeCode]
	[Token(Token = "0x60001BF")]
	internal static void CallLowMemory(ApplicationMemoryUsage usage) { }

	[Address(RVA = "0x19F407C", Offset = "0x19F407C", Length = "0xFC")]
	[FreeFunction("GetPlayerSettings().GetCloudProjectId")]
	[Token(Token = "0x60001B8")]
	public static string get_cloudProjectId() { }

	[Address(RVA = "0x19F4178", Offset = "0x19F4178", Length = "0x3C")]
	[Token(Token = "0x60001D6")]
	private static void get_cloudProjectId_Injected(out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x19F3F44", Offset = "0x19F3F44", Length = "0xFC")]
	[FreeFunction("GetApplicationInfo().GetApplicationIdentifier")]
	[Token(Token = "0x60001B7")]
	public static string get_identifier() { }

	[Address(RVA = "0x19F4040", Offset = "0x19F4040", Length = "0x3C")]
	[Token(Token = "0x60001D5")]
	private static void get_identifier_Injected(out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x19F3E0C", Offset = "0x19F3E0C", Length = "0xFC")]
	[FreeFunction("GetApplicationInfo().GetInstallerName")]
	[Token(Token = "0x60001B6")]
	public static string get_installerName() { }

	[Address(RVA = "0x19F3F08", Offset = "0x19F3F08", Length = "0x3C")]
	[Token(Token = "0x60001D4")]
	private static void get_installerName_Injected(out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x19F4444", Offset = "0x19F4444", Length = "0x28")]
	[FreeFunction("GetInternetReachability")]
	[Token(Token = "0x60001BE")]
	public static NetworkReachability get_internetReachability() { }

	[Address(RVA = "0x19F38B4", Offset = "0x19F38B4", Length = "0x28")]
	[FreeFunction("::IsBatchmode")]
	[Token(Token = "0x60001AF")]
	public static bool get_isBatchMode() { }

	[Address(RVA = "0x19F537C", Offset = "0x19F537C", Length = "0x8")]
	[Token(Token = "0x60001CE")]
	public static bool get_isEditor() { }

	[Address(RVA = "0x19F388C", Offset = "0x19F388C", Length = "0x28")]
	[FreeFunction("IsPlayerFocused")]
	[Token(Token = "0x60001AE")]
	public static bool get_isFocused() { }

	[Address(RVA = "0x19F3864", Offset = "0x19F3864", Length = "0x28")]
	[FreeFunction("IsWorldPlaying")]
	[Token(Token = "0x60001AD")]
	public static bool get_isPlaying() { }

	[Address(RVA = "0x19F3A14", Offset = "0x19F3A14", Length = "0xFC")]
	[FreeFunction("GetPersistentDataPathApplicationSpecific")]
	[Token(Token = "0x60001B1")]
	public static string get_persistentDataPath() { }

	[Address(RVA = "0x19F3B10", Offset = "0x19F3B10", Length = "0x3C")]
	[Token(Token = "0x60001D1")]
	private static void get_persistentDataPath_Injected(out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x19F43F4", Offset = "0x19F43F4", Length = "0x28")]
	[FreeFunction("systeminfo::GetRuntimePlatform", IsThreadSafe = True)]
	[Token(Token = "0x60001BC")]
	public static RuntimePlatform get_platform() { }

	[Address(RVA = "0x19F38DC", Offset = "0x19F38DC", Length = "0xFC")]
	[FreeFunction("GetStreamingAssetsPath", IsThreadSafe = True)]
	[Token(Token = "0x60001B0")]
	public static string get_streamingAssetsPath() { }

	[Address(RVA = "0x19F39D8", Offset = "0x19F39D8", Length = "0x3C")]
	[Token(Token = "0x60001D0")]
	private static void get_streamingAssetsPath_Injected(out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x19F441C", Offset = "0x19F441C", Length = "0x28")]
	[FreeFunction("(SystemLanguage)systeminfo::GetSystemLanguage")]
	[Token(Token = "0x60001BD")]
	public static SystemLanguage get_systemLanguage() { }

	[Address(RVA = "0x19F3B4C", Offset = "0x19F3B4C", Length = "0xFC")]
	[FreeFunction("Application_Bindings::GetUnityVersion", IsThreadSafe = True)]
	[Token(Token = "0x60001B2")]
	public static string get_unityVersion() { }

	[Address(RVA = "0x19F3C48", Offset = "0x19F3C48", Length = "0x3C")]
	[Token(Token = "0x60001D2")]
	private static void get_unityVersion_Injected(out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x19F3CAC", Offset = "0x19F3CAC", Length = "0x28")]
	[FreeFunction("Application_Bindings::GetUnityVersionMaj", IsThreadSafe = True)]
	[Token(Token = "0x60001B4")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal static int get_unityVersionMaj() { }

	[Address(RVA = "0x19F3C84", Offset = "0x19F3C84", Length = "0x28")]
	[FreeFunction("Application_Bindings::GetUnityVersionVer", IsThreadSafe = True)]
	[Token(Token = "0x60001B3")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal static int get_unityVersionVer() { }

	[Address(RVA = "0x19F3CD4", Offset = "0x19F3CD4", Length = "0xFC")]
	[FreeFunction("GetApplicationInfo().GetVersion")]
	[Token(Token = "0x60001B5")]
	public static string get_version() { }

	[Address(RVA = "0x19F3DD0", Offset = "0x19F3DD0", Length = "0x3C")]
	[Token(Token = "0x60001D3")]
	private static void get_version_Injected(out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x19F43B8", Offset = "0x19F43B8", Length = "0x3C")]
	[FreeFunction("GetStackTraceLogType")]
	[Token(Token = "0x60001BB")]
	public static StackTraceLogType GetStackTraceLogType(LogType logType) { }

	[Address(RVA = "0x19F45A4", Offset = "0x19F45A4", Length = "0x84")]
	[RequiredByNativeCode]
	[Token(Token = "0x60001C0")]
	internal static bool HasLogCallback() { }

	[Address(RVA = "0x19F4F10", Offset = "0x19F4F10", Length = "0x94")]
	[RequiredByNativeCode]
	[Token(Token = "0x60001C9")]
	private static void Internal_ApplicationQuit() { }

	[Address(RVA = "0x19F4FA4", Offset = "0x19F4FA4", Length = "0x94")]
	[RequiredByNativeCode]
	[Token(Token = "0x60001CA")]
	private static void Internal_ApplicationUnload() { }

	[Address(RVA = "0x19F4AB0", Offset = "0x19F4AB0", Length = "0x21C")]
	[RequiredByNativeCode]
	[Token(Token = "0x60001C6")]
	private static bool Internal_ApplicationWantsToQuit() { }

	[Address(RVA = "0x19F4DD4", Offset = "0x19F4DD4", Length = "0xD0")]
	[RequiredByNativeCode]
	[Token(Token = "0x60001C7")]
	private static void Internal_InitializeExitCancellationToken() { }

	[Address(RVA = "0x19F4EA4", Offset = "0x19F4EA4", Length = "0x6C")]
	[RequiredByNativeCode]
	[Token(Token = "0x60001C8")]
	private static void Internal_RaiseExitCancellationToken() { }

	[Address(RVA = "0x19F52E0", Offset = "0x19F52E0", Length = "0x9C")]
	[RequiredByNativeCode]
	[Token(Token = "0x60001CD")]
	internal static void InvokeDeepLinkActivated(string url) { }

	[Address(RVA = "0x19F523C", Offset = "0x19F523C", Length = "0xA4")]
	[RequiredByNativeCode]
	[Token(Token = "0x60001CC")]
	internal static void InvokeFocusChanged(bool focus) { }

	[Address(RVA = "0x19F5038", Offset = "0x19F5038", Length = "0x4C")]
	[RequiredByNativeCode]
	[Token(Token = "0x60001CB")]
	internal static void InvokeOnBeforeRender() { }

	[Address(RVA = "0x19F41B4", Offset = "0x19F41B4", Length = "0x18C")]
	[FreeFunction("OpenURL")]
	[Token(Token = "0x60001B9")]
	public static void OpenURL(string url) { }

	[Address(RVA = "0x19F4340", Offset = "0x19F4340", Length = "0x3C")]
	[Token(Token = "0x60001D7")]
	private static void OpenURL_Injected(ref ManagedSpanWrapper url) { }

	[Address(RVA = "0x19F4804", Offset = "0x19F4804", Length = "0xF4")]
	[CompilerGenerated]
	[Token(Token = "0x60001C3")]
	public static void remove_focusChanged(Action<Boolean> value) { }

	[Address(RVA = "0x19F49D4", Offset = "0x19F49D4", Length = "0xDC")]
	[CompilerGenerated]
	[Token(Token = "0x60001C5")]
	public static void remove_quitting(Action value) { }

	[Address(RVA = "0x19F437C", Offset = "0x19F437C", Length = "0x3C")]
	[FreeFunction("SetTargetFrameRate")]
	[Token(Token = "0x60001BA")]
	public static void set_targetFrameRate(int value) { }

}


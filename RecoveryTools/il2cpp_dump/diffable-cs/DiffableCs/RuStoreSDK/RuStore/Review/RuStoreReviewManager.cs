namespace RuStore.Review;

[Token(Token = "0x200000B")]
public class RuStoreReviewManager
{
	[Token(Token = "0x4000015")]
	public static string PluginVersion; //Field offset: 0x0
	[Token(Token = "0x4000016")]
	private static RuStoreReviewManager _instance; //Field offset: 0x8
	[Token(Token = "0x4000017")]
	private static bool _isInstanceInitialized; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000018")]
	private bool _isInitialized; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000019")]
	private AndroidJavaObject _managerWrapper; //Field offset: 0x18

	[Token(Token = "0x17000005")]
	public static RuStoreReviewManager Instance
	{
		[Address(RVA = "0x139E9F8", Offset = "0x139E9F8", Length = "0xAC")]
		[Token(Token = "0x6000017")]
		 get { } //Length: 172
	}

	[Token(Token = "0x17000004")]
	public bool IsInitialized
	{
		[Address(RVA = "0x139E9F0", Offset = "0x139E9F0", Length = "0x8")]
		[Token(Token = "0x6000016")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x139F108", Offset = "0x139F108", Length = "0x60")]
	[Token(Token = "0x600001D")]
	private static RuStoreReviewManager() { }

	[Address(RVA = "0x139EAA4", Offset = "0x139EAA4", Length = "0x8")]
	[Token(Token = "0x6000018")]
	private RuStoreReviewManager() { }

	[Address(RVA = "0x139E9F8", Offset = "0x139E9F8", Length = "0xAC")]
	[Token(Token = "0x6000017")]
	public static RuStoreReviewManager get_Instance() { }

	[Address(RVA = "0x139E9F0", Offset = "0x139E9F0", Length = "0x8")]
	[Token(Token = "0x6000016")]
	public bool get_IsInitialized() { }

	[Address(RVA = "0x139EAAC", Offset = "0x139EAAC", Length = "0x2F0")]
	[Token(Token = "0x6000019")]
	public bool Init() { }

	[Address(RVA = "0x139EEAC", Offset = "0x139EEAC", Length = "0xE8")]
	[Token(Token = "0x600001C")]
	private bool IsPlatformSupported(Action<RuStoreError> onFailure) { }

	[Address(RVA = "0x139EFF8", Offset = "0x139EFF8", Length = "0x110")]
	[Token(Token = "0x600001B")]
	public void LaunchReviewFlow(Action<RuStoreError> onFailure, Action onSuccess) { }

	[Address(RVA = "0x139ED9C", Offset = "0x139ED9C", Length = "0x110")]
	[Token(Token = "0x600001A")]
	public void RequestReviewFlow(Action<RuStoreError> onFailure, Action onSuccess) { }

}


namespace UnityEngine.Android;

[NativeHeader("Modules/AndroidJNI/Public/AndroidAssetPacksBindingsHelpers.h")]
[StaticAccessor("AndroidAssetPacksBindingsHelpers", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x2000017")]
public static class AndroidAssetPacks
{
	[Token(Token = "0x2000018")]
	private class AssetPackManagerDownloadStatusCallback : AndroidJavaProxy
	{
		[CompilerGenerated]
		[Token(Token = "0x2000019")]
		private sealed class <>c
		{
			[Token(Token = "0x400004E")]
			public static readonly <>c <>9; //Field offset: 0x0
			[Token(Token = "0x400004F")]
			public static Func<String, String> <>9__2_0; //Field offset: 0x8
			[Token(Token = "0x4000050")]
			public static Func<String, AndroidAssetPackStatus> <>9__2_1; //Field offset: 0x10

			[Address(RVA = "0x19E24D4", Offset = "0x19E24D4", Length = "0x5C")]
			[Token(Token = "0x600022A")]
			private static <>c() { }

			[Address(RVA = "0x19E2530", Offset = "0x19E2530", Length = "0x8")]
			[Token(Token = "0x600022B")]
			public <>c() { }

			[Address(RVA = "0x19E2538", Offset = "0x19E2538", Length = "0x8")]
			[Token(Token = "0x600022C")]
			internal string <.ctor>b__2_0(string ap) { }

			[Address(RVA = "0x19E2540", Offset = "0x19E2540", Length = "0x8")]
			[Token(Token = "0x600022D")]
			internal AndroidAssetPackStatus <.ctor>b__2_1(string ap) { }

		}

		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400004C")]
		private Action<AndroidAssetPackInfo> m_Callback; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400004D")]
		private Dictionary<String, AndroidAssetPackStatus> m_AssetPacks; //Field offset: 0x28

		[Address(RVA = "0x19E1F30", Offset = "0x19E1F30", Length = "0x1D8")]
		[Token(Token = "0x6000228")]
		public AssetPackManagerDownloadStatusCallback(Action<AndroidAssetPackInfo> callback, String[] assetPacks) { }

		[Address(RVA = "0x19E2108", Offset = "0x19E2108", Length = "0x390")]
		[Preserve]
		[Token(Token = "0x6000229")]
		private void onStatusUpdate(string assetPackName, int assetPackStatus, long assetPackSize, long assetPackBytesDownloaded, int assetPackTransferProgress, int assetPackErrorCode) { }

	}

	[Token(Token = "0x200001A")]
	private class AssetPackManagerMobileDataConfirmationCallback : AndroidJavaProxy
	{
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000051")]
		private Action<AndroidAssetPackUseMobileDataRequestResult> m_Callback; //Field offset: 0x20

		[Address(RVA = "0x19E2548", Offset = "0x19E2548", Length = "0x80")]
		[Token(Token = "0x600022E")]
		public AssetPackManagerMobileDataConfirmationCallback(Action<AndroidAssetPackUseMobileDataRequestResult> callback) { }

		[Address(RVA = "0x19E25C8", Offset = "0x19E25C8", Length = "0x84")]
		[Preserve]
		[Token(Token = "0x600022F")]
		private void onMobileDataConfirmationResult(bool allowed) { }

	}

	[Token(Token = "0x200001B")]
	private class AssetPackManagerStatusQueryCallback : AndroidJavaProxy
	{
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000052")]
		private Action<UInt64, AndroidAssetPackState[]> m_Callback; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000053")]
		private List<String> m_AssetPackNames; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000054")]
		private List<AndroidAssetPackState> m_States; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000055")]
		private long m_Size; //Field offset: 0x38

		[Address(RVA = "0x19E264C", Offset = "0x19E264C", Length = "0xF4")]
		[Token(Token = "0x6000230")]
		public AssetPackManagerStatusQueryCallback(Action<UInt64, AndroidAssetPackState[]> callback, String[] assetPacks) { }

		[Address(RVA = "0x19E2740", Offset = "0x19E2740", Length = "0x300")]
		[Preserve]
		[Token(Token = "0x6000231")]
		private void onStatusResult(long totalBytes, String[] assetPackNames, Int32[] assetPackStatuses, Int32[] assetPackErrorCodes) { }

	}

	[Token(Token = "0x400004A")]
	private static AndroidJavaObject s_JavaPlayAssetDeliveryWrapper; //Field offset: 0x0
	[Token(Token = "0x400004B")]
	private static bool s_ApiMissing; //Field offset: 0x8

	[Address(RVA = "0x19E1BB8", Offset = "0x19E1BB8", Length = "0x378")]
	[Token(Token = "0x6000227")]
	private static AndroidJavaObject GetAssetPackManager() { }

}


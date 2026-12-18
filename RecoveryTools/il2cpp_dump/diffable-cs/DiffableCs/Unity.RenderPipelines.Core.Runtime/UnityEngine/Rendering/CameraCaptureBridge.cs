namespace UnityEngine.Rendering;

[Token(Token = "0x20001AF")]
public static class CameraCaptureBridge
{
	[Token(Token = "0x20001B0")]
	private class CameraEntry
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000868")]
		internal HashSet<Action`2<RenderTargetIdentifier, CommandBuffer>> actions; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000869")]
		internal IEnumerator<Action`2<RenderTargetIdentifier, CommandBuffer>> cachedEnumerator; //Field offset: 0x18

		[Address(RVA = "0x19495E8", Offset = "0x19495E8", Length = "0x8")]
		[Token(Token = "0x6000CB4")]
		public CameraEntry() { }

	}

	[Token(Token = "0x4000866")]
	private static Dictionary<Camera, CameraEntry> actionDict; //Field offset: 0x0
	[Token(Token = "0x4000867")]
	private static bool _enabled; //Field offset: 0x8

	[Token(Token = "0x170001A6")]
	public static bool enabled
	{
		[Address(RVA = "0x19490E4", Offset = "0x19490E4", Length = "0x58")]
		[Token(Token = "0x6000CAD")]
		 get { } //Length: 88
		[Address(RVA = "0x194913C", Offset = "0x194913C", Length = "0x60")]
		[Token(Token = "0x6000CAE")]
		 set { } //Length: 96
	}

	[Address(RVA = "0x1949760", Offset = "0x1949760", Length = "0x8C")]
	[Token(Token = "0x6000CB3")]
	private static CameraCaptureBridge() { }

	[Address(RVA = "0x19493F8", Offset = "0x19493F8", Length = "0x1F0")]
	[Token(Token = "0x6000CB1")]
	public static void AddCaptureAction(Camera camera, Action<RenderTargetIdentifier, CommandBuffer> action) { }

	[Address(RVA = "0x19490E4", Offset = "0x19490E4", Length = "0x58")]
	[Token(Token = "0x6000CAD")]
	public static bool get_enabled() { }

	[Address(RVA = "0x19492B0", Offset = "0x19492B0", Length = "0x148")]
	[Token(Token = "0x6000CB0")]
	internal static IEnumerator<Action`2<RenderTargetIdentifier, CommandBuffer>> GetCachedCaptureActionsEnumerator(Camera camera) { }

	[Address(RVA = "0x194919C", Offset = "0x194919C", Length = "0x114")]
	[Token(Token = "0x6000CAF")]
	public static IEnumerator<Action`2<RenderTargetIdentifier, CommandBuffer>> GetCaptureActions(Camera camera) { }

	[Address(RVA = "0x19495F0", Offset = "0x19495F0", Length = "0x170")]
	[Token(Token = "0x6000CB2")]
	public static void RemoveCaptureAction(Camera camera, Action<RenderTargetIdentifier, CommandBuffer> action) { }

	[Address(RVA = "0x194913C", Offset = "0x194913C", Length = "0x60")]
	[Token(Token = "0x6000CAE")]
	public static void set_enabled(bool value) { }

}


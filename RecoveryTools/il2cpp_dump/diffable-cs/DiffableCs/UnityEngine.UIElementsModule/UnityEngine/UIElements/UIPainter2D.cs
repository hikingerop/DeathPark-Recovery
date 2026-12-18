namespace UnityEngine.UIElements;

[NativeHeader("Modules/UIElements/Core/Native/Renderer/UIPainter2D.bindings.h")]
[Token(Token = "0x200027D")]
internal static class UIPainter2D
{

	[Address(RVA = "0x1CA29B4", Offset = "0x1CA29B4", Length = "0x3C")]
	[Token(Token = "0x6001145")]
	public static void ClearSnapshots(IntPtr handle) { }

	[Address(RVA = "0x1CA2900", Offset = "0x1CA2900", Length = "0x3C")]
	[Token(Token = "0x6001142")]
	public static IntPtr Create(bool computeBBox = false) { }

	[Address(RVA = "0x1CA293C", Offset = "0x1CA293C", Length = "0x3C")]
	[Token(Token = "0x6001143")]
	public static void Destroy(IntPtr handle) { }

	[Address(RVA = "0x1CA29F0", Offset = "0x1CA29F0", Length = "0x70")]
	[ThreadSafe]
	[Token(Token = "0x6001146")]
	public static MeshWriteDataInterface ExecuteSnapshotFromJob(IntPtr painterHandle, int i) { }

	[Address(RVA = "0x1CA2A60", Offset = "0x1CA2A60", Length = "0x54")]
	[Token(Token = "0x6001147")]
	private static void ExecuteSnapshotFromJob_Injected(IntPtr painterHandle, int i, out MeshWriteDataInterface ret) { }

	[Address(RVA = "0x1CA2978", Offset = "0x1CA2978", Length = "0x3C")]
	[Token(Token = "0x6001144")]
	public static void Reset(IntPtr handle) { }

}


namespace UnityEngine;

[NativeClass("UI::RectTransform")]
[NativeHeader("Runtime/Transform/RectTransform.h")]
[Token(Token = "0x20001BA")]
public sealed class RectTransform : Transform
{
	[Token(Token = "0x20001BB")]
	internal enum Axis
	{
		Horizontal = 0,
		Vertical = 1,
	}

	[Token(Token = "0x20001BC")]
	internal sealed class ReapplyDrivenProperties : MulticastDelegate
	{

		[Address(RVA = "0x1A3F564", Offset = "0x1A3F564", Length = "0x9C")]
		[Token(Token = "0x6000C35")]
		public ReapplyDrivenProperties(object object, IntPtr method) { }

		[Address(RVA = "0x1A3F600", Offset = "0x1A3F600", Length = "0x14")]
		[Token(Token = "0x6000C36")]
		public override void Invoke(RectTransform driven) { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x400066A")]
	private static ReapplyDrivenProperties reapplyDrivenProperties; //Field offset: 0x0

	[Token(Token = "0x14000004")]
	public static event ReapplyDrivenProperties reapplyDrivenProperties
	{
		[Address(RVA = "0x1A3E274", Offset = "0x1A3E274", Length = "0xB8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C12")]
		 add { } //Length: 184
		[Address(RVA = "0x1A3E32C", Offset = "0x1A3E32C", Length = "0xB8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C13")]
		 remove { } //Length: 184
	}

	[Token(Token = "0x17000210")]
	public Vector2 anchoredPosition
	{
		[Address(RVA = "0x1A3E7D0", Offset = "0x1A3E7D0", Length = "0x84")]
		[Token(Token = "0x6000C19")]
		 get { } //Length: 132
		[Address(RVA = "0x1A3E898", Offset = "0x1A3E898", Length = "0x80")]
		[Token(Token = "0x6000C1A")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000213")]
	public Vector3 anchoredPosition3D
	{
		[Address(RVA = "0x1A3EC74", Offset = "0x1A3EC74", Length = "0x30")]
		[Token(Token = "0x6000C1F")]
		 set { } //Length: 48
	}

	[Token(Token = "0x1700020F")]
	public Vector2 anchorMax
	{
		[Address(RVA = "0x1A3E644", Offset = "0x1A3E644", Length = "0x84")]
		[Token(Token = "0x6000C17")]
		 get { } //Length: 132
		[Address(RVA = "0x1A3E70C", Offset = "0x1A3E70C", Length = "0x80")]
		[Token(Token = "0x6000C18")]
		 set { } //Length: 128
	}

	[Token(Token = "0x1700020E")]
	public Vector2 anchorMin
	{
		[Address(RVA = "0x1A3E4B8", Offset = "0x1A3E4B8", Length = "0x84")]
		[Token(Token = "0x6000C15")]
		 get { } //Length: 132
		[Address(RVA = "0x1A3E580", Offset = "0x1A3E580", Length = "0x80")]
		[Token(Token = "0x6000C16")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000215")]
	public Vector2 offsetMax
	{
		[Address(RVA = "0x1A3EEB8", Offset = "0x1A3EEB8", Length = "0xFC")]
		[Token(Token = "0x6000C21")]
		 set { } //Length: 252
	}

	[Token(Token = "0x17000214")]
	public Vector2 offsetMin
	{
		[Address(RVA = "0x1A3EDC4", Offset = "0x1A3EDC4", Length = "0xF4")]
		[Token(Token = "0x6000C20")]
		 set { } //Length: 244
	}

	[Token(Token = "0x17000212")]
	public Vector2 pivot
	{
		[Address(RVA = "0x1A3EAE8", Offset = "0x1A3EAE8", Length = "0x84")]
		[Token(Token = "0x6000C1D")]
		 get { } //Length: 132
		[Address(RVA = "0x1A3EBB0", Offset = "0x1A3EBB0", Length = "0x80")]
		[Token(Token = "0x6000C1E")]
		 set { } //Length: 128
	}

	[Token(Token = "0x1700020D")]
	public Rect rect
	{
		[Address(RVA = "0x1A3E3E4", Offset = "0x1A3E3E4", Length = "0x90")]
		[Token(Token = "0x6000C14")]
		 get { } //Length: 144
	}

	[Token(Token = "0x17000216")]
	public bool sendChildDimensionsChange
	{
		[Address(RVA = "0x1A3EFB4", Offset = "0x1A3EFB4", Length = "0x7C")]
		[Token(Token = "0x6000C22")]
		 set { } //Length: 124
	}

	[Token(Token = "0x17000211")]
	public Vector2 sizeDelta
	{
		[Address(RVA = "0x1A3E95C", Offset = "0x1A3E95C", Length = "0x84")]
		[Token(Token = "0x6000C1B")]
		 get { } //Length: 132
		[Address(RVA = "0x1A3EA24", Offset = "0x1A3EA24", Length = "0x80")]
		[Token(Token = "0x6000C1C")]
		 set { } //Length: 128
	}

	[Address(RVA = "0x1A3F554", Offset = "0x1A3F554", Length = "0x8")]
	[Token(Token = "0x6000C28")]
	public RectTransform() { }

	[Address(RVA = "0x1A3E274", Offset = "0x1A3E274", Length = "0xB8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C12")]
	public static void add_reapplyDrivenProperties(ReapplyDrivenProperties value) { }

	[Address(RVA = "0x1A3E7D0", Offset = "0x1A3E7D0", Length = "0x84")]
	[Token(Token = "0x6000C19")]
	public Vector2 get_anchoredPosition() { }

	[Address(RVA = "0x1A3E854", Offset = "0x1A3E854", Length = "0x44")]
	[Token(Token = "0x6000C2E")]
	private static void get_anchoredPosition_Injected(IntPtr _unity_self, out Vector2 ret) { }

	[Address(RVA = "0x1A3E644", Offset = "0x1A3E644", Length = "0x84")]
	[Token(Token = "0x6000C17")]
	public Vector2 get_anchorMax() { }

	[Address(RVA = "0x1A3E6C8", Offset = "0x1A3E6C8", Length = "0x44")]
	[Token(Token = "0x6000C2C")]
	private static void get_anchorMax_Injected(IntPtr _unity_self, out Vector2 ret) { }

	[Address(RVA = "0x1A3E4B8", Offset = "0x1A3E4B8", Length = "0x84")]
	[Token(Token = "0x6000C15")]
	public Vector2 get_anchorMin() { }

	[Address(RVA = "0x1A3E53C", Offset = "0x1A3E53C", Length = "0x44")]
	[Token(Token = "0x6000C2A")]
	private static void get_anchorMin_Injected(IntPtr _unity_self, out Vector2 ret) { }

	[Address(RVA = "0x1A3EAE8", Offset = "0x1A3EAE8", Length = "0x84")]
	[Token(Token = "0x6000C1D")]
	public Vector2 get_pivot() { }

	[Address(RVA = "0x1A3EB6C", Offset = "0x1A3EB6C", Length = "0x44")]
	[Token(Token = "0x6000C32")]
	private static void get_pivot_Injected(IntPtr _unity_self, out Vector2 ret) { }

	[Address(RVA = "0x1A3E3E4", Offset = "0x1A3E3E4", Length = "0x90")]
	[Token(Token = "0x6000C14")]
	public Rect get_rect() { }

	[Address(RVA = "0x1A3E474", Offset = "0x1A3E474", Length = "0x44")]
	[Token(Token = "0x6000C29")]
	private static void get_rect_Injected(IntPtr _unity_self, out Rect ret) { }

	[Address(RVA = "0x1A3E95C", Offset = "0x1A3E95C", Length = "0x84")]
	[Token(Token = "0x6000C1B")]
	public Vector2 get_sizeDelta() { }

	[Address(RVA = "0x1A3E9E0", Offset = "0x1A3E9E0", Length = "0x44")]
	[Token(Token = "0x6000C30")]
	private static void get_sizeDelta_Injected(IntPtr _unity_self, out Vector2 ret) { }

	[Address(RVA = "0x1A3F074", Offset = "0x1A3F074", Length = "0xE0")]
	[Token(Token = "0x6000C23")]
	public void GetLocalCorners(Vector3[] fourCornersArray) { }

	[Address(RVA = "0x1A3F3FC", Offset = "0x1A3F3FC", Length = "0xE8")]
	[Token(Token = "0x6000C27")]
	private Vector2 GetParentSize() { }

	[Address(RVA = "0x1A3F154", Offset = "0x1A3F154", Length = "0x108")]
	[Token(Token = "0x6000C24")]
	public void GetWorldCorners(Vector3[] fourCornersArray) { }

	[Address(RVA = "0x1A3E32C", Offset = "0x1A3E32C", Length = "0xB8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C13")]
	public static void remove_reapplyDrivenProperties(ReapplyDrivenProperties value) { }

	[Address(RVA = "0x1A3F4E4", Offset = "0x1A3F4E4", Length = "0x6C")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000C26")]
	internal static void SendReapplyDrivenProperties(RectTransform driven) { }

	[Address(RVA = "0x1A3E898", Offset = "0x1A3E898", Length = "0x80")]
	[Token(Token = "0x6000C1A")]
	public void set_anchoredPosition(Vector2 value) { }

	[Address(RVA = "0x1A3E918", Offset = "0x1A3E918", Length = "0x44")]
	[Token(Token = "0x6000C2F")]
	private static void set_anchoredPosition_Injected(IntPtr _unity_self, in Vector2 value) { }

	[Address(RVA = "0x1A3EC74", Offset = "0x1A3EC74", Length = "0x30")]
	[Token(Token = "0x6000C1F")]
	public void set_anchoredPosition3D(Vector3 value) { }

	[Address(RVA = "0x1A3E70C", Offset = "0x1A3E70C", Length = "0x80")]
	[Token(Token = "0x6000C18")]
	public void set_anchorMax(Vector2 value) { }

	[Address(RVA = "0x1A3E78C", Offset = "0x1A3E78C", Length = "0x44")]
	[Token(Token = "0x6000C2D")]
	private static void set_anchorMax_Injected(IntPtr _unity_self, in Vector2 value) { }

	[Address(RVA = "0x1A3E580", Offset = "0x1A3E580", Length = "0x80")]
	[Token(Token = "0x6000C16")]
	public void set_anchorMin(Vector2 value) { }

	[Address(RVA = "0x1A3E600", Offset = "0x1A3E600", Length = "0x44")]
	[Token(Token = "0x6000C2B")]
	private static void set_anchorMin_Injected(IntPtr _unity_self, in Vector2 value) { }

	[Address(RVA = "0x1A3EEB8", Offset = "0x1A3EEB8", Length = "0xFC")]
	[Token(Token = "0x6000C21")]
	public void set_offsetMax(Vector2 value) { }

	[Address(RVA = "0x1A3EDC4", Offset = "0x1A3EDC4", Length = "0xF4")]
	[Token(Token = "0x6000C20")]
	public void set_offsetMin(Vector2 value) { }

	[Address(RVA = "0x1A3EBB0", Offset = "0x1A3EBB0", Length = "0x80")]
	[Token(Token = "0x6000C1E")]
	public void set_pivot(Vector2 value) { }

	[Address(RVA = "0x1A3EC30", Offset = "0x1A3EC30", Length = "0x44")]
	[Token(Token = "0x6000C33")]
	private static void set_pivot_Injected(IntPtr _unity_self, in Vector2 value) { }

	[Address(RVA = "0x1A3EFB4", Offset = "0x1A3EFB4", Length = "0x7C")]
	[Token(Token = "0x6000C22")]
	public void set_sendChildDimensionsChange(bool value) { }

	[Address(RVA = "0x1A3F030", Offset = "0x1A3F030", Length = "0x44")]
	[Token(Token = "0x6000C34")]
	private static void set_sendChildDimensionsChange_Injected(IntPtr _unity_self, bool value) { }

	[Address(RVA = "0x1A3EA24", Offset = "0x1A3EA24", Length = "0x80")]
	[Token(Token = "0x6000C1C")]
	public void set_sizeDelta(Vector2 value) { }

	[Address(RVA = "0x1A3EAA4", Offset = "0x1A3EAA4", Length = "0x44")]
	[Token(Token = "0x6000C31")]
	private static void set_sizeDelta_Injected(IntPtr _unity_self, in Vector2 value) { }

	[Address(RVA = "0x1A3F300", Offset = "0x1A3F300", Length = "0xFC")]
	[Token(Token = "0x6000C25")]
	public void SetSizeWithCurrentAnchors(Axis axis, float size) { }

}


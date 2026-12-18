namespace UnityEngine;

[NativeClass("UI::CanvasGroup")]
[NativeHeader("Modules/UI/CanvasGroup.h")]
[Token(Token = "0x2000003")]
public sealed class CanvasGroup : Behaviour, ICanvasRaycastFilter
{

	[NativeProperty("Alpha", False, TargetType::Function (0))]
	[Token(Token = "0x17000001")]
	public float alpha
	{
		[Address(RVA = "0x1CD52DC", Offset = "0x1CD52DC", Length = "0x78")]
		[Token(Token = "0x6000002")]
		 get { } //Length: 120
		[Address(RVA = "0x1CD5390", Offset = "0x1CD5390", Length = "0x88")]
		[Token(Token = "0x6000003")]
		 set { } //Length: 136
	}

	[NativeProperty("BlocksRaycasts", False, TargetType::Function (0))]
	[Token(Token = "0x17000003")]
	public bool blocksRaycasts
	{
		[Address(RVA = "0x1CD5518", Offset = "0x1CD5518", Length = "0x78")]
		[Token(Token = "0x6000005")]
		 get { } //Length: 120
	}

	[NativeProperty("IgnoreParentGroups", False, TargetType::Function (0))]
	[Token(Token = "0x17000004")]
	public bool ignoreParentGroups
	{
		[Address(RVA = "0x1CD55CC", Offset = "0x1CD55CC", Length = "0x78")]
		[Token(Token = "0x6000006")]
		 get { } //Length: 120
		[Address(RVA = "0x1CD5680", Offset = "0x1CD5680", Length = "0x80")]
		[Token(Token = "0x6000007")]
		 set { } //Length: 128
	}

	[NativeProperty("Interactable", False, TargetType::Function (0))]
	[Token(Token = "0x17000002")]
	public bool interactable
	{
		[Address(RVA = "0x1CD5464", Offset = "0x1CD5464", Length = "0x78")]
		[Token(Token = "0x6000004")]
		 get { } //Length: 120
	}

	[Address(RVA = "0x1CD5748", Offset = "0x1CD5748", Length = "0x8")]
	[Token(Token = "0x6000009")]
	public CanvasGroup() { }

	[Address(RVA = "0x1CD52DC", Offset = "0x1CD52DC", Length = "0x78")]
	[Token(Token = "0x6000002")]
	public float get_alpha() { }

	[Address(RVA = "0x1CD5354", Offset = "0x1CD5354", Length = "0x3C")]
	[Token(Token = "0x600000A")]
	private static float get_alpha_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1CD5518", Offset = "0x1CD5518", Length = "0x78")]
	[Token(Token = "0x6000005")]
	public bool get_blocksRaycasts() { }

	[Address(RVA = "0x1CD5590", Offset = "0x1CD5590", Length = "0x3C")]
	[Token(Token = "0x600000D")]
	private static bool get_blocksRaycasts_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1CD55CC", Offset = "0x1CD55CC", Length = "0x78")]
	[Token(Token = "0x6000006")]
	public bool get_ignoreParentGroups() { }

	[Address(RVA = "0x1CD5644", Offset = "0x1CD5644", Length = "0x3C")]
	[Token(Token = "0x600000E")]
	private static bool get_ignoreParentGroups_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1CD5464", Offset = "0x1CD5464", Length = "0x78")]
	[Token(Token = "0x6000004")]
	public bool get_interactable() { }

	[Address(RVA = "0x1CD54DC", Offset = "0x1CD54DC", Length = "0x3C")]
	[Token(Token = "0x600000C")]
	private static bool get_interactable_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1CD5744", Offset = "0x1CD5744", Length = "0x4")]
	[Token(Token = "0x6000008")]
	public override bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera) { }

	[Address(RVA = "0x1CD5390", Offset = "0x1CD5390", Length = "0x88")]
	[Token(Token = "0x6000003")]
	public void set_alpha(float value) { }

	[Address(RVA = "0x1CD5418", Offset = "0x1CD5418", Length = "0x4C")]
	[Token(Token = "0x600000B")]
	private static void set_alpha_Injected(IntPtr _unity_self, float value) { }

	[Address(RVA = "0x1CD5680", Offset = "0x1CD5680", Length = "0x80")]
	[Token(Token = "0x6000007")]
	public void set_ignoreParentGroups(bool value) { }

	[Address(RVA = "0x1CD5700", Offset = "0x1CD5700", Length = "0x44")]
	[Token(Token = "0x600000F")]
	private static void set_ignoreParentGroups_Injected(IntPtr _unity_self, bool value) { }

}


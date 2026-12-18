namespace UnityEngine;

[Token(Token = "0x200000B")]
internal class SendMouseEvents
{
	[Token(Token = "0x200000C")]
	private struct HitInfo
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000038")]
		public GameObject target; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000039")]
		public Camera camera; //Field offset: 0x8

		[Address(RVA = "0x1AA4194", Offset = "0x1AA4194", Length = "0xB4")]
		[Token(Token = "0x6000045")]
		public static bool Compare(HitInfo lhs, HitInfo rhs) { }

		[Address(RVA = "0x1AA40D4", Offset = "0x1AA40D4", Length = "0xA0")]
		[Token(Token = "0x6000044")]
		public static bool op_Implicit(HitInfo exists) { }

		[Address(RVA = "0x1AA4174", Offset = "0x1AA4174", Length = "0x20")]
		[Token(Token = "0x6000043")]
		public void SendMessage(string name) { }

	}

	[Token(Token = "0x400002F")]
	private static bool s_MouseUsed; //Field offset: 0x0
	[Token(Token = "0x4000030")]
	private static readonly HitInfo[] m_LastHit; //Field offset: 0x8
	[Token(Token = "0x4000031")]
	private static readonly HitInfo[] m_MouseDownHit; //Field offset: 0x10
	[Token(Token = "0x4000032")]
	private static readonly HitInfo[] m_CurrentHit; //Field offset: 0x18
	[Token(Token = "0x4000033")]
	private static Camera[] m_Cameras; //Field offset: 0x20
	[Token(Token = "0x4000034")]
	public static Func<KeyValuePair`2<Int32, Vector2>> s_GetMouseState; //Field offset: 0x28
	[Token(Token = "0x4000035")]
	private static Vector2 s_MousePosition; //Field offset: 0x30
	[Token(Token = "0x4000036")]
	private static bool s_MouseButtonPressedThisFrame; //Field offset: 0x38
	[Token(Token = "0x4000037")]
	private static bool s_MouseButtonIsPressed; //Field offset: 0x39

	[Address(RVA = "0x1AA4248", Offset = "0x1AA4248", Length = "0xAC")]
	[Token(Token = "0x6000042")]
	private static SendMouseEvents() { }

	[Address(RVA = "0x1AA3350", Offset = "0x1AA3350", Length = "0x92C")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000040")]
	private static void DoSendMouseEvents(int skipRTCameras) { }

	[Address(RVA = "0x1AA3C7C", Offset = "0x1AA3C7C", Length = "0x458")]
	[Token(Token = "0x6000041")]
	private static void SendEvents(int i, HitInfo hit) { }

	[Address(RVA = "0x1AA32F4", Offset = "0x1AA32F4", Length = "0x5C")]
	[RequiredByNativeCode]
	[Token(Token = "0x600003F")]
	private static void SetMouseMoved() { }

	[Address(RVA = "0x1AA2F9C", Offset = "0x1AA2F9C", Length = "0x358")]
	[Token(Token = "0x600003E")]
	private static void UpdateMouse() { }

}


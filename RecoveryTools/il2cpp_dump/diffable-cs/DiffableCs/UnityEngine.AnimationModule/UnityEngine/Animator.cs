namespace UnityEngine;

[NativeHeader("Modules/Animation/ScriptBindings/Animator.bindings.h")]
[NativeHeader("Modules/Animation/ScriptBindings/AnimatorControllerParameter.bindings.h")]
[NativeHeader("Modules/Animation/Animator.h")]
[Token(Token = "0x2000010")]
[UsedByNativeCode]
public class Animator : Behaviour
{

	[Token(Token = "0x1700000F")]
	public Avatar avatar
	{
		[Address(RVA = "0x19E5564", Offset = "0x19E5564", Length = "0x94")]
		[Token(Token = "0x6000046")]
		 get { } //Length: 148
	}

	[Token(Token = "0x1700000E")]
	public bool hasBoundPlayables
	{
		[Address(RVA = "0x19E5474", Offset = "0x19E5474", Length = "0x78")]
		[NativeMethod("HasBoundPlayables")]
		[Token(Token = "0x6000044")]
		 get { } //Length: 120
	}

	[Token(Token = "0x1700000B")]
	public bool hasRootMotion
	{
		[Address(RVA = "0x19E46C8", Offset = "0x19E46C8", Length = "0x78")]
		[NativeMethod("HasRootMotion")]
		[Token(Token = "0x6000037")]
		 get { } //Length: 120
	}

	[Token(Token = "0x1700000A")]
	public bool isHuman
	{
		[Address(RVA = "0x19E4614", Offset = "0x19E4614", Length = "0x78")]
		[NativeMethod("IsHuman")]
		[Token(Token = "0x6000036")]
		 get { } //Length: 120
	}

	[Token(Token = "0x1700000D")]
	public RuntimeAnimatorController runtimeAnimatorController
	{
		[Address(RVA = "0x19E53A4", Offset = "0x19E53A4", Length = "0x94")]
		[Token(Token = "0x6000043")]
		 get { } //Length: 148
	}

	[Token(Token = "0x1700000C")]
	public float speed
	{
		[Address(RVA = "0x19E4F3C", Offset = "0x19E4F3C", Length = "0x78")]
		[Token(Token = "0x600003E")]
		 get { } //Length: 120
		[Address(RVA = "0x19E4FF0", Offset = "0x19E4FF0", Length = "0x88")]
		[Token(Token = "0x600003F")]
		 set { } //Length: 136
	}

	[Address(RVA = "0x19E57FC", Offset = "0x19E57FC", Length = "0x8")]
	[Token(Token = "0x600004D")]
	public Animator() { }

	[Address(RVA = "0x19E5564", Offset = "0x19E5564", Length = "0x94")]
	[Token(Token = "0x6000046")]
	public Avatar get_avatar() { }

	[Address(RVA = "0x19E55F8", Offset = "0x19E55F8", Length = "0x3C")]
	[Token(Token = "0x6000056")]
	private static IntPtr get_avatar_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19E5474", Offset = "0x19E5474", Length = "0x78")]
	[NativeMethod("HasBoundPlayables")]
	[Token(Token = "0x6000044")]
	public bool get_hasBoundPlayables() { }

	[Address(RVA = "0x19E54EC", Offset = "0x19E54EC", Length = "0x3C")]
	[Token(Token = "0x6000054")]
	private static bool get_hasBoundPlayables_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19E46C8", Offset = "0x19E46C8", Length = "0x78")]
	[NativeMethod("HasRootMotion")]
	[Token(Token = "0x6000037")]
	public bool get_hasRootMotion() { }

	[Address(RVA = "0x19E4740", Offset = "0x19E4740", Length = "0x3C")]
	[Token(Token = "0x600004F")]
	private static bool get_hasRootMotion_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19E4614", Offset = "0x19E4614", Length = "0x78")]
	[NativeMethod("IsHuman")]
	[Token(Token = "0x6000036")]
	public bool get_isHuman() { }

	[Address(RVA = "0x19E468C", Offset = "0x19E468C", Length = "0x3C")]
	[Token(Token = "0x600004E")]
	private static bool get_isHuman_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19E53A4", Offset = "0x19E53A4", Length = "0x94")]
	[Token(Token = "0x6000043")]
	public RuntimeAnimatorController get_runtimeAnimatorController() { }

	[Address(RVA = "0x19E5438", Offset = "0x19E5438", Length = "0x3C")]
	[Token(Token = "0x6000053")]
	private static IntPtr get_runtimeAnimatorController_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19E4F3C", Offset = "0x19E4F3C", Length = "0x78")]
	[Token(Token = "0x600003E")]
	public float get_speed() { }

	[Address(RVA = "0x19E4FB4", Offset = "0x19E4FB4", Length = "0x3C")]
	[Token(Token = "0x6000050")]
	private static float get_speed_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19E50C4", Offset = "0x19E50C4", Length = "0x2C")]
	[Token(Token = "0x6000040")]
	public void Play(string stateName) { }

	[Address(RVA = "0x19E50F0", Offset = "0x19E50F0", Length = "0x40")]
	[Token(Token = "0x6000041")]
	public void Play(string stateName, int layer, float normalizedTime) { }

	[Address(RVA = "0x19E52A0", Offset = "0x19E52A0", Length = "0xA0")]
	[FreeFunction(Name = "AnimatorBindings::Play", HasExplicitThis = True)]
	[Token(Token = "0x6000042")]
	public void Play(int stateNameHash, int layer, float normalizedTime) { }

	[Address(RVA = "0x19E5340", Offset = "0x19E5340", Length = "0x64")]
	[Token(Token = "0x6000052")]
	private static void Play_Injected(IntPtr _unity_self, int stateNameHash, int layer, float normalizedTime) { }

	[Address(RVA = "0x19E4D9C", Offset = "0x19E4D9C", Length = "0x4")]
	[Token(Token = "0x600003D")]
	public void ResetTrigger(string name) { }

	[Address(RVA = "0x19E4DA0", Offset = "0x19E4DA0", Length = "0x19C")]
	[FreeFunction(Name = "AnimatorBindings::ResetTriggerString", HasExplicitThis = True)]
	[Token(Token = "0x600004C")]
	private void ResetTriggerString(string name) { }

	[Address(RVA = "0x19E57B8", Offset = "0x19E57B8", Length = "0x44")]
	[Token(Token = "0x600005C")]
	private static void ResetTriggerString_Injected(IntPtr _unity_self, ref ManagedSpanWrapper name) { }

	[Address(RVA = "0x19E4FF0", Offset = "0x19E4FF0", Length = "0x88")]
	[Token(Token = "0x600003F")]
	public void set_speed(float value) { }

	[Address(RVA = "0x19E5078", Offset = "0x19E5078", Length = "0x4C")]
	[Token(Token = "0x6000051")]
	private static void set_speed_Injected(IntPtr _unity_self, float value) { }

	[Address(RVA = "0x19E4AE4", Offset = "0x19E4AE4", Length = "0x4")]
	[Token(Token = "0x600003A")]
	public void SetBool(int id, bool value) { }

	[Address(RVA = "0x19E4930", Offset = "0x19E4930", Length = "0x4")]
	[Token(Token = "0x6000039")]
	public void SetBool(string name, bool value) { }

	[Address(RVA = "0x19E4AE8", Offset = "0x19E4AE8", Length = "0x90")]
	[FreeFunction(Name = "AnimatorBindings::SetBoolID", HasExplicitThis = True)]
	[Token(Token = "0x6000049")]
	private void SetBoolID(int id, bool value) { }

	[Address(RVA = "0x19E56DC", Offset = "0x19E56DC", Length = "0x54")]
	[Token(Token = "0x6000059")]
	private static void SetBoolID_Injected(IntPtr _unity_self, int id, bool value) { }

	[Address(RVA = "0x19E4934", Offset = "0x19E4934", Length = "0x1B0")]
	[FreeFunction(Name = "AnimatorBindings::SetBoolString", HasExplicitThis = True)]
	[Token(Token = "0x6000048")]
	private void SetBoolString(string name, bool value) { }

	[Address(RVA = "0x19E5688", Offset = "0x19E5688", Length = "0x54")]
	[Token(Token = "0x6000058")]
	private static void SetBoolString_Injected(IntPtr _unity_self, ref ManagedSpanWrapper name, bool value) { }

	[Address(RVA = "0x19E477C", Offset = "0x19E477C", Length = "0x4")]
	[Token(Token = "0x6000038")]
	public void SetFloat(string name, float value) { }

	[Address(RVA = "0x19E4780", Offset = "0x19E4780", Length = "0x1B0")]
	[FreeFunction(Name = "AnimatorBindings::SetFloatString", HasExplicitThis = True)]
	[Token(Token = "0x6000047")]
	private void SetFloatString(string name, float value) { }

	[Address(RVA = "0x19E5634", Offset = "0x19E5634", Length = "0x54")]
	[Token(Token = "0x6000057")]
	private static void SetFloatString_Injected(IntPtr _unity_self, ref ManagedSpanWrapper name, float value) { }

	[Address(RVA = "0x19E4D18", Offset = "0x19E4D18", Length = "0x4")]
	[Token(Token = "0x600003C")]
	public void SetTrigger(int id) { }

	[Address(RVA = "0x19E4B78", Offset = "0x19E4B78", Length = "0x4")]
	[Token(Token = "0x600003B")]
	public void SetTrigger(string name) { }

	[Address(RVA = "0x19E4D1C", Offset = "0x19E4D1C", Length = "0x80")]
	[FreeFunction(Name = "AnimatorBindings::SetTriggerID", HasExplicitThis = True)]
	[Token(Token = "0x600004B")]
	private void SetTriggerID(int id) { }

	[Address(RVA = "0x19E5774", Offset = "0x19E5774", Length = "0x44")]
	[Token(Token = "0x600005B")]
	private static void SetTriggerID_Injected(IntPtr _unity_self, int id) { }

	[Address(RVA = "0x19E4B7C", Offset = "0x19E4B7C", Length = "0x19C")]
	[FreeFunction(Name = "AnimatorBindings::SetTriggerString", HasExplicitThis = True)]
	[Token(Token = "0x600004A")]
	private void SetTriggerString(string name) { }

	[Address(RVA = "0x19E5730", Offset = "0x19E5730", Length = "0x44")]
	[Token(Token = "0x600005A")]
	private static void SetTriggerString_Injected(IntPtr _unity_self, ref ManagedSpanWrapper name) { }

	[Address(RVA = "0x19E5130", Offset = "0x19E5130", Length = "0x170")]
	[NativeMethod(Name = "ScriptingStringToCRC32", IsThreadSafe = True)]
	[Token(Token = "0x6000045")]
	public static int StringToHash(string name) { }

	[Address(RVA = "0x19E5528", Offset = "0x19E5528", Length = "0x3C")]
	[Token(Token = "0x6000055")]
	private static int StringToHash_Injected(ref ManagedSpanWrapper name) { }

}


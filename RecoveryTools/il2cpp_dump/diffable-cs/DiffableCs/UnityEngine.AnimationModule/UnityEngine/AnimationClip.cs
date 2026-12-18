namespace UnityEngine;

[NativeHeader("Modules/Animation/ScriptBindings/AnimationClip.bindings.h")]
[NativeType("Modules/Animation/AnimationClip.h")]
[Token(Token = "0x200000A")]
public sealed class AnimationClip : Motion
{

	[Token(Token = "0x17000005")]
	public bool empty
	{
		[Address(RVA = "0x19E4290", Offset = "0x19E4290", Length = "0x78")]
		[NativeMethod("IsEmpty")]
		[Token(Token = "0x6000025")]
		 get { } //Length: 120
	}

	[NativeProperty("SampleRate", False, TargetType::Function (0))]
	[Token(Token = "0x17000003")]
	public float frameRate
	{
		[Address(RVA = "0x19E3F90", Offset = "0x19E3F90", Length = "0x78")]
		[Token(Token = "0x6000021")]
		 get { } //Length: 120
		[Address(RVA = "0x19E4044", Offset = "0x19E4044", Length = "0x88")]
		[Token(Token = "0x6000022")]
		 set { } //Length: 136
	}

	[Token(Token = "0x17000006")]
	public bool hasGenericRootTransform
	{
		[Address(RVA = "0x19E4344", Offset = "0x19E4344", Length = "0x78")]
		[NativeMethod("HasGenericRootTransform")]
		[Token(Token = "0x6000026")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000007")]
	public bool hasMotionCurves
	{
		[Address(RVA = "0x19E43F8", Offset = "0x19E43F8", Length = "0x78")]
		[NativeMethod("HasMotionCurves")]
		[Token(Token = "0x6000027")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000008")]
	public bool hasRootCurves
	{
		[Address(RVA = "0x19E44AC", Offset = "0x19E44AC", Length = "0x78")]
		[NativeMethod("HasRootCurves")]
		[Token(Token = "0x6000028")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000009")]
	internal bool hasRootMotion
	{
		[Address(RVA = "0x19E4560", Offset = "0x19E4560", Length = "0x78")]
		[FreeFunction(Name = "AnimationClipBindings::Internal_GetHasRootMotion", HasExplicitThis = True)]
		[Token(Token = "0x6000029")]
		internal get { } //Length: 120
	}

	[Token(Token = "0x17000004")]
	public bool legacy
	{
		[Address(RVA = "0x19E4118", Offset = "0x19E4118", Length = "0x78")]
		[NativeMethod("IsLegacy")]
		[Token(Token = "0x6000023")]
		 get { } //Length: 120
		[Address(RVA = "0x19E41CC", Offset = "0x19E41CC", Length = "0x80")]
		[NativeMethod("SetLegacy")]
		[Token(Token = "0x6000024")]
		 set { } //Length: 128
	}

	[NativeProperty("Length", False, TargetType::Function (0))]
	[Token(Token = "0x17000002")]
	public float length
	{
		[Address(RVA = "0x19E3EDC", Offset = "0x19E3EDC", Length = "0x78")]
		[Token(Token = "0x6000020")]
		 get { } //Length: 120
	}

	[Address(RVA = "0x19E3E08", Offset = "0x19E3E08", Length = "0x40")]
	[Token(Token = "0x600001E")]
	public AnimationClip() { }

	[Address(RVA = "0x19E4290", Offset = "0x19E4290", Length = "0x78")]
	[NativeMethod("IsEmpty")]
	[Token(Token = "0x6000025")]
	public bool get_empty() { }

	[Address(RVA = "0x19E4308", Offset = "0x19E4308", Length = "0x3C")]
	[Token(Token = "0x600002F")]
	private static bool get_empty_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19E3F90", Offset = "0x19E3F90", Length = "0x78")]
	[Token(Token = "0x6000021")]
	public float get_frameRate() { }

	[Address(RVA = "0x19E4008", Offset = "0x19E4008", Length = "0x3C")]
	[Token(Token = "0x600002B")]
	private static float get_frameRate_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19E4344", Offset = "0x19E4344", Length = "0x78")]
	[NativeMethod("HasGenericRootTransform")]
	[Token(Token = "0x6000026")]
	public bool get_hasGenericRootTransform() { }

	[Address(RVA = "0x19E43BC", Offset = "0x19E43BC", Length = "0x3C")]
	[Token(Token = "0x6000030")]
	private static bool get_hasGenericRootTransform_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19E43F8", Offset = "0x19E43F8", Length = "0x78")]
	[NativeMethod("HasMotionCurves")]
	[Token(Token = "0x6000027")]
	public bool get_hasMotionCurves() { }

	[Address(RVA = "0x19E4470", Offset = "0x19E4470", Length = "0x3C")]
	[Token(Token = "0x6000031")]
	private static bool get_hasMotionCurves_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19E44AC", Offset = "0x19E44AC", Length = "0x78")]
	[NativeMethod("HasRootCurves")]
	[Token(Token = "0x6000028")]
	public bool get_hasRootCurves() { }

	[Address(RVA = "0x19E4524", Offset = "0x19E4524", Length = "0x3C")]
	[Token(Token = "0x6000032")]
	private static bool get_hasRootCurves_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19E4560", Offset = "0x19E4560", Length = "0x78")]
	[FreeFunction(Name = "AnimationClipBindings::Internal_GetHasRootMotion", HasExplicitThis = True)]
	[Token(Token = "0x6000029")]
	internal bool get_hasRootMotion() { }

	[Address(RVA = "0x19E45D8", Offset = "0x19E45D8", Length = "0x3C")]
	[Token(Token = "0x6000033")]
	private static bool get_hasRootMotion_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19E4118", Offset = "0x19E4118", Length = "0x78")]
	[NativeMethod("IsLegacy")]
	[Token(Token = "0x6000023")]
	public bool get_legacy() { }

	[Address(RVA = "0x19E4190", Offset = "0x19E4190", Length = "0x3C")]
	[Token(Token = "0x600002D")]
	private static bool get_legacy_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19E3EDC", Offset = "0x19E3EDC", Length = "0x78")]
	[Token(Token = "0x6000020")]
	public float get_length() { }

	[Address(RVA = "0x19E3F54", Offset = "0x19E3F54", Length = "0x3C")]
	[Token(Token = "0x600002A")]
	private static float get_length_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19E3EA0", Offset = "0x19E3EA0", Length = "0x3C")]
	[FreeFunction("AnimationClipBindings::Internal_CreateAnimationClip")]
	[Token(Token = "0x600001F")]
	private static void Internal_CreateAnimationClip(AnimationClip self) { }

	[Address(RVA = "0x19E4044", Offset = "0x19E4044", Length = "0x88")]
	[Token(Token = "0x6000022")]
	public void set_frameRate(float value) { }

	[Address(RVA = "0x19E40CC", Offset = "0x19E40CC", Length = "0x4C")]
	[Token(Token = "0x600002C")]
	private static void set_frameRate_Injected(IntPtr _unity_self, float value) { }

	[Address(RVA = "0x19E41CC", Offset = "0x19E41CC", Length = "0x80")]
	[NativeMethod("SetLegacy")]
	[Token(Token = "0x6000024")]
	public void set_legacy(bool value) { }

	[Address(RVA = "0x19E424C", Offset = "0x19E424C", Length = "0x44")]
	[Token(Token = "0x600002E")]
	private static void set_legacy_Injected(IntPtr _unity_self, bool value) { }

}


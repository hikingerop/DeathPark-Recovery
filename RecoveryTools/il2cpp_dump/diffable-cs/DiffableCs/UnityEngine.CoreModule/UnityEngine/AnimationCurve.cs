namespace UnityEngine;

[DefaultMember("Item")]
[NativeHeader("Runtime/Math/AnimationCurve.bindings.h")]
[RequiredByNativeCode]
[Token(Token = "0x2000083")]
public class AnimationCurve : IEquatable<AnimationCurve>
{
	[Token(Token = "0x2000084")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x19F3850", Offset = "0x19F3850", Length = "0x14")]
		[Token(Token = "0x60001AC")]
		public static IntPtr ConvertToNative(AnimationCurve animationCurve) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400012F")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.ParticleSystemModule"})]
	internal IntPtr m_Ptr; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000130")]
	private bool m_RequiresNativeCleanup; //Field offset: 0x18

	[Token(Token = "0x1700003D")]
	public Keyframe Item
	{
		[Address(RVA = "0x19F3084", Offset = "0x19F3084", Length = "0x30")]
		[Token(Token = "0x600018E")]
		 get { } //Length: 48
	}

	[Token(Token = "0x1700003C")]
	public Keyframe[] keys
	{
		[Address(RVA = "0x19F2AD8", Offset = "0x19F2AD8", Length = "0x4")]
		[Token(Token = "0x6000186")]
		 get { } //Length: 4
		[Address(RVA = "0x19F2C24", Offset = "0x19F2C24", Length = "0x4")]
		[Token(Token = "0x6000187")]
		 set { } //Length: 4
	}

	[Token(Token = "0x1700003E")]
	public int length
	{
		[Address(RVA = "0x19F3144", Offset = "0x19F3144", Length = "0x50")]
		[NativeMethod("GetKeyCount", IsThreadSafe = True)]
		[Token(Token = "0x600018F")]
		 get { } //Length: 80
	}

	[Address(RVA = "0x19F3694", Offset = "0x19F3694", Length = "0x30")]
	[Token(Token = "0x6000199")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.ParticleSystemModule"})]
	internal AnimationCurve(IntPtr ptr, bool ownMemory) { }

	[Address(RVA = "0x19F3668", Offset = "0x19F3668", Length = "0x2C")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000198")]
	public AnimationCurve() { }

	[Address(RVA = "0x19F351C", Offset = "0x19F351C", Length = "0x38")]
	[Token(Token = "0x6000197")]
	public AnimationCurve(Keyframe[] keys) { }

	[Address(RVA = "0x19F2DD8", Offset = "0x19F2DD8", Length = "0x2C")]
	[Token(Token = "0x6000189")]
	public int AddKey(Keyframe key) { }

	[Address(RVA = "0x19F2D1C", Offset = "0x19F2D1C", Length = "0x68")]
	[FreeFunction("AnimationCurveBindings::AddKeySmoothTangents", HasExplicitThis = True, IsThreadSafe = True)]
	[Token(Token = "0x6000188")]
	public int AddKey(float time, float value) { }

	[Address(RVA = "0x19F2D84", Offset = "0x19F2D84", Length = "0x54")]
	[Token(Token = "0x60001A1")]
	private static int AddKey_Injected(IntPtr _unity_self, float time, float value) { }

	[Address(RVA = "0x19F2E04", Offset = "0x19F2E04", Length = "0x58")]
	[NativeMethod("AddKey", IsThreadSafe = True)]
	[Token(Token = "0x600018A")]
	private int AddKey_Internal(Keyframe key) { }

	[Address(RVA = "0x19F2E5C", Offset = "0x19F2E5C", Length = "0x44")]
	[Token(Token = "0x60001A2")]
	private static int AddKey_Internal_Injected(IntPtr _unity_self, in Keyframe key) { }

	[Address(RVA = "0x19F2F5C", Offset = "0x19F2F5C", Length = "0x50")]
	[FreeFunction("AnimationCurveBindings::ClearKeys", HasExplicitThis = True, IsThreadSafe = True)]
	[Token(Token = "0x600018C")]
	public void ClearKeys() { }

	[Address(RVA = "0x19F2FAC", Offset = "0x19F2FAC", Length = "0x3C")]
	[Token(Token = "0x60001A4")]
	private static void ClearKeys_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F383C", Offset = "0x19F383C", Length = "0x14")]
	[Token(Token = "0x600019C")]
	public void CopyFrom(AnimationCurve other) { }

	[Address(RVA = "0x19F3554", Offset = "0x19F3554", Length = "0x114")]
	[Token(Token = "0x6000196")]
	public static AnimationCurve EaseInOut(float timeStart, float valueStart, float timeEnd, float valueEnd) { }

	[Address(RVA = "0x19F37C4", Offset = "0x19F37C4", Length = "0x78")]
	[Token(Token = "0x600019B")]
	public override bool Equals(AnimationCurve other) { }

	[Address(RVA = "0x19F36C4", Offset = "0x19F36C4", Length = "0x100")]
	[Token(Token = "0x600019A")]
	public virtual bool Equals(object o) { }

	[Address(RVA = "0x19F2A2C", Offset = "0x19F2A2C", Length = "0x60")]
	[ThreadSafe]
	[Token(Token = "0x6000185")]
	public float Evaluate(float time) { }

	[Address(RVA = "0x19F2A8C", Offset = "0x19F2A8C", Length = "0x4C")]
	[Token(Token = "0x60001A0")]
	private static float Evaluate_Injected(IntPtr _unity_self, float time) { }

	[Address(RVA = "0x19F2970", Offset = "0x19F2970", Length = "0xBC")]
	[Token(Token = "0x6000184")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x19F3084", Offset = "0x19F3084", Length = "0x30")]
	[Token(Token = "0x600018E")]
	public Keyframe get_Item(int index) { }

	[Address(RVA = "0x19F2AD8", Offset = "0x19F2AD8", Length = "0x4")]
	[Token(Token = "0x6000186")]
	public Keyframe[] get_keys() { }

	[Address(RVA = "0x19F3144", Offset = "0x19F3144", Length = "0x50")]
	[NativeMethod("GetKeyCount", IsThreadSafe = True)]
	[Token(Token = "0x600018F")]
	public int get_length() { }

	[Address(RVA = "0x19F3194", Offset = "0x19F3194", Length = "0x3C")]
	[Token(Token = "0x60001A6")]
	private static int get_length_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F32AC", Offset = "0x19F32AC", Length = "0x50")]
	[FreeFunction("AnimationCurveBindings::GetHashCode", HasExplicitThis = True, IsThreadSafe = True)]
	[Token(Token = "0x6000193")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x19F32FC", Offset = "0x19F32FC", Length = "0x3C")]
	[Token(Token = "0x60001AA")]
	private static int GetHashCode_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F30B4", Offset = "0x19F30B4", Length = "0x90")]
	[FreeFunction("AnimationCurveBindings::GetKey", HasExplicitThis = True, IsThreadSafe = True)]
	[NativeThrows]
	[Token(Token = "0x6000191")]
	private Keyframe GetKey(int index) { }

	[Address(RVA = "0x19F3214", Offset = "0x19F3214", Length = "0x54")]
	[Token(Token = "0x60001A8")]
	private static void GetKey_Injected(IntPtr _unity_self, int index, out Keyframe ret) { }

	[Address(RVA = "0x19F2ADC", Offset = "0x19F2ADC", Length = "0x148")]
	[FreeFunction("AnimationCurveBindings::GetKeys", HasExplicitThis = True, IsThreadSafe = True)]
	[Token(Token = "0x6000192")]
	private Keyframe[] GetKeys() { }

	[Address(RVA = "0x19F3268", Offset = "0x19F3268", Length = "0x44")]
	[Token(Token = "0x60001A9")]
	private static void GetKeys_Injected(IntPtr _unity_self, out BlittableArrayWrapper ret) { }

	[Address(RVA = "0x19F28D4", Offset = "0x19F28D4", Length = "0x58")]
	[FreeFunction("AnimationCurveBindings::Internal_CopyFrom", HasExplicitThis = True, IsThreadSafe = True)]
	[Token(Token = "0x6000183")]
	private void Internal_CopyFrom(IntPtr other) { }

	[Address(RVA = "0x19F292C", Offset = "0x19F292C", Length = "0x44")]
	[Token(Token = "0x600019F")]
	private static void Internal_CopyFrom_Injected(IntPtr _unity_self, IntPtr other) { }

	[Address(RVA = "0x19F272C", Offset = "0x19F272C", Length = "0xD0")]
	[FreeFunction("AnimationCurveBindings::Internal_Create", IsThreadSafe = True)]
	[Token(Token = "0x6000181")]
	private static IntPtr Internal_Create(Keyframe[] keys) { }

	[Address(RVA = "0x19F27FC", Offset = "0x19F27FC", Length = "0x3C")]
	[Token(Token = "0x600019D")]
	private static IntPtr Internal_Create_Injected(ref ManagedSpanWrapper keys) { }

	[Address(RVA = "0x19F26F0", Offset = "0x19F26F0", Length = "0x3C")]
	[FreeFunction("AnimationCurveBindings::Internal_Destroy", IsThreadSafe = True)]
	[Token(Token = "0x6000180")]
	private static void Internal_Destroy(IntPtr ptr) { }

	[Address(RVA = "0x19F2838", Offset = "0x19F2838", Length = "0x58")]
	[FreeFunction("AnimationCurveBindings::Internal_Equals", HasExplicitThis = True, IsThreadSafe = True)]
	[Token(Token = "0x6000182")]
	private bool Internal_Equals(IntPtr other) { }

	[Address(RVA = "0x19F2890", Offset = "0x19F2890", Length = "0x44")]
	[Token(Token = "0x600019E")]
	private static bool Internal_Equals_Injected(IntPtr _unity_self, IntPtr other) { }

	[Address(RVA = "0x19F33F4", Offset = "0x19F33F4", Length = "0x128")]
	[Token(Token = "0x6000195")]
	public static AnimationCurve Linear(float timeStart, float valueStart, float timeEnd, float valueEnd) { }

	[Address(RVA = "0x19F2EA0", Offset = "0x19F2EA0", Length = "0x68")]
	[FreeFunction("AnimationCurveBindings::MoveKey", HasExplicitThis = True, IsThreadSafe = True)]
	[NativeThrows]
	[Token(Token = "0x600018B")]
	public int MoveKey(int index, Keyframe key) { }

	[Address(RVA = "0x19F2F08", Offset = "0x19F2F08", Length = "0x54")]
	[Token(Token = "0x60001A3")]
	private static int MoveKey_Injected(IntPtr _unity_self, int index, in Keyframe key) { }

	[Address(RVA = "0x19F2FE8", Offset = "0x19F2FE8", Length = "0x58")]
	[FreeFunction("AnimationCurveBindings::RemoveKey", HasExplicitThis = True, IsThreadSafe = True)]
	[NativeThrows]
	[Token(Token = "0x600018D")]
	public void RemoveKey(int index) { }

	[Address(RVA = "0x19F3040", Offset = "0x19F3040", Length = "0x44")]
	[Token(Token = "0x60001A5")]
	private static void RemoveKey_Injected(IntPtr _unity_self, int index) { }

	[Address(RVA = "0x19F2C24", Offset = "0x19F2C24", Length = "0x4")]
	[Token(Token = "0x6000187")]
	public void set_keys(Keyframe[] value) { }

	[Address(RVA = "0x19F2C28", Offset = "0x19F2C28", Length = "0xF4")]
	[FreeFunction("AnimationCurveBindings::SetKeys", HasExplicitThis = True, IsThreadSafe = True)]
	[Token(Token = "0x6000190")]
	private void SetKeys(Keyframe[] keys) { }

	[Address(RVA = "0x19F31D0", Offset = "0x19F31D0", Length = "0x44")]
	[Token(Token = "0x60001A7")]
	private static void SetKeys_Injected(IntPtr _unity_self, ref ManagedSpanWrapper keys) { }

	[Address(RVA = "0x19F3338", Offset = "0x19F3338", Length = "0x68")]
	[FreeFunction("AnimationCurveBindings::SmoothTangents", HasExplicitThis = True, IsThreadSafe = True)]
	[NativeThrows]
	[Token(Token = "0x6000194")]
	public void SmoothTangents(int index, float weight) { }

	[Address(RVA = "0x19F33A0", Offset = "0x19F33A0", Length = "0x54")]
	[Token(Token = "0x60001AB")]
	private static void SmoothTangents_Injected(IntPtr _unity_self, int index, float weight) { }

}


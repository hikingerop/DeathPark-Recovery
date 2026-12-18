namespace UnityEngine.VFX;

[NativeHeader("Modules/VFX/Public/ScriptBindings/VisualEffectBindings.h")]
[NativeHeader("Modules/VFX/Public/VisualEffect.h")]
[RequireComponent(typeof(Transform))]
[Token(Token = "0x200000E")]
public class VisualEffect : Behaviour
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400001B")]
	private VFXEventAttribute m_cachedEventAttribute; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400001C")]
	public Action<VFXOutputEventArgs> outputEventReceived; //Field offset: 0x20

	[Token(Token = "0x17000001")]
	public VisualEffectAsset visualEffectAsset
	{
		[Address(RVA = "0x1D180C4", Offset = "0x1D180C4", Length = "0x94")]
		[Token(Token = "0x6000021")]
		 get { } //Length: 148
	}

	[Address(RVA = "0x1D18194", Offset = "0x1D18194", Length = "0x8C")]
	[Token(Token = "0x6000022")]
	public VFXEventAttribute CreateVFXEventAttribute() { }

	[Address(RVA = "0x1D180C4", Offset = "0x1D180C4", Length = "0x94")]
	[Token(Token = "0x6000021")]
	public VisualEffectAsset get_visualEffectAsset() { }

	[Address(RVA = "0x1D18158", Offset = "0x1D18158", Length = "0x3C")]
	[Token(Token = "0x6000025")]
	private static IntPtr get_visualEffectAsset_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1D18220", Offset = "0x1D18220", Length = "0x3C")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000023")]
	private static VFXEventAttribute InvokeGetCachedEventAttributeForOutputEvent_Internal(VisualEffect source) { }

	[Address(RVA = "0x1D1825C", Offset = "0x1D1825C", Length = "0x44")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000024")]
	private static void InvokeOutputEventReceived_Internal(VisualEffect source, int eventNameId) { }

}


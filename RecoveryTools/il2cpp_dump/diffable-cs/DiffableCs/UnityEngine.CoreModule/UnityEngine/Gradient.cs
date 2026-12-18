namespace UnityEngine;

[NativeHeader("Runtime/Export/Math/Gradient.bindings.h")]
[RequiredByNativeCode]
[Token(Token = "0x2000124")]
public class Gradient : IEquatable<Gradient>
{
	[Token(Token = "0x2000125")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1A202A0", Offset = "0x1A202A0", Length = "0x14")]
		[Token(Token = "0x60007D0")]
		public static IntPtr ConvertToNative(Gradient graident) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004FF")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.ParticleSystemModule"})]
	internal IntPtr m_Ptr; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000500")]
	private bool m_RequiresNativeCleanup; //Field offset: 0x18

	[Token(Token = "0x17000166")]
	public GradientAlphaKey[] alphaKeys
	{
		[Address(RVA = "0x1A1FB74", Offset = "0x1A1FB74", Length = "0x148")]
		[FreeFunction("Gradient_Bindings::GetAlphaKeys", IsThreadSafe = True, HasExplicitThis = True)]
		[Token(Token = "0x60007BD")]
		 get { } //Length: 328
	}

	[Token(Token = "0x17000165")]
	public GradientColorKey[] colorKeys
	{
		[Address(RVA = "0x1A1F9E8", Offset = "0x1A1F9E8", Length = "0x148")]
		[FreeFunction("Gradient_Bindings::GetColorKeys", IsThreadSafe = True, HasExplicitThis = True)]
		[Token(Token = "0x60007BC")]
		 get { } //Length: 328
	}

	[NativeProperty(IsThreadSafe = True)]
	[Token(Token = "0x17000168")]
	public ColorSpace colorSpace
	{
		[Address(RVA = "0x1A1FE28", Offset = "0x1A1FE28", Length = "0x50")]
		[Token(Token = "0x60007C0")]
		 get { } //Length: 80
		[Address(RVA = "0x1A1FEB4", Offset = "0x1A1FEB4", Length = "0x58")]
		[Token(Token = "0x60007C1")]
		 set { } //Length: 88
	}

	[NativeProperty(IsThreadSafe = True)]
	[Token(Token = "0x17000167")]
	public GradientMode mode
	{
		[Address(RVA = "0x1A1FD00", Offset = "0x1A1FD00", Length = "0x50")]
		[Token(Token = "0x60007BE")]
		 get { } //Length: 80
		[Address(RVA = "0x1A1FD8C", Offset = "0x1A1FD8C", Length = "0x58")]
		[Token(Token = "0x60007BF")]
		 set { } //Length: 88
	}

	[Address(RVA = "0x1A1F814", Offset = "0x1A1F814", Length = "0x4C")]
	[RequiredByNativeCode]
	[Token(Token = "0x60007B8")]
	public Gradient() { }

	[Address(RVA = "0x1A1F860", Offset = "0x1A1F860", Length = "0x2C")]
	[Token(Token = "0x60007B9")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.ParticleSystemModule"})]
	internal Gradient(IntPtr ptr) { }

	[Address(RVA = "0x1A1F6EC", Offset = "0x1A1F6EC", Length = "0x50")]
	[FreeFunction(Name = "Gradient_Bindings::Cleanup", IsThreadSafe = True, HasExplicitThis = True)]
	[Token(Token = "0x60007B6")]
	private void Cleanup() { }

	[Address(RVA = "0x1A1F73C", Offset = "0x1A1F73C", Length = "0x3C")]
	[Token(Token = "0x60007C6")]
	private static void Cleanup_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A2021C", Offset = "0x1A2021C", Length = "0x78")]
	[Token(Token = "0x60007C4")]
	public override bool Equals(Gradient other) { }

	[Address(RVA = "0x1A2011C", Offset = "0x1A2011C", Length = "0x100")]
	[Token(Token = "0x60007C3")]
	public virtual bool Equals(object o) { }

	[Address(RVA = "0x1A1F918", Offset = "0x1A1F918", Length = "0x7C")]
	[FreeFunction(Name = "Gradient_Bindings::Evaluate", IsThreadSafe = True, HasExplicitThis = True)]
	[Token(Token = "0x60007BB")]
	public Color Evaluate(float time) { }

	[Address(RVA = "0x1A1F994", Offset = "0x1A1F994", Length = "0x54")]
	[Token(Token = "0x60007C8")]
	private static void Evaluate_Injected(IntPtr _unity_self, float time, out Color ret) { }

	[Address(RVA = "0x1A1F88C", Offset = "0x1A1F88C", Length = "0x8C")]
	[Token(Token = "0x60007BA")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1A1FB74", Offset = "0x1A1FB74", Length = "0x148")]
	[FreeFunction("Gradient_Bindings::GetAlphaKeys", IsThreadSafe = True, HasExplicitThis = True)]
	[Token(Token = "0x60007BD")]
	public GradientAlphaKey[] get_alphaKeys() { }

	[Address(RVA = "0x1A1FCBC", Offset = "0x1A1FCBC", Length = "0x44")]
	[Token(Token = "0x60007CA")]
	private static void get_alphaKeys_Injected(IntPtr _unity_self, out BlittableArrayWrapper ret) { }

	[Address(RVA = "0x1A1F9E8", Offset = "0x1A1F9E8", Length = "0x148")]
	[FreeFunction("Gradient_Bindings::GetColorKeys", IsThreadSafe = True, HasExplicitThis = True)]
	[Token(Token = "0x60007BC")]
	public GradientColorKey[] get_colorKeys() { }

	[Address(RVA = "0x1A1FB30", Offset = "0x1A1FB30", Length = "0x44")]
	[Token(Token = "0x60007C9")]
	private static void get_colorKeys_Injected(IntPtr _unity_self, out BlittableArrayWrapper ret) { }

	[Address(RVA = "0x1A1FE28", Offset = "0x1A1FE28", Length = "0x50")]
	[Token(Token = "0x60007C0")]
	public ColorSpace get_colorSpace() { }

	[Address(RVA = "0x1A1FE78", Offset = "0x1A1FE78", Length = "0x3C")]
	[Token(Token = "0x60007CD")]
	private static ColorSpace get_colorSpace_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A1FD00", Offset = "0x1A1FD00", Length = "0x50")]
	[Token(Token = "0x60007BE")]
	public GradientMode get_mode() { }

	[Address(RVA = "0x1A1FD50", Offset = "0x1A1FD50", Length = "0x3C")]
	[Token(Token = "0x60007CB")]
	private static GradientMode get_mode_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A20294", Offset = "0x1A20294", Length = "0xC")]
	[Token(Token = "0x60007C5")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A1F6C4", Offset = "0x1A1F6C4", Length = "0x28")]
	[FreeFunction(Name = "Gradient_Bindings::Init", IsThreadSafe = True)]
	[Token(Token = "0x60007B5")]
	private static IntPtr Init() { }

	[Address(RVA = "0x1A1F778", Offset = "0x1A1F778", Length = "0x58")]
	[FreeFunction("Gradient_Bindings::Internal_Equals", IsThreadSafe = True, HasExplicitThis = True)]
	[Token(Token = "0x60007B7")]
	private bool Internal_Equals(IntPtr other) { }

	[Address(RVA = "0x1A1F7D0", Offset = "0x1A1F7D0", Length = "0x44")]
	[Token(Token = "0x60007C7")]
	private static bool Internal_Equals_Injected(IntPtr _unity_self, IntPtr other) { }

	[Address(RVA = "0x1A1FEB4", Offset = "0x1A1FEB4", Length = "0x58")]
	[Token(Token = "0x60007C1")]
	public void set_colorSpace(ColorSpace value) { }

	[Address(RVA = "0x1A1FF0C", Offset = "0x1A1FF0C", Length = "0x44")]
	[Token(Token = "0x60007CE")]
	private static void set_colorSpace_Injected(IntPtr _unity_self, ColorSpace value) { }

	[Address(RVA = "0x1A1FD8C", Offset = "0x1A1FD8C", Length = "0x58")]
	[Token(Token = "0x60007BF")]
	public void set_mode(GradientMode value) { }

	[Address(RVA = "0x1A1FDE4", Offset = "0x1A1FDE4", Length = "0x44")]
	[Token(Token = "0x60007CC")]
	private static void set_mode_Injected(IntPtr _unity_self, GradientMode value) { }

	[Address(RVA = "0x1A1FF50", Offset = "0x1A1FF50", Length = "0x178")]
	[FreeFunction(Name = "Gradient_Bindings::SetKeys", IsThreadSafe = True, HasExplicitThis = True)]
	[Token(Token = "0x60007C2")]
	public void SetKeys(GradientColorKey[] colorKeys, GradientAlphaKey[] alphaKeys) { }

	[Address(RVA = "0x1A200C8", Offset = "0x1A200C8", Length = "0x54")]
	[Token(Token = "0x60007CF")]
	private static void SetKeys_Injected(IntPtr _unity_self, ref ManagedSpanWrapper colorKeys, ref ManagedSpanWrapper alphaKeys) { }

}


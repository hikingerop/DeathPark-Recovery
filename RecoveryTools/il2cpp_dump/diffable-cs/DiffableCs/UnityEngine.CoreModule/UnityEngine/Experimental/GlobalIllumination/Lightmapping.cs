namespace UnityEngine.Experimental.GlobalIllumination;

[Token(Token = "0x200037B")]
public static class Lightmapping
{
	[CompilerGenerated]
	[Token(Token = "0x200037D")]
	private sealed class <>c
	{
		[Token(Token = "0x4000BD1")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1A6F398", Offset = "0x1A6F398", Length = "0x5C")]
		[Token(Token = "0x60012D7")]
		private static <>c() { }

		[Address(RVA = "0x1A6F3F4", Offset = "0x1A6F3F4", Length = "0x8")]
		[Token(Token = "0x60012D8")]
		public <>c() { }

		[Address(RVA = "0x1A6F3FC", Offset = "0x1A6F3FC", Length = "0x460")]
		[Token(Token = "0x60012D9")]
		internal void <.cctor>b__7_0(Light[] requests, NativeArray<LightDataGI> lightsOutput) { }

	}

	[Token(Token = "0x200037C")]
	internal sealed class RequestLightsDelegate : MulticastDelegate
	{

		[Address(RVA = "0x1A6F2E4", Offset = "0x1A6F2E4", Length = "0xA0")]
		[Token(Token = "0x60012D5")]
		public RequestLightsDelegate(object object, IntPtr method) { }

		[Address(RVA = "0x1A6F384", Offset = "0x1A6F384", Length = "0x14")]
		[Token(Token = "0x60012D6")]
		public override void Invoke(Light[] requests, NativeArray<LightDataGI> lightsOutput) { }

	}

	[RequiredByNativeCode]
	[Token(Token = "0x4000BCF")]
	private static readonly RequestLightsDelegate s_DefaultDelegate; //Field offset: 0x0
	[RequiredByNativeCode]
	[Token(Token = "0x4000BD0")]
	private static RequestLightsDelegate s_RequestLightsDelegate; //Field offset: 0x8

	[Address(RVA = "0x1A6F214", Offset = "0x1A6F214", Length = "0xD0")]
	[Token(Token = "0x60012D4")]
	private static Lightmapping() { }

	[Address(RVA = "0x1A6F094", Offset = "0x1A6F094", Length = "0x58")]
	[RequiredByNativeCode]
	[Token(Token = "0x60012D1")]
	public static RequestLightsDelegate GetDelegate() { }

	[Address(RVA = "0x1A6F148", Offset = "0x1A6F148", Length = "0xCC")]
	[RequiredByNativeCode]
	[Token(Token = "0x60012D3")]
	internal static void RequestLights(Light[] lights, IntPtr outLightsPtr, int outLightsCount) { }

	[Address(RVA = "0x1A6F0EC", Offset = "0x1A6F0EC", Length = "0x5C")]
	[RequiredByNativeCode]
	[Token(Token = "0x60012D2")]
	public static void ResetDelegate() { }

	[Address(RVA = "0x1A6F01C", Offset = "0x1A6F01C", Length = "0x78")]
	[RequiredByNativeCode]
	[Token(Token = "0x60012D0")]
	public static void SetDelegate(RequestLightsDelegate del) { }

}


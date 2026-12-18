namespace CAS.Android;

[Token(Token = "0x200001B")]
internal class CASConsentFlowClient : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000090")]
	public AndroidJavaObject obj; //Field offset: 0x10

	[Address(RVA = "0xEC68E8", Offset = "0xEC68E8", Length = "0x36C")]
	[Token(Token = "0x600011F")]
	internal CASConsentFlowClient(ConsentFlow flow, bool forceTesting) { }

	[Address(RVA = "0xEC8E98", Offset = "0xEC8E98", Length = "0x18")]
	[Token(Token = "0x6000121")]
	public override void Dispose() { }

	[Address(RVA = "0xEC6C54", Offset = "0xEC6C54", Length = "0x114")]
	[Token(Token = "0x6000120")]
	internal void Show(bool ifRequired) { }

}


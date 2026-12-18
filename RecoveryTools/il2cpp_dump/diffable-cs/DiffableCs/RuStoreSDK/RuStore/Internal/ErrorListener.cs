namespace RuStore.Internal;

[Token(Token = "0x2000058")]
public class ErrorListener : AndroidJavaProxy
{
	[CompilerGenerated]
	[Token(Token = "0x2000059")]
	private sealed class <>c__DisplayClass2_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000D2")]
		public ErrorListener <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000D3")]
		public RuStoreError error; //Field offset: 0x18

		[Address(RVA = "0x13A86EC", Offset = "0x13A86EC", Length = "0x8")]
		[Token(Token = "0x600011B")]
		public <>c__DisplayClass2_0() { }

		[Address(RVA = "0x13A86FC", Offset = "0x13A86FC", Length = "0x30")]
		[Token(Token = "0x600011C")]
		internal void <OnFailure>b__0() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000D1")]
	private Action<RuStoreError> onFailureAction; //Field offset: 0x20

	[Address(RVA = "0x13A5200", Offset = "0x13A5200", Length = "0x74")]
	[Token(Token = "0x6000118")]
	public ErrorListener(string className, Action<RuStoreError> onFailure) { }

	[Address(RVA = "0x13A86F4", Offset = "0x13A86F4", Length = "0x8")]
	[Token(Token = "0x600011A")]
	protected override RuStoreError ConvertError(AndroidJavaObject errorObject) { }

	[Address(RVA = "0x13A548C", Offset = "0x13A548C", Length = "0xD0")]
	[Token(Token = "0x6000119")]
	public void OnFailure(AndroidJavaObject errorObject) { }

}


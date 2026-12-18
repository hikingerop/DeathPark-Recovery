namespace UnityEngine;

[Token(Token = "0x200000C")]
public class AndroidJavaProxy
{
	[Token(Token = "0x4000017")]
	private static readonly GlobalJavaObjectRef s_JavaLangSystemClass; //Field offset: 0x0
	[Token(Token = "0x4000018")]
	private static readonly IntPtr s_HashCodeMethodID; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000015")]
	public readonly AndroidJavaClass javaInterface; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000016")]
	internal IntPtr proxyObject; //Field offset: 0x18

	[Address(RVA = "0x19DECBC", Offset = "0x19DECBC", Length = "0xF8")]
	[Token(Token = "0x60001B6")]
	private static AndroidJavaProxy() { }

	[Address(RVA = "0x19DC288", Offset = "0x19DC288", Length = "0x80")]
	[Token(Token = "0x60001AB")]
	public AndroidJavaProxy(string javaInterface) { }

	[Address(RVA = "0x19DC77C", Offset = "0x19DC77C", Length = "0x2C")]
	[Token(Token = "0x60001AC")]
	public AndroidJavaProxy(AndroidJavaClass javaInterface) { }

	[Address(RVA = "0x19DE9BC", Offset = "0x19DE9BC", Length = "0x58")]
	[Token(Token = "0x60001B1")]
	public override bool equals(AndroidJavaObject obj) { }

	[Address(RVA = "0x19DC7A8", Offset = "0x19DC7A8", Length = "0xB8")]
	[Token(Token = "0x60001AD")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x19DECAC", Offset = "0x19DECAC", Length = "0x10")]
	[Token(Token = "0x60001B4")]
	internal AndroidJavaObject GetProxyObject() { }

	[Address(RVA = "0x19DEB8C", Offset = "0x19DEB8C", Length = "0xBC")]
	[Token(Token = "0x60001B5")]
	internal IntPtr GetRawProxy() { }

	[Address(RVA = "0x19DEA14", Offset = "0x19DEA14", Length = "0x178")]
	[Token(Token = "0x60001B2")]
	public override int hashCode() { }

	[Address(RVA = "0x19DC860", Offset = "0x19DC860", Length = "0x980")]
	[Token(Token = "0x60001AE")]
	public override AndroidJavaObject Invoke(string methodName, Object[] args) { }

	[Address(RVA = "0x19DDC90", Offset = "0x19DDC90", Length = "0x19C")]
	[Token(Token = "0x60001AF")]
	public override AndroidJavaObject Invoke(string methodName, AndroidJavaObject[] javaArgs) { }

	[Address(RVA = "0x19DC3D8", Offset = "0x19DC3D8", Length = "0x378")]
	[Token(Token = "0x60001B0")]
	public override IntPtr Invoke(string methodName, IntPtr javaArgs) { }

	[Address(RVA = "0x19DEC48", Offset = "0x19DEC48", Length = "0x64")]
	[Token(Token = "0x60001B3")]
	public override string toString() { }

}


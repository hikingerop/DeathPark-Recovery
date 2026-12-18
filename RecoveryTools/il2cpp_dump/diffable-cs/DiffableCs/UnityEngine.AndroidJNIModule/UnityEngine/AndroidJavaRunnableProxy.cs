namespace UnityEngine;

[Token(Token = "0x200000B")]
internal class AndroidJavaRunnableProxy : AndroidJavaProxy
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000014")]
	private AndroidJavaRunnable mRunnable; //Field offset: 0x20

	[Address(RVA = "0x19DC208", Offset = "0x19DC208", Length = "0x80")]
	[Token(Token = "0x60001A8")]
	public AndroidJavaRunnableProxy(AndroidJavaRunnable runnable) { }

	[Address(RVA = "0x19DC328", Offset = "0x19DC328", Length = "0xB0")]
	[Token(Token = "0x60001AA")]
	public virtual IntPtr Invoke(string methodName, IntPtr javaArgs) { }

	[Address(RVA = "0x19DC308", Offset = "0x19DC308", Length = "0x20")]
	[Token(Token = "0x60001A9")]
	public void run() { }

}


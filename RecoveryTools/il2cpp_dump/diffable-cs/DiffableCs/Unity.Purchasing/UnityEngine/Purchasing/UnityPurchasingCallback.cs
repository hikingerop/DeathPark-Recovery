namespace UnityEngine.Purchasing;

[Token(Token = "0x20000F2")]
internal sealed class UnityPurchasingCallback : MulticastDelegate
{

	[Address(RVA = "0x18977DC", Offset = "0x18977DC", Length = "0x8C")]
	[Token(Token = "0x60002F9")]
	public UnityPurchasingCallback(object object, IntPtr method) { }

	[Address(RVA = "0x1897868", Offset = "0x1897868", Length = "0x14")]
	[Token(Token = "0x60002FA")]
	public override void Invoke(IntPtr subjectPtr, IntPtr payloadPtr, int entitlementStatus) { }

}


namespace System;

[ComVisible(True)]
[Token(Token = "0x20001B2")]
public class WeakReference : ISerializable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400088A")]
	private bool isLongReference; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400088B")]
	private GCHandle gcHandle; //Field offset: 0x18

	[Token(Token = "0x1700016F")]
	public override bool IsAlive
	{
		[Address(RVA = "0x12EEED8", Offset = "0x12EEED8", Length = "0x20")]
		[Token(Token = "0x600101F")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000170")]
	public override object Target
	{
		[Address(RVA = "0x12EEEF8", Offset = "0x12EEEF8", Length = "0x2C")]
		[Token(Token = "0x6001020")]
		 get { } //Length: 44
		[Address(RVA = "0x12EEF24", Offset = "0x12EEF24", Length = "0x50")]
		[Token(Token = "0x6001021")]
		 set { } //Length: 80
	}

	[Token(Token = "0x17000171")]
	public override bool TrackResurrection
	{
		[Address(RVA = "0x12EEF74", Offset = "0x12EEF74", Length = "0x8")]
		[Token(Token = "0x6001022")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x12EED38", Offset = "0x12EED38", Length = "0x8")]
	[Token(Token = "0x600101B")]
	protected WeakReference() { }

	[Address(RVA = "0x12EED40", Offset = "0x12EED40", Length = "0x3C")]
	[Token(Token = "0x600101C")]
	public WeakReference(object target) { }

	[Address(RVA = "0x12EED7C", Offset = "0x12EED7C", Length = "0x40")]
	[Token(Token = "0x600101D")]
	public WeakReference(object target, bool trackResurrection) { }

	[Address(RVA = "0x12EEDBC", Offset = "0x12EEDBC", Length = "0x11C")]
	[Token(Token = "0x600101E")]
	protected WeakReference(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12EED10", Offset = "0x12EED10", Length = "0x28")]
	[Token(Token = "0x600101A")]
	private void AllocateHandle(object target) { }

	[Address(RVA = "0x12EEF7C", Offset = "0x12EEF7C", Length = "0x8C")]
	[Token(Token = "0x6001023")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x12EEED8", Offset = "0x12EEED8", Length = "0x20")]
	[Token(Token = "0x600101F")]
	public override bool get_IsAlive() { }

	[Address(RVA = "0x12EEEF8", Offset = "0x12EEEF8", Length = "0x2C")]
	[Token(Token = "0x6001020")]
	public override object get_Target() { }

	[Address(RVA = "0x12EEF74", Offset = "0x12EEF74", Length = "0x8")]
	[Token(Token = "0x6001022")]
	public override bool get_TrackResurrection() { }

	[Address(RVA = "0x12EF008", Offset = "0x12EF008", Length = "0x180")]
	[Token(Token = "0x6001024")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12EEF24", Offset = "0x12EEF24", Length = "0x50")]
	[Token(Token = "0x6001021")]
	public override void set_Target(object value) { }

}


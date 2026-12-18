namespace System;

[Token(Token = "0x20001B3")]
public sealed class WeakReference : ISerializable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400088C")]
	private GCHandle handle; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400088D")]
	private bool trackResurrection; //Field offset: 0x0

	[Address(RVA = "0x10C604C", Offset = "0x10C604C", Length = "0x3C")]
	[Token(Token = "0x6001025")]
	public WeakReference`1(T target) { }

	[Address(RVA = "0x10C6088", Offset = "0x10C6088", Length = "0x40")]
	[Token(Token = "0x6001026")]
	public WeakReference`1(T target, bool trackResurrection) { }

	[Address(RVA = "0x10C60C8", Offset = "0x10C60C8", Length = "0x120")]
	[Token(Token = "0x6001027")]
	private WeakReference`1(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x10C6414", Offset = "0x10C6414", Length = "0x98")]
	[Token(Token = "0x600102B")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x10C61E8", Offset = "0x10C61E8", Length = "0xF0")]
	[Token(Token = "0x6001028")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x10C62D8", Offset = "0x10C62D8", Length = "0x50")]
	[Token(Token = "0x6001029")]
	public void SetTarget(T target) { }

	[Address(RVA = "0x10C6328", Offset = "0x10C6328", Length = "0xEC")]
	[Token(Token = "0x600102A")]
	public bool TryGetTarget(out T target) { }

}


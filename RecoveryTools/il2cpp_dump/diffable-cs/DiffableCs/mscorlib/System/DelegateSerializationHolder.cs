namespace System;

[Token(Token = "0x200017F")]
internal class DelegateSerializationHolder : ISerializable, IObjectReference
{
	[Token(Token = "0x2000180")]
	private class DelegateEntry
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400064C")]
		private string type; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400064D")]
		private string assembly; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400064E")]
		private object target; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400064F")]
		private string targetTypeAssembly; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000650")]
		private string targetTypeName; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000651")]
		private string methodName; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000652")]
		public DelegateEntry delegateEntry; //Field offset: 0x40

		[Address(RVA = "0x12E0F20", Offset = "0x12E0F20", Length = "0x11C")]
		[Token(Token = "0x6000F09")]
		public DelegateEntry(Delegate del, string targetLabel) { }

		[Address(RVA = "0x12E0CD0", Offset = "0x12E0CD0", Length = "0x250")]
		[Token(Token = "0x6000F0A")]
		public Delegate DeserializeDelegate(SerializationInfo info, int index) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400064B")]
	private Delegate _delegate; //Field offset: 0x10

	[Address(RVA = "0x12E0ADC", Offset = "0x12E0ADC", Length = "0x1F4")]
	[Token(Token = "0x6000F05")]
	private DelegateSerializationHolder(SerializationInfo info, StreamingContext ctx) { }

	[Address(RVA = "0x12E06C8", Offset = "0x12E06C8", Length = "0x240")]
	[Token(Token = "0x6000F06")]
	public static void GetDelegateData(Delegate instance, SerializationInfo info, StreamingContext ctx) { }

	[Address(RVA = "0x12E103C", Offset = "0x12E103C", Length = "0x38")]
	[Token(Token = "0x6000F07")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12E1074", Offset = "0x12E1074", Length = "0x8")]
	[Token(Token = "0x6000F08")]
	public override object GetRealObject(StreamingContext context) { }

}


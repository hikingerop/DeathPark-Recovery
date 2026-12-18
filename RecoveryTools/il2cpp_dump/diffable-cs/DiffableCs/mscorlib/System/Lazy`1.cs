namespace System;

[DebuggerDisplay("ThreadSafetyMode={Mode}, IsValueCreated={IsValueCreated}, IsValueFaulted={IsValueFaulted}, Value={ValueForDebugDisplay}")]
[DebuggerTypeProxy(typeof(LazyDebugView`1))]
[Token(Token = "0x20000DF")]
public class Lazy
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000365")]
	private LazyHelper _state; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000366")]
	private Func<T> _factory; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000367")]
	private T _value; //Field offset: 0x0

	[Token(Token = "0x17000088")]
	public bool IsValueCreated
	{
		[Address(RVA = "0x100E418", Offset = "0x100E418", Length = "0x30")]
		[Token(Token = "0x60007EB")]
		 get { } //Length: 48
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x17000089")]
	public T Value
	{
		[Address(RVA = "0x100E448", Offset = "0x100E448", Length = "0x128")]
		[Token(Token = "0x60007EC")]
		 get { } //Length: 296
	}

	[Address(RVA = "0x100D634", Offset = "0x100D634", Length = "0x1C")]
	[Token(Token = "0x60007DF")]
	public Lazy`1() { }

	[Address(RVA = "0x100D650", Offset = "0x100D650", Length = "0x18")]
	[Token(Token = "0x60007E0")]
	public Lazy`1(Func<T> valueFactory) { }

	[Address(RVA = "0x100D668", Offset = "0x100D668", Length = "0x130")]
	[Token(Token = "0x60007E1")]
	private Lazy`1(Func<T> valueFactory, LazyThreadSafetyMode mode, bool useDefaultConstructor) { }

	[Address(RVA = "0x100E0A8", Offset = "0x100E0A8", Length = "0x1D4")]
	[Token(Token = "0x60007E9")]
	private T CreateValue() { }

	[Address(RVA = "0x100D4A4", Offset = "0x100D4A4", Length = "0x190")]
	[Token(Token = "0x60007DE")]
	private static T CreateViaDefaultConstructor() { }

	[Address(RVA = "0x100DB0C", Offset = "0x100DB0C", Length = "0x128")]
	[Token(Token = "0x60007E4")]
	private void ExecutionAndPublication(LazyHelper executionAndPublication, bool useDefaultConstructor) { }

	[Address(RVA = "0x100E418", Offset = "0x100E418", Length = "0x30")]
	[Token(Token = "0x60007EB")]
	public bool get_IsValueCreated() { }

	[Address(RVA = "0x100E448", Offset = "0x100E448", Length = "0x128")]
	[Token(Token = "0x60007EC")]
	public T get_Value() { }

	[Address(RVA = "0x100DC34", Offset = "0x100DC34", Length = "0x1A4")]
	[Token(Token = "0x60007E5")]
	private void PublicationOnly(LazyHelper publicationOnly, T possibleValue) { }

	[Address(RVA = "0x100DDD8", Offset = "0x100DDD8", Length = "0xE0")]
	[Token(Token = "0x60007E6")]
	private void PublicationOnlyViaConstructor(LazyHelper initializer) { }

	[Address(RVA = "0x100DEB8", Offset = "0x100DEB8", Length = "0x13C")]
	[Token(Token = "0x60007E7")]
	private void PublicationOnlyViaFactory(LazyHelper initializer) { }

	[Address(RVA = "0x100DFF4", Offset = "0x100DFF4", Length = "0xB4")]
	[Token(Token = "0x60007E8")]
	private void PublicationOnlyWaitForOtherThreadToPublish() { }

	[Address(RVA = "0x100E27C", Offset = "0x100E27C", Length = "0x19C")]
	[Token(Token = "0x60007EA")]
	public virtual string ToString() { }

	[Address(RVA = "0x100D798", Offset = "0x100D798", Length = "0xDC")]
	[Token(Token = "0x60007E2")]
	private void ViaConstructor() { }

	[Address(RVA = "0x100D874", Offset = "0x100D874", Length = "0x298")]
	[Token(Token = "0x60007E3")]
	private void ViaFactory(LazyThreadSafetyMode mode) { }

}


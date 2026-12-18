namespace System.Data;

[Token(Token = "0x200008A")]
internal sealed class Listeners
{
	[Token(Token = "0x200008B")]
	public sealed class Action : MulticastDelegate
	{

		[Address(RVA = "0xF8448C", Offset = "0xF8448C", Length = "0x108")]
		[Token(Token = "0x600070D")]
		public Action`4(object object, IntPtr method) { }

		[Address(RVA = "0xF84594", Offset = "0xF84594", Length = "0x14")]
		[Token(Token = "0x600070E")]
		public override void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4) { }

	}

	[Token(Token = "0x200008C")]
	public sealed class Func : MulticastDelegate
	{

		[Address(RVA = "0xFF0414", Offset = "0xFF0414", Length = "0x104")]
		[Token(Token = "0x600070F")]
		public Func`2(object object, IntPtr method) { }

		[Address(RVA = "0xFF0518", Offset = "0xFF0518", Length = "0x14")]
		[Token(Token = "0x6000710")]
		public override TResult Invoke(T1 arg1) { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002B5")]
	private readonly List<TElem> _listeners; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002B6")]
	private readonly Func<TElem, TElem, Boolean> _filter; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002B7")]
	private readonly int _objectID; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002B8")]
	private int _listenerReaderCount; //Field offset: 0x0

	[Token(Token = "0x17000109")]
	internal bool HasListeners
	{
		[Address(RVA = "0x10158CC", Offset = "0x10158CC", Length = "0x20")]
		[Token(Token = "0x6000707")]
		internal get { } //Length: 32
	}

	[Address(RVA = "0x101585C", Offset = "0x101585C", Length = "0x70")]
	[Token(Token = "0x6000706")]
	internal Listeners`1(int ObjectID, Func<TElem, TElem, Boolean> notifyFilter) { }

	[Address(RVA = "0x10158EC", Offset = "0x10158EC", Length = "0x20")]
	[Token(Token = "0x6000708")]
	internal void Add(TElem listener) { }

	[Address(RVA = "0x10158CC", Offset = "0x10158CC", Length = "0x20")]
	[Token(Token = "0x6000707")]
	internal bool get_HasListeners() { }

	[Address(RVA = "0x101590C", Offset = "0x101590C", Length = "0x14")]
	[Token(Token = "0x6000709")]
	internal int IndexOfReference(TElem listener) { }

	[Address(RVA = "0xEECD0C", Offset = "0xEECD0C", Length = "0x3C0")]
	[Token(Token = "0x600070B")]
	internal void Notify(T1 arg1, T2 arg2, T3 arg3, Action<TElem, TElem, T1, T2, T3> action) { }

	[Address(RVA = "0x1015920", Offset = "0x1015920", Length = "0xAC")]
	[Token(Token = "0x600070A")]
	internal void Remove(TElem listener) { }

	[Address(RVA = "0x10159CC", Offset = "0x10159CC", Length = "0x80")]
	[Token(Token = "0x600070C")]
	private void RemoveNullListeners(int nullIndex) { }

}


namespace System.Collections.Generic;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(StackDebugView`1))]
[Token(Token = "0x20005DF")]
[TypeForwardedFrom("System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
public class Stack : IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T>
{
	[Token(Token = "0x20005E0")]
	internal struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001800")]
		private readonly Stack<T> _stack; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001801")]
		private readonly int _version; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001802")]
		private int _index; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001803")]
		private T _currentElement; //Field offset: 0x0

		[Token(Token = "0x17000722")]
		public override T Current
		{
			[Address(RVA = "0xFDD848", Offset = "0xFDD848", Length = "0xE4")]
			[Token(Token = "0x6002C54")]
			 get { } //Length: 228
		}

		[Token(Token = "0x17000723")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xFDD9C0", Offset = "0xFDD9C0", Length = "0xE4")]
			[Token(Token = "0x6002C56")]
			private get { } //Length: 228
		}

		[Address(RVA = "0xFDD260", Offset = "0xFDD260", Length = "0x15C")]
		[Token(Token = "0x6002C51")]
		internal Enumerator(Stack<T> stack) { }

		[Address(RVA = "0xFDD3BC", Offset = "0xFDD3BC", Length = "0x60")]
		[Token(Token = "0x6002C52")]
		public override void Dispose() { }

		[Address(RVA = "0xFDD848", Offset = "0xFDD848", Length = "0xE4")]
		[Token(Token = "0x6002C54")]
		public override T get_Current() { }

		[Address(RVA = "0xFDD41C", Offset = "0xFDD41C", Length = "0x42C")]
		[Token(Token = "0x6002C53")]
		public override bool MoveNext() { }

		[Address(RVA = "0xFDD9C0", Offset = "0xFDD9C0", Length = "0xE4")]
		[Token(Token = "0x6002C56")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xFDDAA4", Offset = "0xFDDAA4", Length = "0x180")]
		[Token(Token = "0x6002C57")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xFDD92C", Offset = "0xFDD92C", Length = "0x94")]
		[Token(Token = "0x6002C55")]
		private void ThrowEnumerationNotStartedOrEnded() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017FC")]
	private T[] _array; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017FD")]
	private int _size; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017FE")]
	private int _version; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017FF")]
	private object _syncRoot; //Field offset: 0x0

	[Token(Token = "0x1700071F")]
	public override int Count
	{
		[Address(RVA = "0x105BF38", Offset = "0x105BF38", Length = "0x8")]
		[Token(Token = "0x6002C41")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000720")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0x105BF40", Offset = "0x105BF40", Length = "0x8")]
		[Token(Token = "0x6002C42")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000721")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0x105BF48", Offset = "0x105BF48", Length = "0x70")]
		[Token(Token = "0x6002C43")]
		private get { } //Length: 112
	}

	[Address(RVA = "0x105BDE4", Offset = "0x105BDE4", Length = "0x88")]
	[Token(Token = "0x6002C3F")]
	public Stack`1() { }

	[Address(RVA = "0x105BE6C", Offset = "0x105BE6C", Length = "0xCC")]
	[Token(Token = "0x6002C40")]
	public Stack`1(int capacity) { }

	[Address(RVA = "0x105BFB8", Offset = "0x105BFB8", Length = "0x48")]
	[Token(Token = "0x6002C44")]
	public void Clear() { }

	[Address(RVA = "0x105C000", Offset = "0x105C000", Length = "0x100")]
	[Token(Token = "0x6002C45")]
	public bool Contains(T item) { }

	[Address(RVA = "0x105BF38", Offset = "0x105BF38", Length = "0x8")]
	[Token(Token = "0x6002C41")]
	public override int get_Count() { }

	[Address(RVA = "0x105C38C", Offset = "0x105C38C", Length = "0xAC")]
	[Token(Token = "0x6002C47")]
	public Enumerator<T> GetEnumerator() { }

	[Address(RVA = "0x105C590", Offset = "0x105C590", Length = "0x60")]
	[Token(Token = "0x6002C4A")]
	public T Peek() { }

	[Address(RVA = "0x105C5F0", Offset = "0x105C5F0", Length = "0x210")]
	[Token(Token = "0x6002C4B")]
	public T Pop() { }

	[Address(RVA = "0x105C928", Offset = "0x105C928", Length = "0x19C")]
	[Token(Token = "0x6002C4D")]
	public void Push(T item) { }

	[Address(RVA = "0x105CAC4", Offset = "0x105CAC4", Length = "0xF8")]
	[Token(Token = "0x6002C4E")]
	private void PushWithResize(T item) { }

	[Address(RVA = "0x105C438", Offset = "0x105C438", Length = "0xAC")]
	[Token(Token = "0x6002C48")]
	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	[Address(RVA = "0x105C100", Offset = "0x105C100", Length = "0x28C")]
	[Token(Token = "0x6002C46")]
	private override void System.Collections.ICollection.CopyTo(Array array, int arrayIndex) { }

	[Address(RVA = "0x105BF40", Offset = "0x105BF40", Length = "0x8")]
	[Token(Token = "0x6002C42")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0x105BF48", Offset = "0x105BF48", Length = "0x70")]
	[Token(Token = "0x6002C43")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

	[Address(RVA = "0x105C4E4", Offset = "0x105C4E4", Length = "0xAC")]
	[Token(Token = "0x6002C49")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0x105CD30", Offset = "0x105CD30", Length = "0x48")]
	[Token(Token = "0x6002C50")]
	private void ThrowForEmptyStack() { }

	[Address(RVA = "0x105CBBC", Offset = "0x105CBBC", Length = "0x174")]
	[Token(Token = "0x6002C4F")]
	public T[] ToArray() { }

	[Address(RVA = "0x105C800", Offset = "0x105C800", Length = "0x128")]
	[Token(Token = "0x6002C4C")]
	public bool TryPop(out T result) { }

}


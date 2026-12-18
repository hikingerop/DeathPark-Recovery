namespace UnityEngine.UIElements;

[AddComponentMenu("UI Toolkit/Panel Event Handler (UI Toolkit)")]
[Token(Token = "0x2000092")]
public class PanelEventHandler : UIBehaviour, IPointerMoveHandler, IEventSystemHandler, IPointerUpHandler, IPointerDownHandler, ISubmitHandler, ICancelHandler, IMoveHandler, IScrollHandler, ISelectHandler, IDeselectHandler, IPointerExitHandler, IPointerEnterHandler, IRuntimePanelComponent, IPointerClickHandler
{
	[Token(Token = "0x2000094")]
	private class PointerEvent : IPointerEvent
	{
		[CompilerGenerated]
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000296")]
		private int <pointerId>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000297")]
		private string <pointerType>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000298")]
		private bool <isPrimary>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000299")]
		private int <button>k__BackingField; //Field offset: 0x24
		[CompilerGenerated]
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400029A")]
		private int <pressedButtons>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400029B")]
		private Vector3 <position>k__BackingField; //Field offset: 0x2C
		[CompilerGenerated]
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400029C")]
		private Vector3 <localPosition>k__BackingField; //Field offset: 0x38
		[CompilerGenerated]
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400029D")]
		private Vector3 <deltaPosition>k__BackingField; //Field offset: 0x44
		[CompilerGenerated]
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400029E")]
		private float <deltaTime>k__BackingField; //Field offset: 0x50
		[CompilerGenerated]
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400029F")]
		private int <clickCount>k__BackingField; //Field offset: 0x54
		[CompilerGenerated]
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40002A0")]
		private float <pressure>k__BackingField; //Field offset: 0x58
		[CompilerGenerated]
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40002A1")]
		private float <tangentialPressure>k__BackingField; //Field offset: 0x5C
		[CompilerGenerated]
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40002A2")]
		private float <altitudeAngle>k__BackingField; //Field offset: 0x60
		[CompilerGenerated]
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x40002A3")]
		private float <azimuthAngle>k__BackingField; //Field offset: 0x64
		[CompilerGenerated]
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40002A4")]
		private float <twist>k__BackingField; //Field offset: 0x68
		[CompilerGenerated]
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x40002A5")]
		private Vector2 <tilt>k__BackingField; //Field offset: 0x6C
		[CompilerGenerated]
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x40002A6")]
		private PenStatus <penStatus>k__BackingField; //Field offset: 0x74
		[CompilerGenerated]
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x40002A7")]
		private Vector2 <radius>k__BackingField; //Field offset: 0x78
		[CompilerGenerated]
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x40002A8")]
		private Vector2 <radiusVariance>k__BackingField; //Field offset: 0x80
		[CompilerGenerated]
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x40002A9")]
		private EventModifiers <modifiers>k__BackingField; //Field offset: 0x88

		[Token(Token = "0x17000186")]
		public override bool actionKey
		{
			[Address(RVA = "0x1D02554", Offset = "0x1D02554", Length = "0x94")]
			[Token(Token = "0x60005DD")]
			 get { } //Length: 148
		}

		[Token(Token = "0x1700017A")]
		public private override float altitudeAngle
		{
			[Address(RVA = "0x1D024A4", Offset = "0x1D024A4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005C9")]
			 get { } //Length: 8
			[Address(RVA = "0x1D024AC", Offset = "0x1D024AC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005CA")]
			private set { } //Length: 8
		}

		[Token(Token = "0x17000185")]
		public override bool altKey
		{
			[Address(RVA = "0x1D02548", Offset = "0x1D02548", Length = "0xC")]
			[Token(Token = "0x60005DC")]
			 get { } //Length: 12
		}

		[Token(Token = "0x1700017B")]
		public private override float azimuthAngle
		{
			[Address(RVA = "0x1D024B4", Offset = "0x1D024B4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005CB")]
			 get { } //Length: 8
			[Address(RVA = "0x1D024BC", Offset = "0x1D024BC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005CC")]
			private set { } //Length: 8
		}

		[Token(Token = "0x17000171")]
		public private override int button
		{
			[Address(RVA = "0x1D023FC", Offset = "0x1D023FC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005B7")]
			 get { } //Length: 8
			[Address(RVA = "0x1D02404", Offset = "0x1D02404", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005B8")]
			private set { } //Length: 8
		}

		[Token(Token = "0x17000177")]
		public private override int clickCount
		{
			[Address(RVA = "0x1D02474", Offset = "0x1D02474", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005C3")]
			 get { } //Length: 8
			[Address(RVA = "0x1D0247C", Offset = "0x1D0247C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005C4")]
			private set { } //Length: 8
		}

		[Token(Token = "0x17000184")]
		public override bool commandKey
		{
			[Address(RVA = "0x1D0253C", Offset = "0x1D0253C", Length = "0xC")]
			[Token(Token = "0x60005DB")]
			 get { } //Length: 12
		}

		[Token(Token = "0x17000183")]
		public override bool ctrlKey
		{
			[Address(RVA = "0x1D02530", Offset = "0x1D02530", Length = "0xC")]
			[Token(Token = "0x60005DA")]
			 get { } //Length: 12
		}

		[Token(Token = "0x17000175")]
		public private override Vector3 deltaPosition
		{
			[Address(RVA = "0x1D0244C", Offset = "0x1D0244C", Length = "0xC")]
			[CompilerGenerated]
			[Token(Token = "0x60005BF")]
			 get { } //Length: 12
			[Address(RVA = "0x1D02458", Offset = "0x1D02458", Length = "0xC")]
			[CompilerGenerated]
			[Token(Token = "0x60005C0")]
			private set { } //Length: 12
		}

		[Token(Token = "0x17000176")]
		public private override float deltaTime
		{
			[Address(RVA = "0x1D02464", Offset = "0x1D02464", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005C1")]
			 get { } //Length: 8
			[Address(RVA = "0x1D0246C", Offset = "0x1D0246C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005C2")]
			private set { } //Length: 8
		}

		[Token(Token = "0x17000170")]
		public private override bool isPrimary
		{
			[Address(RVA = "0x1D023EC", Offset = "0x1D023EC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005B5")]
			 get { } //Length: 8
			[Address(RVA = "0x1D023F4", Offset = "0x1D023F4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005B6")]
			private set { } //Length: 8
		}

		[Token(Token = "0x17000174")]
		public private override Vector3 localPosition
		{
			[Address(RVA = "0x1D02434", Offset = "0x1D02434", Length = "0xC")]
			[CompilerGenerated]
			[Token(Token = "0x60005BD")]
			 get { } //Length: 12
			[Address(RVA = "0x1D02440", Offset = "0x1D02440", Length = "0xC")]
			[CompilerGenerated]
			[Token(Token = "0x60005BE")]
			private set { } //Length: 12
		}

		[Token(Token = "0x17000181")]
		public private override EventModifiers modifiers
		{
			[Address(RVA = "0x1D02514", Offset = "0x1D02514", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005D7")]
			 get { } //Length: 8
			[Address(RVA = "0x1D0251C", Offset = "0x1D0251C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005D8")]
			private set { } //Length: 8
		}

		[Token(Token = "0x1700017E")]
		public private override PenStatus penStatus
		{
			[Address(RVA = "0x1D024E4", Offset = "0x1D024E4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005D1")]
			 get { } //Length: 8
			[Address(RVA = "0x1D024EC", Offset = "0x1D024EC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005D2")]
			private set { } //Length: 8
		}

		[Token(Token = "0x1700016E")]
		public private override int pointerId
		{
			[Address(RVA = "0x1D023CC", Offset = "0x1D023CC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005B1")]
			 get { } //Length: 8
			[Address(RVA = "0x1D023D4", Offset = "0x1D023D4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005B2")]
			private set { } //Length: 8
		}

		[Token(Token = "0x1700016F")]
		public private override string pointerType
		{
			[Address(RVA = "0x1D023DC", Offset = "0x1D023DC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005B3")]
			 get { } //Length: 8
			[Address(RVA = "0x1D023E4", Offset = "0x1D023E4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005B4")]
			private set { } //Length: 8
		}

		[Token(Token = "0x17000173")]
		public private override Vector3 position
		{
			[Address(RVA = "0x1D0241C", Offset = "0x1D0241C", Length = "0xC")]
			[CompilerGenerated]
			[Token(Token = "0x60005BB")]
			 get { } //Length: 12
			[Address(RVA = "0x1D02428", Offset = "0x1D02428", Length = "0xC")]
			[CompilerGenerated]
			[Token(Token = "0x60005BC")]
			private set { } //Length: 12
		}

		[Token(Token = "0x17000172")]
		public private override int pressedButtons
		{
			[Address(RVA = "0x1D0240C", Offset = "0x1D0240C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005B9")]
			 get { } //Length: 8
			[Address(RVA = "0x1D02414", Offset = "0x1D02414", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005BA")]
			private set { } //Length: 8
		}

		[Token(Token = "0x17000178")]
		public private override float pressure
		{
			[Address(RVA = "0x1D02484", Offset = "0x1D02484", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005C5")]
			 get { } //Length: 8
			[Address(RVA = "0x1D0248C", Offset = "0x1D0248C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005C6")]
			private set { } //Length: 8
		}

		[Token(Token = "0x1700017F")]
		public private override Vector2 radius
		{
			[Address(RVA = "0x1D024F4", Offset = "0x1D024F4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005D3")]
			 get { } //Length: 8
			[Address(RVA = "0x1D024FC", Offset = "0x1D024FC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005D4")]
			private set { } //Length: 8
		}

		[Token(Token = "0x17000180")]
		public private override Vector2 radiusVariance
		{
			[Address(RVA = "0x1D02504", Offset = "0x1D02504", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005D5")]
			 get { } //Length: 8
			[Address(RVA = "0x1D0250C", Offset = "0x1D0250C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005D6")]
			private set { } //Length: 8
		}

		[Token(Token = "0x17000182")]
		public override bool shiftKey
		{
			[Address(RVA = "0x1D02524", Offset = "0x1D02524", Length = "0xC")]
			[Token(Token = "0x60005D9")]
			 get { } //Length: 12
		}

		[Token(Token = "0x17000179")]
		public private override float tangentialPressure
		{
			[Address(RVA = "0x1D02494", Offset = "0x1D02494", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005C7")]
			 get { } //Length: 8
			[Address(RVA = "0x1D0249C", Offset = "0x1D0249C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005C8")]
			private set { } //Length: 8
		}

		[Token(Token = "0x1700017D")]
		public private override Vector2 tilt
		{
			[Address(RVA = "0x1D024D4", Offset = "0x1D024D4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005CF")]
			 get { } //Length: 8
			[Address(RVA = "0x1D024DC", Offset = "0x1D024DC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005D0")]
			private set { } //Length: 8
		}

		[Token(Token = "0x1700017C")]
		public private override float twist
		{
			[Address(RVA = "0x1D024C4", Offset = "0x1D024C4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005CD")]
			 get { } //Length: 8
			[Address(RVA = "0x1D024CC", Offset = "0x1D024CC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005CE")]
			private set { } //Length: 8
		}

		[Address(RVA = "0x1D023BC", Offset = "0x1D023BC", Length = "0x8")]
		[Token(Token = "0x60005E0")]
		public PointerEvent() { }

		[Address(RVA = "0x1D025E8", Offset = "0x1D025E8", Length = "0x14")]
		[CompilerGenerated]
		[Token(Token = "0x60005E1")]
		internal static bool <Read>g__InRange|90_0(int i, int start, int count) { }

		[Address(RVA = "0x1D02554", Offset = "0x1D02554", Length = "0x94")]
		[Token(Token = "0x60005DD")]
		public override bool get_actionKey() { }

		[Address(RVA = "0x1D024A4", Offset = "0x1D024A4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005C9")]
		public override float get_altitudeAngle() { }

		[Address(RVA = "0x1D02548", Offset = "0x1D02548", Length = "0xC")]
		[Token(Token = "0x60005DC")]
		public override bool get_altKey() { }

		[Address(RVA = "0x1D024B4", Offset = "0x1D024B4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005CB")]
		public override float get_azimuthAngle() { }

		[Address(RVA = "0x1D023FC", Offset = "0x1D023FC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005B7")]
		public override int get_button() { }

		[Address(RVA = "0x1D02474", Offset = "0x1D02474", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005C3")]
		public override int get_clickCount() { }

		[Address(RVA = "0x1D0253C", Offset = "0x1D0253C", Length = "0xC")]
		[Token(Token = "0x60005DB")]
		public override bool get_commandKey() { }

		[Address(RVA = "0x1D02530", Offset = "0x1D02530", Length = "0xC")]
		[Token(Token = "0x60005DA")]
		public override bool get_ctrlKey() { }

		[Address(RVA = "0x1D0244C", Offset = "0x1D0244C", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x60005BF")]
		public override Vector3 get_deltaPosition() { }

		[Address(RVA = "0x1D02464", Offset = "0x1D02464", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005C1")]
		public override float get_deltaTime() { }

		[Address(RVA = "0x1D023EC", Offset = "0x1D023EC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005B5")]
		public override bool get_isPrimary() { }

		[Address(RVA = "0x1D02434", Offset = "0x1D02434", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x60005BD")]
		public override Vector3 get_localPosition() { }

		[Address(RVA = "0x1D02514", Offset = "0x1D02514", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005D7")]
		public override EventModifiers get_modifiers() { }

		[Address(RVA = "0x1D024E4", Offset = "0x1D024E4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005D1")]
		public override PenStatus get_penStatus() { }

		[Address(RVA = "0x1D023CC", Offset = "0x1D023CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005B1")]
		public override int get_pointerId() { }

		[Address(RVA = "0x1D023DC", Offset = "0x1D023DC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005B3")]
		public override string get_pointerType() { }

		[Address(RVA = "0x1D0241C", Offset = "0x1D0241C", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x60005BB")]
		public override Vector3 get_position() { }

		[Address(RVA = "0x1D0240C", Offset = "0x1D0240C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005B9")]
		public override int get_pressedButtons() { }

		[Address(RVA = "0x1D02484", Offset = "0x1D02484", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005C5")]
		public override float get_pressure() { }

		[Address(RVA = "0x1D024F4", Offset = "0x1D024F4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005D3")]
		public override Vector2 get_radius() { }

		[Address(RVA = "0x1D02504", Offset = "0x1D02504", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005D5")]
		public override Vector2 get_radiusVariance() { }

		[Address(RVA = "0x1D02524", Offset = "0x1D02524", Length = "0xC")]
		[Token(Token = "0x60005D9")]
		public override bool get_shiftKey() { }

		[Address(RVA = "0x1D02494", Offset = "0x1D02494", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005C7")]
		public override float get_tangentialPressure() { }

		[Address(RVA = "0x1D024D4", Offset = "0x1D024D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005CF")]
		public override Vector2 get_tilt() { }

		[Address(RVA = "0x1D024C4", Offset = "0x1D024C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005CD")]
		public override float get_twist() { }

		[Address(RVA = "0x1D01E50", Offset = "0x1D01E50", Length = "0x4C0")]
		[Token(Token = "0x60005DE")]
		public void Read(PanelEventHandler self, PointerEventData eventData, PointerEventType eventType) { }

		[Address(RVA = "0x1D024AC", Offset = "0x1D024AC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005CA")]
		private void set_altitudeAngle(float value) { }

		[Address(RVA = "0x1D024BC", Offset = "0x1D024BC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005CC")]
		private void set_azimuthAngle(float value) { }

		[Address(RVA = "0x1D02404", Offset = "0x1D02404", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005B8")]
		private void set_button(int value) { }

		[Address(RVA = "0x1D0247C", Offset = "0x1D0247C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005C4")]
		private void set_clickCount(int value) { }

		[Address(RVA = "0x1D02458", Offset = "0x1D02458", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x60005C0")]
		private void set_deltaPosition(Vector3 value) { }

		[Address(RVA = "0x1D0246C", Offset = "0x1D0246C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005C2")]
		private void set_deltaTime(float value) { }

		[Address(RVA = "0x1D023F4", Offset = "0x1D023F4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005B6")]
		private void set_isPrimary(bool value) { }

		[Address(RVA = "0x1D02440", Offset = "0x1D02440", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x60005BE")]
		private void set_localPosition(Vector3 value) { }

		[Address(RVA = "0x1D0251C", Offset = "0x1D0251C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005D8")]
		private void set_modifiers(EventModifiers value) { }

		[Address(RVA = "0x1D024EC", Offset = "0x1D024EC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005D2")]
		private void set_penStatus(PenStatus value) { }

		[Address(RVA = "0x1D023D4", Offset = "0x1D023D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005B2")]
		private void set_pointerId(int value) { }

		[Address(RVA = "0x1D023E4", Offset = "0x1D023E4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005B4")]
		private void set_pointerType(string value) { }

		[Address(RVA = "0x1D02428", Offset = "0x1D02428", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x60005BC")]
		private void set_position(Vector3 value) { }

		[Address(RVA = "0x1D02414", Offset = "0x1D02414", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005BA")]
		private void set_pressedButtons(int value) { }

		[Address(RVA = "0x1D0248C", Offset = "0x1D0248C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005C6")]
		private void set_pressure(float value) { }

		[Address(RVA = "0x1D024FC", Offset = "0x1D024FC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005D4")]
		private void set_radius(Vector2 value) { }

		[Address(RVA = "0x1D0250C", Offset = "0x1D0250C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005D6")]
		private void set_radiusVariance(Vector2 value) { }

		[Address(RVA = "0x1D0249C", Offset = "0x1D0249C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005C8")]
		private void set_tangentialPressure(float value) { }

		[Address(RVA = "0x1D024DC", Offset = "0x1D024DC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005D0")]
		private void set_tilt(Vector2 value) { }

		[Address(RVA = "0x1D024CC", Offset = "0x1D024CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005CE")]
		private void set_twist(float value) { }

		[Address(RVA = "0x1D02310", Offset = "0x1D02310", Length = "0x18")]
		[Token(Token = "0x60005DF")]
		public void SetPosition(Vector3 positionOverride, Vector3 deltaOverride) { }

	}

	[Token(Token = "0x2000093")]
	private enum PointerEventType
	{
		Default = 0,
		Down = 1,
		Up = 2,
	}

	[Token(Token = "0x4000291")]
	private static EventModifiers s_Modifiers; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400028C")]
	private BaseRuntimePanel m_Panel; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400028D")]
	private readonly PointerEvent m_PointerEvent; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400028E")]
	private float m_LastClickTime; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x400028F")]
	private bool m_Selecting; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000290")]
	private Event m_Event; //Field offset: 0x38

	[Token(Token = "0x1700016D")]
	private Focusable currentFocusedElement
	{
		[Address(RVA = "0x1D002D4", Offset = "0x1D002D4", Length = "0x38")]
		[Token(Token = "0x6000591")]
		private get { } //Length: 56
	}

	[Token(Token = "0x1700016B")]
	private EventSystem eventSystem
	{
		[Address(RVA = "0x1D00138", Offset = "0x1D00138", Length = "0xD4")]
		[Token(Token = "0x600058F")]
		private get { } //Length: 212
	}

	[Token(Token = "0x1700016C")]
	private bool isCurrentFocusedPanel
	{
		[Address(RVA = "0x1D0020C", Offset = "0x1D0020C", Length = "0xC8")]
		[Token(Token = "0x6000590")]
		private get { } //Length: 200
	}

	[Token(Token = "0x17000169")]
	public override IPanel panel
	{
		[Address(RVA = "0x1CFFD0C", Offset = "0x1CFFD0C", Length = "0x8")]
		[Token(Token = "0x600058C")]
		 get { } //Length: 8
		[Address(RVA = "0x1CFFD14", Offset = "0x1CFFD14", Length = "0xA4")]
		[Token(Token = "0x600058D")]
		 set { } //Length: 164
	}

	[Token(Token = "0x1700016A")]
	private GameObject selectableGameObject
	{
		[Address(RVA = "0x1D00120", Offset = "0x1D00120", Length = "0x18")]
		[Token(Token = "0x600058E")]
		private get { } //Length: 24
	}

	[Address(RVA = "0x1D02328", Offset = "0x1D02328", Length = "0x94")]
	[Token(Token = "0x60005B0")]
	public PanelEventHandler() { }

	[Address(RVA = "0x1D002D4", Offset = "0x1D002D4", Length = "0x38")]
	[Token(Token = "0x6000591")]
	private Focusable get_currentFocusedElement() { }

	[Address(RVA = "0x1D00138", Offset = "0x1D00138", Length = "0xD4")]
	[Token(Token = "0x600058F")]
	private EventSystem get_eventSystem() { }

	[Address(RVA = "0x1D0020C", Offset = "0x1D0020C", Length = "0xC8")]
	[Token(Token = "0x6000590")]
	private bool get_isCurrentFocusedPanel() { }

	[Address(RVA = "0x1CFFD0C", Offset = "0x1CFFD0C", Length = "0x8")]
	[Token(Token = "0x600058C")]
	public override IPanel get_panel() { }

	[Address(RVA = "0x1D00120", Offset = "0x1D00120", Length = "0x18")]
	[Token(Token = "0x600058E")]
	private GameObject get_selectableGameObject() { }

	[Address(RVA = "0x1D01814", Offset = "0x1D01814", Length = "0x8")]
	[Token(Token = "0x60005A8")]
	private void LateUpdate() { }

	[Address(RVA = "0x1D01224", Offset = "0x1D01224", Length = "0x1C0")]
	[Token(Token = "0x60005A2")]
	public override void OnCancel(BaseEventData eventData) { }

	[Address(RVA = "0x1D00488", Offset = "0x1D00488", Length = "0x14")]
	[Token(Token = "0x600059A")]
	public override void OnDeselect(BaseEventData eventData) { }

	[Address(RVA = "0x1D00314", Offset = "0x1D00314", Length = "0x4")]
	[Token(Token = "0x6000593")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0x1D0040C", Offset = "0x1D0040C", Length = "0x4")]
	[Token(Token = "0x6000598")]
	private void OnElementBlur(BlurEvent e) { }

	[Address(RVA = "0x1D00324", Offset = "0x1D00324", Length = "0xBC")]
	[Token(Token = "0x6000597")]
	private void OnElementFocus(FocusEvent e) { }

	[Address(RVA = "0x1D0030C", Offset = "0x1D0030C", Length = "0x4")]
	[Token(Token = "0x6000592")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0x1D013E4", Offset = "0x1D013E4", Length = "0x1EC")]
	[Token(Token = "0x60005A3")]
	public override void OnMove(AxisEventData eventData) { }

	[Address(RVA = "0x1D0031C", Offset = "0x1D0031C", Length = "0x8")]
	[Token(Token = "0x6000596")]
	private void OnPanelDestroyed() { }

	[Address(RVA = "0x1D01048", Offset = "0x1D01048", Length = "0x1C")]
	[Token(Token = "0x60005A0")]
	public override void OnPointerClick(PointerEventData eventData) { }

	[Address(RVA = "0x1D00968", Offset = "0x1D00968", Length = "0x278")]
	[Token(Token = "0x600059D")]
	public override void OnPointerDown(PointerEventData eventData) { }

	[Address(RVA = "0x1D00FF4", Offset = "0x1D00FF4", Length = "0x54")]
	[Token(Token = "0x600059F")]
	public override void OnPointerEnter(PointerEventData eventData) { }

	[Address(RVA = "0x1D00D28", Offset = "0x1D00D28", Length = "0x2CC")]
	[Token(Token = "0x600059E")]
	public override void OnPointerExit(PointerEventData eventData) { }

	[Address(RVA = "0x1D0049C", Offset = "0x1D0049C", Length = "0x15C")]
	[Token(Token = "0x600059B")]
	public override void OnPointerMove(PointerEventData eventData) { }

	[Address(RVA = "0x1D0079C", Offset = "0x1D0079C", Length = "0x1CC")]
	[Token(Token = "0x600059C")]
	public override void OnPointerUp(PointerEventData eventData) { }

	[Address(RVA = "0x1D015D0", Offset = "0x1D015D0", Length = "0x1CC")]
	[Token(Token = "0x60005A4")]
	public override void OnScroll(PointerEventData eventData) { }

	[Address(RVA = "0x1D00410", Offset = "0x1D00410", Length = "0x78")]
	[Token(Token = "0x6000599")]
	public override void OnSelect(BaseEventData eventData) { }

	[Address(RVA = "0x1D01064", Offset = "0x1D01064", Length = "0x1C0")]
	[Token(Token = "0x60005A1")]
	public override void OnSubmit(BaseEventData eventData) { }

	[Address(RVA = "0x1D00BE0", Offset = "0x1D00BE0", Length = "0x148")]
	[Token(Token = "0x60005A9")]
	private void ProcessImguiEvents(Focusable target) { }

	[Address(RVA = "0x1D0181C", Offset = "0x1D0181C", Length = "0x80")]
	[Token(Token = "0x60005AA")]
	private void ProcessKeyboardEvent(Event e, Focusable target) { }

	[Address(RVA = "0x1D0189C", Offset = "0x1D0189C", Length = "0x68")]
	[Token(Token = "0x60005AB")]
	private void ProcessTabEvent(Event e, Focusable target) { }

	[Address(RVA = "0x1D005F8", Offset = "0x1D005F8", Length = "0x140")]
	[Token(Token = "0x60005AF")]
	private bool ReadPointerData(PointerEvent pe, PointerEventData eventData, PointerEventType eventType = 0) { }

	[Address(RVA = "0x1CFFF6C", Offset = "0x1CFFF6C", Length = "0x1B4")]
	[Token(Token = "0x6000594")]
	private void RegisterCallbacks() { }

	[Address(RVA = "0x1D00738", Offset = "0x1D00738", Length = "0x64")]
	[Token(Token = "0x60005A5")]
	private void SendEvent(EventBase e, BaseEventData sourceEventData) { }

	[Address(RVA = "0x1D0179C", Offset = "0x1D0179C", Length = "0x1C")]
	[Token(Token = "0x60005A6")]
	private void SendEvent(EventBase e, Event sourceEvent) { }

	[Address(RVA = "0x1D01AD4", Offset = "0x1D01AD4", Length = "0x1D0")]
	[Token(Token = "0x60005AE")]
	private void SendKeyDownEvent(Event e, Focusable target) { }

	[Address(RVA = "0x1D01904", Offset = "0x1D01904", Length = "0x1D0")]
	[Token(Token = "0x60005AD")]
	private void SendKeyUpEvent(Event e, Focusable target) { }

	[Address(RVA = "0x1D01CA4", Offset = "0x1D01CA4", Length = "0x1AC")]
	[Token(Token = "0x60005AC")]
	private void SendTabEvent(Event e, Direction direction, Focusable target) { }

	[Address(RVA = "0x1CFFD14", Offset = "0x1CFFD14", Length = "0xA4")]
	[Token(Token = "0x600058D")]
	public override void set_panel(IPanel value) { }

	[Address(RVA = "0x1CFFDB8", Offset = "0x1CFFDB8", Length = "0x1B4")]
	[Token(Token = "0x6000595")]
	private void UnregisterCallbacks() { }

	[Address(RVA = "0x1D017B8", Offset = "0x1D017B8", Length = "0x5C")]
	[Token(Token = "0x60005A7")]
	internal void Update() { }

}


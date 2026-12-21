namespace Model.Enums;

[Flags]
public enum SlotFlags
{
    None = 0,
    Standard = 0b01,
    WithCharging = 0b10,
}

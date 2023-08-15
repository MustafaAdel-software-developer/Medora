namespace MedExchange.Common.Enums
{
    public enum SmsReceiver
    {
        None = 0,
        User=1,
        Patient=2,
        Any = User | Patient
    }
}

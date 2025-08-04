namespace PART02Q03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EmailNotificationService emailService = new EmailNotificationService();
            emailService.SendNotification("reem@example.com", "Welcome to the app!");

            SmsNotificationService smsService = new SmsNotificationService();
            smsService.SendNotification("+20123456789", "Your OTP is 456789");

            PushNotificationService pushService = new PushNotificationService();
            pushService.SendNotification("reem_device_id", "You have a new message");
        }
    }
}

namespace OrdersAPI.Adaptors
{
    public class PaymentService
    {
        public async Task<bool> ProcessPayment(decimal amount)
        {
            await Task.Delay(4000);
            return new Random().Next(0, 2) == 1;
        }
    }
}

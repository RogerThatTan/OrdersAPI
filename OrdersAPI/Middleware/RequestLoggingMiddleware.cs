namespace OrdersAPI.Middleware
{
    public class RequestLoggingMiddleware
    {

        private readonly RequestDelegate _next;  //Represent the next step in the pipeline that how we are gonna control the flow

        public RequestLoggingMiddleware(RequestDelegate requestDelegate)
        {
            _next = requestDelegate;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // some logic - Request

                Console.WriteLine($"Request:{context.Request.Path}");

                //Call the next middleware

                await _next(context);

                //Some logic - when response is going back
                Console.WriteLine($"Response:{context.Response.StatusCode}");
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                context.Response.StatusCode = 500;
                await context.Response.WriteAsJsonAsync(new
                {
                    message = " Something went wrong"
                });
            }

        }



    }
}

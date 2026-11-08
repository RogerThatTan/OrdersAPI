using System.Security.AccessControl;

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
            // some logic - Request

            Console.WriteLine("Before request");

            //Call the next middleware

           await _next(context);

            //Some logic - when response is going back
           Console.WriteLine("After response");

        }



    }
}

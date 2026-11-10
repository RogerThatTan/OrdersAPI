# Request Validation

Validation checks whether incoming request data follows the rules required by
the application. For example, an order must contain items and each item must
have a valid product ID and positive quantity.

## 1. Manual validation

Manual validation puts the rules directly inside the controller action.

```csharp
[HttpPost]
public IActionResult CreateOrder([FromBody] CreateOrderRequest? request)
{
    if (request is null ||
        request.Items is null ||
        request.Items.Count == 0)
    {
        return BadRequest("An order must contain at least one item.");
    }

    return Ok(request);
}
```

This is easy to understand for one small rule, but the controller becomes
larger as more rules are added. The same rule can also be accidentally
duplicated across multiple endpoints.

## 2. Built-in validation with data annotations

Data annotations provide declarative validation on a DTO. The rules are
declared beside the DTO properties instead of being written in the controller.

```csharp
using System.ComponentModel.DataAnnotations;

public class CreateOrderRequest
{
    [Required]
    [MinLength(1)]
    public List<OrderItem> Items { get; set; } = [];
}

public class OrderItem
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}
```

Because controllers use `[ApiController]`, invalid model state is normally
automatically returned as an HTTP `400 Bad Request` response before the action
executes.

Data annotations are a good default for simple, property-level rules. They
are less convenient for complex conditions involving several properties or
rules that depend on external services.

## 3. FluentValidation

FluentValidation is a scalable rule engine that keeps complex validation rules
in dedicated validator classes. If the package is not available through the
Visual Studio NuGet UI, install it from the terminal:

```powershell
dotnet add package FluentValidation.AspNetCore
```

Run the command from the directory containing `OrdersAPI.csproj`.

### Step 1: Create a validator class

Create a `Validators` folder and add
`CreateOrderRequestValidator.cs`:

```csharp
using FluentValidation;
using OrdersAPI.Models;

namespace OrdersAPI.Validators;

public class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
{
    public CreateOrderRequestValidator()
    {
        RuleFor(request => request.Items)
            .NotNull()
            .NotEmpty()
            .WithMessage("An order must contain at least one item.");

        RuleForEach(request => request.Items)
            .SetValidator(new OrderItemValidator());
    }
}

public class OrderItemValidator : AbstractValidator<OrderItem>
{
    public OrderItemValidator()
    {
        RuleFor(item => item.productId)
            .GreaterThan(0)
            .WithMessage("Product ID must be greater than zero.");

        RuleFor(item => item.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than zero.");
    }
}
```

### Step 2: Register FluentValidation in `Program.cs`

Add the FluentValidation namespace and register validators with dependency
injection:

```csharp
using FluentValidation;

builder.Services.AddValidatorsFromAssemblyContaining<CreateOrderRequestValidator>();
```

The validators can then be resolved by the application. Depending on the
package version and integration style, validation can be invoked manually in
the controller or through the package's ASP.NET Core auto-validation
integration. When using auto-validation, follow the package version's current
registration API and avoid registering both competing validation pipelines.

### Step 3: Use the validator manually when needed

Manual invocation is explicit and works even when automatic integration is not
configured:

```csharp
private readonly IValidator<CreateOrderRequest> _validator;

public OrdersController(IValidator<CreateOrderRequest> validator)
{
    _validator = validator;
}

[HttpPost]
public async Task<IActionResult> CreateOrder(
    [FromBody] CreateOrderRequest request)
{
    var result = await _validator.ValidateAsync(request);

    if (!result.IsValid)
    {
        return BadRequest(result.Errors);
    }

    return Ok(request);
}
```

FluentValidation is useful when rules are numerous, reusable, conditional,
cross-property, or likely to change frequently.

## 4. Validation as a pipeline concern

Validation can also be moved out of controllers into an MVC action filter. The
filter runs before the controller action and returns `400 Bad Request` when
model state is invalid.

### Step 1: Create a `Filters` folder

Create `Filters/ValidationFilter.cs`:

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace OrdersAPI.Filters;

public class ValidationFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.ModelState.IsValid)
        {
            context.Result = new BadRequestObjectResult(context.ModelState);
        }
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }
}
```

`IActionFilter` exposes a method before the action executes and another method
after it executes. Setting `context.Result` stops the action from running and
returns the validation response immediately.

### Step 2: Register the filter in `Program.cs`

Register it globally:

```csharp
using OrdersAPI.Filters;

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
});
```

The filter can also be applied to one controller or one action with
`[ServiceFilter(typeof(ValidationFilter))]` after registering it in the
dependency injection container. Global registration is convenient when every
controller should use the same validation behavior.

## Validation comparison

| Approach | How it works | Best use | Advantages | Limitations |
| --- | --- | --- | --- | --- |
| Manual validation | Controller checks values with `if` statements | One or two simple rules in a small endpoint | Fast to write and very explicit | Repeats logic and makes controllers harder to maintain |
| Data annotations | Attributes such as `[Required]` and `[Range]` are placed on DTO properties | Simple property-level DTO rules | Built into ASP.NET Core, easy to discover, automatic with `[ApiController]` | Limited for complex, conditional, or external-service rules |
| FluentValidation | Dedicated validator classes define fluent rules | Medium-to-large applications with reusable or complex rules | Scalable, testable, readable, supports conditions and cross-property rules | Requires a package and registration; integration must be configured consistently |
| Pipeline validation | An `IActionFilter` checks model state before actions run | Enforcing one validation behavior across many controllers | Centralized behavior and thin controllers | Can hide execution flow and is tied to MVC/action-filter processing |

### Which approach should be used?

- Use **manual validation** for a very small endpoint with a single local rule.
- Use **data annotations** for simple DTO constraints such as required values,
  ranges, string lengths, and regular expressions.
- Use **FluentValidation** when the application has many rules, nested DTOs,
  conditional logic, reusable validators, or cross-property validation.
- Use **pipeline validation** when validation should be enforced consistently
  for many controllers without repeating the same model-state check.

These approaches can be combined carefully. For example, data annotations can
handle basic DTO constraints while FluentValidation handles business rules.
Avoid implementing the same rule in multiple places because error messages and
maintenance can become inconsistent.

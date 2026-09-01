using System.ComponentModel.DataAnnotations;
using Application.Task.Commands.CreateTask;
using Xunit;

namespace TaskAPI.Tests;

public class CreateTaskRequestTests
{
    [Fact]
    public void Validate_WithValidRequest_ReturnsNoErrors()
    {
        var request = CreateValidRequest();

        var results = Validate(request);

        Assert.Empty(results);
    }

    [Fact]
    public void Validate_WithBlankName_ReturnsNameError()
    {
        var request = CreateValidRequest() with { Name = " " };

        var results = Validate(request);

        var error = Assert.Single(results);
        Assert.Equal("Name is required.", error.ErrorMessage);
        Assert.Contains(nameof(request.Name), error.MemberNames);
    }

    [Fact]
    public void Validate_WithPriorityOutsideAllowedRange_ReturnsPriorityError()
    {
        var request = CreateValidRequest() with { Priority = 6 };

        var results = Validate(request);

        var error = Assert.Single(results);
        Assert.Equal("Priority must be between 1 and 5.", error.ErrorMessage);
        Assert.Contains(nameof(request.Priority), error.MemberNames);
    }

    private static CreateTaskRequest CreateValidRequest() => new(
        "Prepare release",
        "Prepare the next API release.",
        3,
        DateTime.Now.AddDays(-1),
        DateTime.Now.AddDays(1),
        1,
        1,
        1,
        null);

    private static List<ValidationResult> Validate(CreateTaskRequest request) =>
        request.Validate(new ValidationContext(request)).ToList();
}

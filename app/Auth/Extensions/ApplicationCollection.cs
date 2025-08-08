namespace Auth.Extensions;

public static class ApplicationCollection
{
    public static void RegisterApllication(this WebApplication app)
    {
        app.MapOpenApi();
        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseHttpsRedirection();
        app.UseCors("all");

        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
    }
}

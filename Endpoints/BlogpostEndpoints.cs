
public static class BlogpostEndpoints
{
    public static void MapBlogpostEndpoints(
        this IEndpointRouteBuilder app)
    {
        // Alle blogposts ophalen
        app.MapGet("/api/blogposts",
            async (BlogpostService service) =>
            {
                var blogposts = await service.GetAllAsync();

                return Results.Ok(blogposts);
            });

        // Blogpost ophalen via ID
        app.MapGet("/api/blogposts/{id:int}",
            async (int id, BlogpostService service) =>
            {
                var blogpost = await service.GetByIdAsync(id);

                if (blogpost == null)
                {
                    return Results.NotFound();
                }

                return Results.Ok(blogpost);
            });

        // Blogpost aanpassen
        app.MapPut("/api/blogposts/{id:int}",
            async (int id, UpdateBlogpostDto dto, BlogpostService service) =>
            {
                var blogpost = await service.UpdateAsync(id, dto);

                if (blogpost == null)
                {
                    return Results.NotFound();
                }

                return Results.Ok(blogpost);
            });

        // Nieuwe blogpost toevoegen
        app.MapPost("/api/blogposts",
            async (CreateBlogpostDto dto, BlogpostService service) =>
            {
                var blogpost = await service.CreateAsync(dto);

                return Results.Created(
                    $"/api/blogposts/{blogpost.Id}", blogpost);
            });

        // Blogpost verwijderen
        app.MapDelete("/api/blogposts/{id:int}",
            async (int id, BlogpostService service) =>
            {
                bool deleted = await service.DeleteAsync(id);

                if (!deleted)
                {
                    return Results.NotFound();
                }

                return Results.NoContent();
            });
    }
}

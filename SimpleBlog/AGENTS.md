# SimpleBlog agent guidance

## Build and test

- Restore: `dotnet restore SimpleBlog.slnx`
- Build: `dotnet build SimpleBlog.slnx --no-restore`
- Test: `dotnet test SimpleBlog.slnx --no-build`

## Architecture

- Keep this a single Razor Pages app plus one test project.
- Use `IPostRepository`; keep the JSON implementation atomic and thread-safe.
- Apply the public publication filter in every public query.
- Use `IClock` for time-dependent behavior.
- Use `SlugPolicy` as the only slug normalization implementation.

## Security

- `/Admin` requires authentication; only Login is anonymous.
- Do not add public registration.
- Never hard-code admin credentials; use user-secrets/environment configuration.
- Do not render post content with `Html.Raw`.
- Keep Razor Pages anti-forgery protection enabled.

## Definition of done

- Build succeeds.
- All tests pass.
- Draft and future posts remain inaccessible publicly.
- Anonymous requests cannot mutate admin data.

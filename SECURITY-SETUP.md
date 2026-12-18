# Local setup (secrets are no longer stored in the repo)

The API refuses to start without a JWT signing key of at least 32 characters.

```bash
dotnet user-secrets init
dotnet user-secrets set "JwtSettings:SecretKey" "<new random value, 32+ chars>"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<connection string for a least-privilege SQL login, not sa>"
```

On a server, use environment variables instead: `JwtSettings__SecretKey` and
`ConnectionStrings__DefaultConnection`.

Staff (admin) tokens now carry an `Admin` role. Admins must log in again after this change.

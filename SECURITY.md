# Security

Labby is in development and has no release yet. Only the `main` branch receives
fixes. It is not ready for production.

## Report a vulnerability

Do not describe it in a public issue or pull request.

On GitHub, open the **Security** tab and choose **Report a vulnerability**. Say
what you found, how to reproduce it and what an attacker could do.

## How access works

Keycloak issues the tokens. Menu accepts only tokens for `menu-api`, Tenant only
tokens for `tenant-api`.

| Who | Can do |
|---|---|
| restaurant owner | read and change the menu of one restaurant |
| Labby staff | read and create restaurants |
| voice agent | read restaurants, and read the menu of any restaurant |

An owner's restaurant comes from the `tenant_id` claim, which only a Keycloak
administrator can set. The voice agent names the restaurant with the
`X-Tenant-Id` header; the header is ignored for every other client.

This makes the voice agent's client secret a very sensitive one: whoever has it
can read every restaurant and every menu.

## Secrets

- No password or key is stored in the repository.
- Aspire generates the passwords of the sample users and the voice agent's secret
  on your computer. You choose the database password with `dotnet user-secrets`.
- If a secret is committed, change it. Removing the commit is not enough.

## Before production

The current setup is for local development. At least these points are open:

- The Keycloak realm has sample users and `localhost` addresses.
- Database migrations run at startup only in `Development`.
- There is no API gateway and no rate limiting.
- Orders will hold customers' names or phone numbers: decide how long to keep
  them and keep them out of the logs.

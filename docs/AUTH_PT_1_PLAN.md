Implementation Plan:


Yes. I would approach this as an account-management feature first, with JWT issuance treated as a later boundary around it. The main design goal is to keep:

Identity and password handling in http://ASP.NET  Core Identity.

Account use cases in your application layer.

HTTP concerns in the API.

Frontend interaction in Next.js.

Trading and portfolio ownership in your domain model.

The repository currently has a plain AppDbContext, no visible Identity models, and no user-management services. The existing TradeSignal model already references userId and portfolioId, so account management should become the foundation for those ownership relationships. The repository search results may be incomplete; additional code can be inspected through the repository’s GitHub code search.

1. Start by deciding what “user” means

Before designing tables, separate these concepts:

Identity user

This answers:

Who is logging in?

It usually contains:

User ID

Email

Username, if you need one

Password hash

Email-confirmation state

Account lockout state

Security/concurrency values

Created and updated timestamps

Application profile

This answers:

What information does QuasarQuant want to store about this person?

Examples:

Display name

Time zone

Preferred currency

Risk profile

Trading experience

UI preferences

I would not overload the Identity user with every product-specific field. Keep authentication data and application profile data conceptually separate.

A useful relationship is:

IdentityUser
    1 ─── 1
ApplicationUserProfile

The Identity user handles account security. The profile handles QuasarQuant-specific information.

2. Tables to consider

A. Identity tables

If you use http://ASP.NET  Core Identity, you normally do not manually design a password table. Identity supplies a standard schema similar to:

AspNetUsers
AspNetRoles
AspNetUserRoles
AspNetUserClaims
AspNetUserLogins
AspNetUserTokens
AspNetRoleClaims

The exact names can be changed, but the concepts are important.

AspNetUsers

This is the main account table.

It generally contains:

Primary key

User name

Normalized user name

Email

Normalized email

Email confirmation flag

Password hash

Phone number and confirmation state, if used

Lockout information

Failed-access count

Security stamp

Concurrency stamp

You should not create a separate plaintext-password column.

AspNetRoles

Useful if you later have roles such as:

User
Administrator
Researcher
Support

You may not need many roles initially, but Identity can support them without requiring a separate custom authorization system.

AspNetUserRoles

Joins users to roles.

User A ─── UserRole ─── Administrator

Claims and external-login tables

These support:

Custom claims

External providers such as Google or GitHub

Per-user tokens

You may not use them immediately, but Identity usually expects them as part of its standard model.

B. Application profile table

Consider a separate table such as:

UserProfiles

Possible fields:

UserId

DisplayName

TimeZone

PreferredCurrency

CreatedAt

UpdatedAt

The important design choice is that UserProfiles.UserId should reference the Identity user ID.

You need to decide whether every user automatically receives a profile during registration or whether the profile is created later when the user completes onboarding.

For your application, creating a minimal profile during registration is probably simpler.

C. Portfolio table

Your future portfolio model should likely contain:

Portfolios

Possible fields:

Id

UserId

Name

Description

BaseCurrency

CreatedAt

UpdatedAt

IsArchived

The relationship would be:

User
  └── UserProfile
  └── Portfolios
        └── TradeSignals

The UserId on Portfolios is important even if the portfolio is reachable through another relationship. It makes ownership checks explicit and easier to enforce.

D. Refresh-session table

This is optional for the first account-management milestone.

If you later support refresh tokens or multiple active sessions, consider a table such as:

UserSessions

or:

RefreshTokens

Typical fields include:

Session or token ID

User ID

Hashed refresh token

Created timestamp

Expiration timestamp

Revoked timestamp

Replaced-by token ID

Device description

IP address, if you decide to store it

User agent, if useful

Do not store raw refresh tokens.

This table lets users:

Log out a single device

Log out all devices

View active sessions

Revoke a compromised session

You do not necessarily need this before basic registration and login work.

E. Verification and password-reset data

Email verification and password reset are also important, but they do not always require custom persistent tables.

http://ASP.NET  Identity has token-provider mechanisms for these workflows. You should decide whether:

Identity-managed tokens are sufficient, or

You need your own table for auditability, expiration, and one-time-use tracking.

For a first implementation, avoid inventing custom verification-token tables unless you have a specific requirement.

3. Models to think about

You will probably need several different model categories.

Persistence models

These represent database records.

Examples:

ApplicationUser
UserProfile
Portfolio
RefreshToken or UserSession

ApplicationUser should extend the Identity user type rather than duplicating password-related fields.

Request models

These represent data received from a client.

Examples:

RegisterRequest
LoginRequest
UpdateProfileRequest
ChangePasswordRequest
ForgotPasswordRequest
ResetPasswordRequest

These should contain only the fields the client is allowed to submit.

For example, a registration request may contain:

Email

Password

Password confirmation

Optional display name

It should not contain:

User ID

Password hash

Roles

Email-confirmed flag

Account lockout state

Response models

These are safe objects returned to the frontend.

Examples:

AccountResponse
CurrentUserResponse
LoginResponse

Avoid returning the complete Identity user object directly. It may expose fields that are not appropriate for clients.

Internal result models

Your application layer may benefit from result types that express:

Successful registration

Duplicate email

Invalid password

Locked account

Invalid login

Email confirmation required

This prevents controllers from containing all of the business logic.

4. Services you will probably need

I would avoid creating one large UserService that handles everything. Account management has several distinct responsibilities.

IAccountService

This coordinates account-level use cases such as:

Registering a user

Retrieving the current user

Updating profile information

Deactivating an account

It should not know how HTTP works.

It may depend on Identity abstractions and profile persistence.

IAuthenticationService

This handles authentication-specific operations:

Validating login credentials

Determining whether an account is locked

Generating an access token

Generating or rotating refresh tokens later

Returning authentication results

It should not be responsible for creating portfolios or applying trading rules.

IPasswordService

You may not need to create this as a separate abstraction if http://ASP.NET  Identity already provides the required behavior.

If you do introduce one, its purpose should be to hide password operations such as:

Creating password hashes

Verifying passwords

Changing passwords

Checking password policy

Do not implement the hashing algorithm yourself.

IUserProfileService

This handles QuasarQuant-specific profile data:

Creating a profile

Updating display preferences

Reading profile information

Managing onboarding state

This should be separate from the Identity user manager because profile information is product data rather than authentication infrastructure.

ICurrentUser

This is useful once authenticated requests begin accessing application data.

It answers:

Is the request authenticated?
What is the current user ID?
What roles or claims does the current user have?

Your application services can depend on this abstraction instead of directly accessing HttpContext.

ITokenService

This is useful if your API issues JWTs itself.

Its responsibility would be:

Constructing token claims

Applying issuer and audience information

Setting expiration

Signing the token

Possibly creating refresh tokens

It should not validate passwords or persist users. Those are different responsibilities.

IUserRepository

If you use http://ASP.NET  Identity, you may not need a custom repository for basic user operations. Identity already provides:

UserManager

SignInManager

Role managers

Identity stores

A custom repository may become useful for application-specific profile or account queries, but adding one merely to wrap every Identity call could create unnecessary abstraction.

5. Suggested responsibility boundaries

A clean flow might look like this:

flowchart LR
    NextJS[Next.js frontend] --> AuthController[ASP.NET API controller]
    AuthController --> AccountService[Account service]
    AuthController --> AuthService[Authentication service]
    AccountService --> UserManager[ASP.NET Identity]
    AuthService --> SignInManager[ASP.NET Identity]
    AccountService --> ProfileStore[Profile persistence]
    UserManager --> Database[(PostgreSQL)]
    ProfileStore --> Database
    AuthService --> TokenService[JWT token service]

The responsibilities are:

Layer

Responsibility

Next.js 

Collects form data, calls API, manages frontend session state 

API controller 

Translates HTTP into an application call 

Account service 

Coordinates registration and account-management use cases 

Authentication service 

Validates credentials and creates authentication results 

Identity 

Handles users, password hashes, lockout, and security state 

Token service 

Creates JWT access tokens 

Profile service 

Manages QuasarQuant-specific user profile data 

Database 

Persists account and domain data 

6. Registration flow

Conceptually, registration could work like this:

sequenceDiagram
    participant Browser as Next.js
    participant API as ASP.NET API
    participant Account as Account Service
    participant Identity as ASP.NET Identity
    participant DB as PostgreSQL

    Browser->>API: Submit email, password, profile details
    API->>Account: Register request
    Account->>Identity: Validate and create user
    Identity->>DB: Store user and password hash
    Account->>DB: Create application profile
    Account-->>API: Registration result
    API-->>Browser: Success or validation errors

Important points:

The frontend sends a password only over HTTPS.

The API passes the password to Identity.

Identity hashes the password.

The raw password is not stored.

The application profile is created separately.

The response contains safe account information only.

You need to decide whether registration immediately authenticates the user or requires email confirmation first.

That last decision affects the user experience and security model.

7. Login flow

The login flow is separate from registration:

sequenceDiagram
    participant Browser as Next.js
    participant API as ASP.NET API
    participant Auth as Authentication Service
    participant Identity as ASP.NET Identity
    participant Token as Token Service

    Browser->>API: Submit email and password
    API->>Auth: Authenticate request
    Auth->>Identity: Check account and password
    Identity-->>Auth: Success, failure, or locked out
    Auth->>Token: Create access token
    Token-->>Auth: JWT
    Auth-->>API: Authentication result
    API-->>Browser: Token/session response

The login service should consider:

Does the user exist?

Is the account locked?

Is the email confirmed?

Is the password correct?

Should failed attempts be counted?

Should a refresh session be created?

What safe error should be returned?

Avoid returning overly specific errors such as:

That email address exists, but the password is incorrect.

Depending on your threat model, generic login errors are safer.

8. How Next.js fits in

Your repository documentation currently describes a Blazor Server frontend, while you are now referring to a Next.js frontend server. That is an architectural decision you should settle early.

There are two common options.

Option A: Next.js acts as a backend-for-frontend

flowchart LR
    Browser --> NextJS[Next.js server]
    NextJS --> API[ASP.NET API]
    API --> Database

In this design:

The browser talks to Next.js.

Next.js talks to the http://ASP.NET  API.

Next.js stores the session in an HTTP-only secure cookie.

The JWT can remain on the server side rather than being exposed to browser JavaScript.

This can reduce token exposure in the browser, but introduces server-side session and proxy responsibilities.

Option B: Browser calls the http://ASP.NET  API directly

flowchart LR
    Browser --> API[ASP.NET API]
    API --> Database

In this design:

The browser receives or manages the access token.

The browser sends Authorization: Bearer ... to the API.

You must carefully decide where tokens are stored.

CORS becomes more important.

XSS risk becomes more relevant if tokens are stored in browser-accessible storage.

For a Next.js application, the first model is often easier to reason about if your goal is to avoid exposing tokens directly to browser JavaScript. But it requires you to explicitly define how Next.js forwards requests and handles session expiration.

The important thing is not to let both Next.js and http://ASP.NET  independently “own” authentication without a clear boundary.

9. How other parts of the app should use the user

Once login is established, other application features should not receive a user ID from the client and trust it.

For example, a portfolio request might contain:

Portfolio ID

The server obtains the user ID from the authenticated session or JWT:

Current user ID + requested portfolio ID

Then it asks the application layer whether that portfolio belongs to the current user.

The flow should look like:

flowchart LR
    Request --> AuthenticatedIdentity[Authenticated user identity]
    AuthenticatedIdentity --> PortfolioService
    Request --> PortfolioService
    PortfolioService --> OwnershipCheck
    OwnershipCheck --> PortfolioRepository
    PortfolioRepository --> Database

This is where your existing TradeSignal.userId becomes meaningful. It should represent persisted ownership that is checked against the authenticated identity.

10. Suggested development phases

You asked not to be told exactly what to do, so I would think about the work in phases rather than individual implementation commands.

Phase 1: Account foundation

Decide:

What identifies a user?

Is email unique?

Is email confirmation required?

Is a username needed?

What profile fields belong to QuasarQuant?

Is account deletion soft deletion or permanent deletion?

Phase 2: Persistence

Design:

Identity tables

Application profile table

Relationship between user and profile

Future relationship between user and portfolio

Whether sessions and refresh tokens are in scope

Phase 3: Registration

Define:

Input validation

Password policy

Duplicate-account behavior

Profile creation

Email-verification behavior

Registration response

Phase 4: Login

Define:

Credential validation

Lockout behavior

Session/token creation

Error responses

Session expiration

Phase 5: Current-user access

Define how the rest of the API learns:

Who is the current user?

This is where an ICurrentUser abstraction becomes useful.

Phase 6: Domain ownership

Apply the authenticated identity to:

Portfolios

Signals

Backtests

Paper trades

User preferences

Phase 7: Account lifecycle

Add:

Change password

Forgot password

Email verification

Account deactivation

Session revocation

Optional MFA

11. Questions to answer before implementing

These decisions will affect your models and services:

Is the email address the login identifier?

Will users need usernames?

Must email addresses be verified before login?

Should registration automatically create a default portfolio?

Does every user get one portfolio or multiple portfolios?

Will users be able to delete their accounts?

Should account deletion be soft deletion?

Will the Next.js server proxy all API requests?

Will JWTs be exposed to browser JavaScript?

Do you need multiple active sessions per user?

Do you need external login providers?

Which fields belong to Identity, and which belong to the QuasarQuant profile?

Will administrators manage users?

Do you need MFA immediately, or can it be a follow-up?

My strongest recommendation is to resolve the Next.js versus existing Blazor Server architecture before implementing the frontend session flow. The account tables and application services can remain largely the same, but the way tokens or cookies move between the browser, Next.js, and http://ASP.NET  API will be different.
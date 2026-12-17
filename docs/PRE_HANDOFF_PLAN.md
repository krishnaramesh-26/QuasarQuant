## Handoff plan: stop before auth endpoints and JWT creation


1. Write down the model decisions: username rules, email uniqueness, required name fields, whether registration must create a profile, idle timeout, and maximum session lifetime.

2. Extend ApplicationUser: add account-level first and last name with suitable requiredness and length constraints.

3. keep the existing profile relationship: confirm the intended optional/required profile lifecycle. If every account must have a profile, ensure registration creates one; the current database relationship alone does not require every user to have one.

4. Add the refresh-token entity: define its user relationship, hashed token storage, timestamps, rotation/revocation fields, and session grouping. Configure appropriate indexes, including a unique index for the token hash.

5. Configure Identity’s data rules: unique email, username rules, password policy, and lockout policy. These settings are separate from adding database columns.

6. Prepare email-confirmation infrastructure: use Identity’s token provider, configure an email sender, and make Data Protection keys persistent where the app runs in containers.

7. Choose and apply a database-schema strategy: the API currently uses EnsureCreatedAsync() in Development, which does not update an existing schema. Decide whether to use migrations before persisting real account/session data; don’t mix migrations and EnsureCreated for the same database.

8. Verify the model: build the project, create or apply the schema using the chosen strategy, and check that Identity users, profiles, and refresh sessions have the expected keys, relationships, and uniqueness constraints.

9. Add focused tests: cover one-profile-per-user, multiple refresh sessions per user, unique email/username constraints, and refresh-token expiry/revocation rules.

At that point, the data and persistence foundation is ready to hand off. Auth endpoints, JWT creation, and JWT bearer verification remain out of scope for this stage. The relevant current files are ApplicationUser.cs, UserProfile.cs, CreateUserAccountRequestDto.cs, and AUTH_PT_1_PLAN.md.
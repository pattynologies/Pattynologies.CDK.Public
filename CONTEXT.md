# CDK Public

MIT construct library for Zoho SMTP Lambdas.

## Language

**EmailLambdaConstruct**:
.NET Lambda plus `GrantRead` on an injected Zoho SMTP app-password secret. Uses platform `BaseConstruct` ids (`Email-{Name}-Construct-{Env}`) so Contact and Admin stay on the existing CloudFormation resources. Does not create `{AppName}/Zoho/...` and does not add a Function URL.
_Avoid_: a second Zoho secret per function; `AddFunctionUrl` on this construct.

**SmtpSettings**:
Caller-supplied SMTP `Host`, `Port`, and `User`. Required on `EmailLambdaConstructProps`. No package defaults.
_Avoid_: Zoho or mailbox defaults in this library.

**ZohoSmtpEnvironment**:
The `ZohoSmtp*` map `Mikepattyn.Email` reads.
_Avoid_: a second host/user/from key scheme.

## Boundaries

- Owns `EmailLambdaConstruct` and the `examples/` CDK app (bare `RestApi` + this construct).
- Does not own the Zoho secret (`PattynologiesBackendStack` creates `Pattynologies/Zoho/SmtpAppPassword/{Environment}`).
- Does not own Contact or invoice templates.

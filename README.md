# Pattynologies.CDK.Public

MIT .NET 10 CDK constructs for sending mail through [Mikepattyn.Email](https://github.com/pattynologies/Mikepattyn.Email) (Zoho SMTP).

## Construct

`EmailLambdaConstruct` is a .NET Lambda plus Zoho env vars and `GrantRead` on an injected secret. Same shape Pattynologies Contact and Admin use behind API Gateway. It does not create a Function URL or `{AppName}/Zoho/...`.

Provide `FromAddress`, `FromDisplayName`, and `Smtp` (`Host`, `Port`, `User`). The package does not default those values.

## Example

A minimal CDK app: one stack, a Secrets Manager secret, `EmailLambdaConstruct`, and a bare `RestApi` `POST /contact`.

```bash
cd examples
cdk synth
```

## Build and test

```bash
dotnet test ../Pattynologies.CDK.sln
```

## License

MIT

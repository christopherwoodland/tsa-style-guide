# Security

## Reporting a vulnerability

Please do not report security vulnerabilities through public GitHub issues.

Report vulnerabilities through Microsoft Security Response Center (MSRC):

- [MSRC vulnerability submission portal](https://msrc.microsoft.com/create-report)

If you prefer email, contact [secure@microsoft.com](mailto:secure@microsoft.com).

## Secret handling requirements

- Do not store secrets in source control.
- Use local user secrets or environment variables for development.
- Use managed identities and Azure Key Vault in hosted environments.

## Repository-specific guidance

- Local setup: [DEVELOPER_SETUP.md](DEVELOPER_SETUP.md)
- Incident response and cleanup: [SECURITY_ALERT.md](SECURITY_ALERT.md)
- Security summary: [SECURITY_SUMMARY.md](SECURITY_SUMMARY.md)

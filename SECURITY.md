# Security Policy

## Supported Versions

We release patches for security vulnerabilities for the following versions:

| Version | Supported          |
| ------- | ------------------ |
| 1.x.x   | :white_check_mark: |
| < 1.0   | :x:                |

## Reporting a Vulnerability

**Please do not report security vulnerabilities through public GitHub issues.**

If you discover a security vulnerability in RaiderRed Community Edition, please report it privately to help us address it before public disclosure.

### How to Report

1. **Email**: Send details to [security@yourdomain.com] (replace with actual contact)
2. **Include**:
   - Description of the vulnerability
   - Steps to reproduce
   - Potential impact
   - Suggested fix (if available)
   - Your contact information for follow-up

### What to Expect

- **Acknowledgment**: Within 48 hours
- **Initial Assessment**: Within 5 business days
- **Fix Timeline**: Varies by severity
  - **Critical**: Immediate priority
  - **High**: Within 30 days
  - **Medium**: Within 90 days
  - **Low**: Next release cycle

### Disclosure Policy

- We follow **coordinated disclosure** principles
- Security advisories will be published after fixes are available
- We will credit researchers who responsibly disclose vulnerabilities (unless they prefer anonymity)

## Security Best Practices for Users

### Running RaiderRed Safely

1. **Authorized Testing Only**: Only scan systems you own or have explicit permission to test
2. **Least Privilege**: Run RaiderRed with minimum necessary permissions
3. **Update Regularly**: Keep RaiderRed updated to the latest version
4. **Secure Storage**: Protect scan results and SQLite databases with appropriate file permissions
5. **Network Isolation**: Consider running scans from isolated network segments when possible

### API Key Security

If using external API integrations:

- **Never commit** API keys to version control
- Store keys in environment variables or secure configuration
- Rotate keys regularly
- Use read-only API keys when possible

### SQLite Database Security

- Set appropriate file permissions on `.db` files
- Consider encrypting databases at rest for sensitive environments
- Implement backup and recovery procedures

## Known Limitations

RaiderRed Community Edition is provided "as is" for security research and authorized penetration testing. Users are responsible for:

- Complying with all applicable laws and regulations
- Obtaining proper authorization before scanning systems
- Securing their own infrastructure and data

## Security Updates

Subscribe to security advisories:

- Watch this repository for security announcements
- GitHub Security Advisories
- Release notes for each version

---

Thank you for helping keep RaiderRed and its users safe!

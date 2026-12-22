# Security policy

## Supported versions

Only the latest release receives fixes.

## Reporting a vulnerability

Please do not open a public issue. Use GitHub's private reporting instead: **Security → Report a vulnerability** on the repository page.

Describe what you found, how to reproduce it and which version is affected. You can expect a first answer within a week.

## What the app handles

The app stores the TV authorization mark encrypted with DPAPI for the current Windows user, and never writes the ADB pairing code to the log. It makes network requests only to the TV you configure, to `github.com` to check for updates and download them, and, on demand, to `dl.google.com` to download Android Platform-Tools. It has no telemetry.

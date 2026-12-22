# Security policy

## Supported versions

Only the latest release receives fixes.

## Reporting a vulnerability

Please do not open a public issue. Use GitHub's private reporting instead: **Security → Report a vulnerability** on the repository page.

Describe what you found, how to reproduce it and which version is affected. You can expect a first answer within a week.

## What the app handles

The app stores TV pairing secrets (webOS client-key, Tizen token) encrypted with DPAPI for the current Windows user, and never writes them to the log. It makes network requests only to the TV you configure and, on demand, to `dl.google.com` to download Android Platform-Tools. It has no telemetry.

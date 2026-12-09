# Security policy

**LAST SIGNAL** — D24 release candidate.

## Reporting a vulnerability

This is a single-player offline game, not a service. Security-relevant reports would
therefore concern the build tooling, the asset import pipeline, or anything that could
execute code on a machine that opens the project.

If you find such an issue:

1. **Do not open a public issue.**
2. Use GitHub's private advisory form:
   `https://github.com/Ridma-kithara/LAST-SIGNAL/security/advisories/new`
3. Describe the affected path, the impact, and the smallest reproduction you can.

Please allow a reasonable period for a fix before any public disclosure.

## Scope

In scope:

- the Unity project and its editor/runtime scripts (`UnityProject/Assets/_Project`),
- the build pipeline and any scripts it invokes,
- shipped asset files that could be interpreted as executable content.

Out of scope:

- Unity Editor or Unity runtime vulnerabilities (report those to Unity),
- the operating system or graphics driver,
- deliberately destructive local actions performed by someone with write access to
  their own checkout.

## Credentials and secrets

No credentials, access tokens, API keys or private keys are stored in this repository.
The project is built and verified locally; it makes no authenticated network calls at
runtime. If you find a secret in the history, report it privately — do not paste it into
an issue.

## Supported versions

| Version | Supported |
|---|---|
| D24 release candidate | Yes — this repository |
| D23 and earlier | No — preserved for reference in `Documentation/` only |

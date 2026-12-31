# Security

Please do not open a public issue for a security problem. Write to [support@husnexa.pk](mailto:support@husnexa.pk) and say how it can be repeated.

Only the newest version gets fixes.

- No account, ads or tracking. The pages are blocked from loading anything from the internet. Microsoft WebView2, which draws them, may send Microsoft its own diagnostic data; see [Privacy](README.md#privacy).
- The program itself contacts only GitHub: about once a day, when the settings are open, for the newest version number, and for the new file when you click **Update**. The file must match the SHA-256 that GitHub gives, or nothing is changed. That catches a damaged or altered download, not a release changed by someone with access to the GitHub account. The check can be turned off in the settings.
- No driver, and it does not ask for administrator rights.
- The program is not signed. Download it only from [Releases](https://github.com/Husnexa/Clockvista/releases/latest) and compare its SHA-256 with the one in the release notes.

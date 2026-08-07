# receipt-pdf-text

PDF text extraction CLI using iText7 `LocationTextExtractionStrategy`.

Public repository (canonical source for this tool):
<https://github.com/animaworks-dev-team/receipt-pdf-text>

## Requirements

- .NET 8 SDK

## Build

```bash
dotnet build -c Release
```

## Usage

```bash
dotnet run -c Release -- path/to/file.pdf
# or after publish:
./receipt-pdf-text path/to/file.pdf
```

Extracted text is written to stdout (UTF-8, no BOM). Errors go to stderr.

Exit codes:

| Code | Meaning |
|------|---------|
| 0 | Success |
| 1 | Argument error (wrong args / file not found) |
| 2 | PDF parse failure |

## Publish (self-contained single file)

```bash
dotnet publish -c Release -r linux-x64 --self-contained \
  -p:PublishSingleFile=true -o ./publish
```

Do not enable `PublishTrimmed`; iText7 relies on reflection.

## Dependencies

- [itext7](https://www.nuget.org/packages/itext7/) **7.1.16** (version pinned; do not upgrade)

## License

AGPLv3. See [LICENSE](LICENSE).

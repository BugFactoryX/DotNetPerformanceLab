# Headless CLI instructions

- Keep the CLI dependent on Core and the .NET runtime. See ARCH-001.
- Keep stdout for requested data and stderr for diagnostics. Validate the complete argument sequence. Keep JSON, exit codes and stable IDs compatible. See TEST-003.
- Resolve implemented scenarios through the Core catalog. Exercise redirected streams and launch the built executable from a different working directory in process tests.

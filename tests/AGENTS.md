# Test instructions

- Keep deterministic catalog and contract tests in UnitTests. Keep executable process and terminal tests in CliTests. Use descriptive behavior and outcome names with separate arrange, act and assert phases.
- Use the test APIs to fix terminal capabilities, width and key input. Use per-test writers and directories. Use redirected child processes to verify JSON, exit codes and stderr under CI conditions.
- Keep test-only dependencies scoped to the test project. Follow TEST-001 through TEST-003 and report the stage each check actually exercised.

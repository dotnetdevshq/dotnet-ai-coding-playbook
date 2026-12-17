# .NET AI Coding Playbook

Rules, guardrails, and a template that keep AI-written .NET code up to your standards.

> **Status: version 1.** The root rules, build guardrails, a Clean Architecture sample solution, data access with EF Core, and the rules for all four layers and for the tests are in place. The companion guide is live at [dotnetdevs.io/playbook](https://dotnetdevs.io/playbook/), starting with a Foundations page. The optional UI layer comes later. See [Roadmap](#roadmap) for details.

## Quick start

There are two ways in: run the sample as it is, or take one rule and its check into a repository you already have.

### Try the sample

You need:

- The .NET 11 SDK. `global.json` pins it.
- The .NET 10 runtime, to run the `net10.0` tests. Installing the .NET 10 SDK also installs it.

Clone the repository and run these commands from its root:

```bash
dotnet restore
dotnet build --no-restore
dotnet test --no-build
dotnet format --verify-no-changes
```

All four succeed on a fresh clone. They are the same commands that CI runs on every pull request, and the same loop an agent must pass before its work is done. The [Foundations page](https://dotnetdevs.io/playbook/foundations/) explains why. To change the playbook itself, see [CONTRIBUTING.md](CONTRIBUTING.md).

### Use one rule in your own repository

Start with one rule and the check behind it, not the whole template. The application layer's package rule is a good first one:

- **The rule:** in [`src/Application/AGENTS.md`](src/Application/AGENTS.md), the application layer uses only `Domain` and `Microsoft.Extensions.DependencyInjection.Abstractions`.
- **The check:** `ApplicationUsesOnlyDomainAndDependencyInjectionAbstractions` in [`tests/ArchitectureTests/LayerDependencyTests.cs`](tests/ArchitectureTests/LayerDependencyTests.cs), with the `AssertUsesOnly` and `IsPartOfDotNet` helpers in the same file.

1. Copy the rule into the `AGENTS.md` of your matching project, and the test and its helpers into an xUnit test project that references that project.
2. Change the type the test starts from and the list of allowed assemblies to match your project's boundaries.
3. Break the rule once on purpose: add a package the layer must not use, and use one of its types. The check only sees assemblies that the compiled code uses, so a reference alone does not fail it.
4. Run `dotnet test` and watch the check fail with a message that names the package.
5. Undo the change, run `dotnet test` again, and see it pass.

The [worked example on the Foundations page](https://dotnetdevs.io/playbook/foundations/#worked-example) shows this check catching a package that the older test missed.

## Why this exists

AI coding agents write .NET code quickly. Without clear rules and automatic checks, they also break layer boundaries, write inefficient queries, skip tests, and drift away from the conventions of the codebase they are working in.

This playbook treats that as an engineering problem, not a prompting problem. It combines two things:

1. **Rules the agent reads**, so it knows how the codebase is meant to be built.
2. **Guardrails the build enforces**, so a violation fails whether or not the agent read the rules.

## What it contains

- **Agent instructions in `AGENTS.md`.** One root file with the rules that apply everywhere, plus one file per layer with the rules for that layer only.
- **Guardrails that work without any AI tool.** `.editorconfig`, analyzers with warnings treated as errors, architecture tests, and a CI workflow.
- **A small Clean Architecture sample solution.** Domain, Application, Infrastructure (EF Core), and API projects with unit, integration, and architecture tests, so every rule has real code to apply to.
- **The reasoning behind each rule**, on the [playbook pages at dotnetdevs.io](https://dotnetdevs.io/playbook/), so you can decide which rules fit your team and adapt the rest.

## Principles

- **Tool-agnostic.** The playbook uses [`AGENTS.md`](https://agents.md), an open format read by many AI coding tools. It does not favor or depend on any single tool.
- **Enforce, don't just instruct.** A rule that matters is backed by an analyzer, a test, or a build gate wherever that is possible.
- **Small and adaptable.** The sample is deliberately small. Copy what helps and change what does not fit.
- **Explained, not just listed.** Every rule comes with its reason. Opinions are labeled as opinions, and sources are linked.

## Roadmap

| Step | Status |
|---|---|
| Repository setup and README | Done |
| Root `AGENTS.md`, `SECURITY.md`, license, `.editorconfig` | Done |
| Build guardrails and CI workflow | Done |
| Clean Architecture sample solution (skeleton) | Done |
| .NET 10 and .NET 11 multi-targeting | Done |
| Data access with EF Core (SQLite) and its rules in `src/Infrastructure/AGENTS.md` | Done |
| API layer rules in `src/Api/AGENTS.md` | Done |
| Application and domain rules in `src/Application/AGENTS.md` and `src/Domain/AGENTS.md` | Done |
| Testing rules in `tests/AGENTS.md` | Done |
| Contributing guide (`CONTRIBUTING.md`) | Done |
| Companion guide on dotnetdevs.io: hub and four layer pages | Done |
| Foundations page (repository setup, instruction files, the verification loop) | Done |
| UI layer (optional variant) | Later |

## Companion guide

The [.NET AI Coding Playbook on dotnetdevs.io](https://dotnetdevs.io/playbook/) explains the reasoning behind the rules. Start with the foundations, then go one page per layer:

- [Foundations](https://dotnetdevs.io/playbook/foundations/)
- [Data access (EF Core)](https://dotnetdevs.io/playbook/data-access/)
- [API layer](https://dotnetdevs.io/playbook/api/)
- [Application and domain](https://dotnetdevs.io/playbook/application-and-domain/)
- [Testing](https://dotnetdevs.io/playbook/testing/)

The rule files in this repository are the source of truth. The site shows a snapshot of them at one commit.

## Contributing

Issues and pull requests are welcome. [CONTRIBUTING.md](CONTRIBUTING.md) explains which changes fit the playbook, how to set up the solution, and how to write a rule. For a security problem, follow [SECURITY.md](SECURITY.md) instead of opening an issue.

Branching follows trunk-based development:

- `main` is the trunk and should always be in a working state.
- Every change is made on a short-lived branch and merged into `main` through a pull request.
- Branches are small and merged quickly. There are no long-lived development or release branches.

## License

Released under the [MIT License](LICENSE).

## About

Maintained by [dotnetdevs.io](https://dotnetdevs.io), home of the .NET Developers community and The .NET Insider newsletter.

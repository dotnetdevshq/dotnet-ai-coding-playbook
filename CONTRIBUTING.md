# Contributing

Thank you for helping improve the .NET AI Coding Playbook. This file explains which changes fit the playbook and how to make one.

The rules in `AGENTS.md` apply to every contributor, people and AI agents alike. Read the root `AGENTS.md` first, and the `AGENTS.md` in any folder you change.

## What you can contribute

- **Fixes to a rule.** A rule that is wrong, out of date for .NET 10 or .NET 11, unclear, or missing its reason.
- **New rules.** A rule that keeps AI-written code in a Clean Architecture .NET project up to standard. Open an issue first (see [Before you start](#before-you-start)).
- **Guardrails.** An analyzer setting, an architecture test, or a CI check that enforces a rule that today is only written down.
- **Sample code.** A bug in the sample solution, or a small change that a rule needs as an example.
- **Documentation.** Typos, broken links, and unclear wording in the README and the rule files.
- **Reports of agent behavior.** An AI coding agent that ignored or misread a rule in this repository. Say which tool and model you used, what you asked for, and what the agent did.

## What is out of scope

The template stays small so that it is easy to copy. These changes are not accepted unless an issue agrees on them first:

- New projects, another database provider, or another target framework.
- Rules for one AI tool only. The rules live in `AGENTS.md`. A tool that needs its own file name gets a thin pointer, like `CLAUDE.md`, never a copy of the rules.
- A user interface layer. It is on the roadmap as an optional variant for later.
- New NuGet packages without a stated reason.

## Before you start

- For a typo, a broken link, or a small fix, open a pull request directly.
- For a new rule, a changed rule, a new guardrail, or anything larger, open an issue first and describe the problem it solves. This saves you work if the change does not fit the playbook.
- For a security problem, do not open an issue. Follow [SECURITY.md](SECURITY.md).

## Set up the solution

You need:

- The .NET 11 SDK (see `global.json`).
- The .NET 10 runtime, to run the `net10.0` tests.

Fork the repository, clone your fork, and run these commands from the repository root:

```bash
dotnet restore
dotnet build --no-restore
dotnet test --no-build
dotnet format --verify-no-changes
```

All four must succeed before you open a pull request. CI runs the same commands on every pull request.

## Make the change

- Work on a short-lived branch named by type, for example `feat/...`, `fix/...`, `docs/...`, `test/...`, `chore/...`, or `ci/...`.
- Keep each pull request small and focused on one change.
- Write commit subjects in the imperative mood, such as "Add architecture tests".
- Follow the working rules and the definition of done in `AGENTS.md`. In short: add tests for every change in behavior, never weaken a check to get a green build, and update the README roadmap when your change affects it.

## Write a rule

A rule in this playbook has three parts:

1. **The rule**, written as an instruction that an agent can follow.
2. **The reason**, starting with "Why:". The reason lets readers decide whether the rule fits their team.
3. **The enforcement**, where possible: an analyzer, an architecture test, or a CI step that fails when the rule is broken. Name the test in the rule, as the existing rule files do.

Also:

- Put the rule in the narrowest `AGENTS.md` it applies to. The root file is for rules that apply everywhere.
- Label opinions as opinions. Each layer file has an "Opinions" section for choices that other teams may reasonably make differently.
- Link to official documentation for claims about .NET, EF Core, or ASP.NET Core behavior. Do not describe an API or a package version you have not checked.
- Follow the documentation style in `AGENTS.md`: plain English, no em-dashes, and no claims about things the repository does not contain.

## Use an AI coding agent

AI-assisted contributions are welcome. This repository is set up for them: most agents read `AGENTS.md`, and Claude Code reads `CLAUDE.md`, which points to it.

You are responsible for what you submit:

- Read and understand every line before you open the pull request.
- Run the four commands above yourself.
- Say in the pull request description that an agent helped, and what you did not verify.

## Open a pull request

Describe in the pull request:

- What changed and why.
- The issue it closes, if there is one.
- What you did not verify.

A maintainer reviews and merges every pull request. Reviews follow the review guidelines in `AGENTS.md` and the security review guidelines in `SECURITY.md`. The project is maintained in spare time, so please allow a few days for a review.

## The companion guide

The [playbook pages on dotnetdevs.io](https://dotnetdevs.io/playbook/) explain the reasoning behind the rules. They show a snapshot of the rule files in this repository at one commit, so a merged rule change reaches the site when the snapshot is next updated. To suggest a change to a page, open an issue here.

## License

By contributing, you agree that your contribution is released under the [MIT License](LICENSE) of this repository.
